"""KiCad 10 hálózatlista és KELE-interfészek ellenőrzése. A kicad-cli legyen a PATH-on."""
import csv
from pathlib import Path
import shutil
import subprocess
from tempfile import TemporaryDirectory
from xml.etree import ElementTree

root = Path(__file__).resolve().parent
cli = shutil.which('kicad-cli') or '/Applications/KiCad/KiCad.app/Contents/MacOS/kicad-cli'


def export(schematic, tmp):
    target = tmp / (schematic.stem + '.xml')
    subprocess.run([cli, 'sch', 'export', 'netlist', '--format', 'kicadxml',
                    '-o', target, schematic], check=True)
    tree = ElementTree.parse(target)
    nets = {node.get('ref') + '.' + node.get('pin'): net.get('name').lstrip('/')
            for net in tree.findall('./nets/net') for node in net.findall('node')}
    return nets, {c.get('ref'): c for c in tree.findall('./components/comp')}


def read_csv(name):
    with (root / name).open(encoding='utf-8-sig') as file:
        return {r['Jel']: r for r in csv.DictReader(file, delimiter=';')}


def require(ok, message):
    if not ok:
        raise ValueError(message)


with TemporaryDirectory() as tmp:
    sch = root / 'kele-c.kicad_sch'
    subprocess.run([cli, 'sch', 'erc', '--severity-all', '--exit-code-violations',
                    '-o', Path(tmp) / 'erc.rpt', sch], check=True)
    subprocess.run([cli, 'pcb', 'drc', '--refill-zones', '--schematic-parity',
                    '--all-track-errors', '--severity-all', '--exit-code-violations',
                    '-o', Path(tmp) / 'drc.rpt', root / 'kele-c.kicad_pcb'], check=True)
    nets, components = export(sch, Path(tmp))
    old, _ = export(root.parents[1] / 'archiv/rev-b/fopanel/kele-c1.kicad_sch', Path(tmp))

bom = read_csv('alkatreszek.csv')
space = read_csv('helyigeny.csv')
require(components.keys() == bom.keys() == space.keys(), 'Eltérő rajz, BOM vagy helyfoglalás')
for ref, c in components.items():
    record = bom[ref]
    for key, path in [('MPN', 'fields/field[@name="MPN"]'), ('Érték', 'value'),
                      ('Lábnyom', 'footprint'), ('Adatlap', 'datasheet'),
                      ('Gyártó', 'fields/field[@name="Manufacturer"]')]:
        require(record[key] and record[key] == c.findtext(path), (ref, key))
    require(record['MPN'] in space[ref]['Típusjelölt'], (ref, 'helyigény'))
    require(Path(record['Adatlap'].replace('${KIPRJMOD}', str(root))).is_file(), (ref, 'PDF'))

# Az AVR és a kábeloldali szerződés maradjon kompatibilis a C.1-gyel; a rev C csak a C.1-ben szabad lábakat foglalhat.
REV_C_UJ = {'U5.25': 'HALL_L', 'U5.26': 'HALL_R'}
for pin, net in old.items():
    if pin.split('.')[0] in ('U5', 'J1', 'J2', 'J7', 'J8', 'J9', 'JP1', 'JP2'):
        actual = nets[pin]
        if pin in REV_C_UJ:
            require(net.startswith('unconnected-') and actual == REV_C_UJ[pin], (pin, net, actual))
            continue
        require(net == actual or (net.startswith('unconnected-') and actual.startswith('unconnected-')),
                (pin, net, actual))


def pins(ref, order):
    for i, wanted in enumerate(order.split(), 1):
        actual = nets[f'{ref}.{i}']
        require(actual == wanted or (wanted == '-' and actual.startswith('unconnected-')),
                (ref, i, wanted, actual))


pins('J24', 'VIN GND')
pins('D20', 'VPROT VIN')
pins('D21', 'VPROT GND')
pins('F2', 'VPROT +24S')
pins('F3', 'VPROT 24L')
pins('U8', '24L GND +5L')
pins('U6', '- AREF GND')
pins('U4', 'BUF_X BUF_X SX GND SY BUF_Y BUF_Y +5L')
pins('U7', 'TILT_FAULT_N MON_X LIMIT GND LIMIT MON_Y TILT_FAULT_N +5L')
pins('R27', 'AREF LIMIT')
pins('R28', 'LIMIT GND')
pins('R29', '+5L TILT_FAULT_N')
pins('R30', 'LIMIT TILT_FAULT_N')
pins('R38', '+5L AREF')
pins('MOD1', 'LASER_CMD - LASER_TX - +5L GND TXD1 GND RXD1 -')
pins('MOD2', '+5L GND GND SCL SDA GND GND GND')
pins('MOD3', 'STATE BT_RX BT_TX GND +5L -')
pins('U3', 'GND BT_TX BLE_BUFFER GND STATE CONNECTED GND - GND +5L - GND +5L +5L')
pins('RT1', '+5L +5D')
# Hall-végállások: J10 1 +5L, 2 bal, 3 jobb, 4 GND; nyitott nyelőjű kimenet, 10k felhúzó.
pins('J10', '+5L HALL_L HALL_R GND')
pins('R43', '+5L HALL_L')
pins('R44', '+5L HALL_R')
# W07: 1 PUL+, 2 PUL−, 3 DIR+, 4 DIR−, 5 ENA+, 6 ENA−; a + oldal az RT1 utáni +5D.
pins('J7', '+5D PUL_N +5D DIR_N +5D ENA_N')
for i, axis in enumerate('XY'):
    pins(f'F{i+5}', f'I{axis} SH_{axis}')
    pins(f'R{2*i+1}', f'SH_{axis} GND')
    pins(f'R{2*i+2}', f'SH_{axis} S{axis}')
    pins(f'R{31+i}', f'BUF_{axis} ADC_{axis}')
    pins(f'CA{1+i}', f'ADC_{axis} GND')
    pins(f'R{23+i*2}', f'BUF_{axis} MON_{axis}')
    pins(f'R{24+i*2}', f'MON_{axis} GND')
for i, name in enumerate(('STEP', 'DIR', 'ENA')):
    pins(f'Q{i+1}', f'GND {name}_G {("PUL", "DIR", "ENA")[i]}_N')
    pins(f'R{9+2*i}', f'{name} {name}_G')
    pins(f'R{10+2*i}', f'{name}_G GND')
for i, name in enumerate(('HOME_IN', 'K1_IN')):
    pins(f'D{1+2*i}', f'+5L {name}')
    pins(f'D{2+2*i}', f'{name} GND')
live = {n for n in nets.values() if not n.startswith('unconnected-')}
print(f'{len(components)} pozíció, {len(nets)} láb, {len(live)} hálózat. A bekötések egyeznek.')

"""alkatreszlista.md előállítása az alkatreszek.csv-ből (amelyet a kapcsolasproba.py vet össze a rajzzal).

Futtatás a projekt könyvtárából: python3 alkatreszlista.py
"""
import csv, re
from collections import OrderedDict
from pathlib import Path

here = Path(__file__).resolve().parent
rows = list(csv.DictReader(open(here / 'alkatreszek.csv', encoding='utf-8-sig'), delimiter=';'))

# Készlet a Modulleltar.xlsx alapján (2026. 12.); a leltár csak modulokat sorol fel.
KESZLET = {'MOD3': 'készletben (kék ZS-040, BLE-ként igazolandó)'}
NINCS = {'MOD1': 'nincs készleten, beszerzendő', 'MOD2': 'nincs készleten, beszerzendő'}
FOGLALAT_PDF = {'56000001009': 'littelfuse-559-560.pdf'}  # TR5-tartó
# Kábeloldali párok és tartók, amelyek nem önálló rajzjelek (forrás: adatlapok/rev-c.md).
KIEGESZITO = [
    ('J1, J2', 2, 'Phoenix Contact', '1803594', 'MC 1,5/4-ST-3,81 dugó', 'phoenix-1803594.pdf'),
    ('J7', 1, 'Phoenix Contact', '1803617', 'MC 1,5/6-ST-3,81 dugó', 'phoenix-1803617.pdf'),
    ('J24', 1, 'JST', 'VHR-2N', 'ház a W01-hez, az érintkező a vezetékhez választandó', 'jst-vh.pdf'),
    ('B3, B4', 2, 'Texas Instruments', 'DRV5023AJQLPG', 'Hall-végállás a kocsin, TO-92: 1 VCC, 2 GND, 3 OUT', 'ti-drv5023.pdf'),
    ('B3, B4', 2, 'Vishay', 'K104K15X7RF5TH5', '100 nF a Hall-szenzor VCC–GND lábán (adatlap: min. 10 nF)', 'vishay-k.pdf'),
    ('B3, B4', 2, 'generikus', 'NdFeB Ø8 × 3 mm, N35, axiális', 'mágnes a végállás-konzolon, déli pólus a szenzor felé', ''),
    ('J10', 1, 'generikus', '2,54 mm 1×4 krimpház', 'Hall-köteg: +5L, bal, jobb, GND; a +5L és GND a szenzoroknál ágazik el', ''),
]


def nat(ref):
    m = re.match(r'([A-Z]+)(\d+)', ref)
    return (m.group(1), int(m.group(2))) if m else (ref, 0)


def link(path):
    if not path:
        return ''
    rel = path.replace('${KIPRJMOD}/', '')
    assert (here / rel).is_file(), rel
    return f'[{Path(rel).name}]({rel})'


groups = OrderedDict()
for r in sorted(rows, key=lambda r: nat(r['Jel'])):
    groups.setdefault((r['Gyártó'], r['MPN'], r['Érték']), []).append(r)

out = ['# KELE rev C.0 · Alkatrészlista', '',
       'A lista az [alkatreszek.csv](alkatreszek.csv)-ből készül (`python3 alkatreszlista.py`); a CSV és a kapcsolási rajz '
       'egyezését a `kapcsolasproba.py` ellenőrzi. Részletes választási indokok: [adatlapok/rev-c.md](../adatlapok/rev-c.md).', '',
       '| # | Db | Jel | Érték | Gyártó | Cikkszám (MPN) | Foglalat / tartó | Adatlap | Készlet (modulleltár) |',
       '| ---: | ---: | --- | --- | --- | --- | --- | --- | --- |']
total = 0
for i, ((gy, mpn, ert), rs) in enumerate(groups.items(), 1):
    refs = [r['Jel'] for r in rs]
    total += len(refs)
    fogl = sorted({r['Foglalat'] for r in rs if r['Foglalat']})
    allapot = '; '.join(sorted({KESZLET.get(x) or NINCS.get(x) or '' for x in refs} - {''}))
    fogl_txt = ', '.join(f + (' (' + link('../adatlapok/' + FOGLALAT_PDF[f]) + ')' if f in FOGLALAT_PDF else '') for f in fogl)
    out.append(f'| {i} | {len(refs)} | {", ".join(refs)} | {ert} | {gy} | {mpn} | {fogl_txt} | '
               f'{link(rs[0]["Adatlap"])} | {allapot} |')
assert total == len(rows) == len({r['Jel'] for r in rows}), (total, len(rows))
out += ['', f'**Összesen {total} beültetési hely, {len(groups)} különböző tétel.** A foglalat/tartó oszlop tételei '
        'darabszámra a jelekkel egyeznek.', '',
        '## Kábeloldali és szerelési kiegészítők', '',
        '| Jel | Db | Gyártó | Cikkszám | Megjegyzés | Adatlap |', '| --- | ---: | --- | --- | --- | --- |']
for ref, db, gy, mpn, megj, pdf in KIEGESZITO:
    out.append(f'| {ref} | {db} | {gy} | {mpn} | {megj} | {link("../adatlapok/" + pdf) if pdf else "beszerzéskor csatolandó"} |')
out += ['', 'A JP2 átkötője, a J8 ellenpárja, a J9 ISP-dugó, a szigetelő támaszok és a rögzítők a mintadarabokhoz '
        'választandók ([rev C terv](README.md)).', '']
(here / 'alkatreszlista.md').write_text('\n'.join(out), encoding='utf-8')
print(f'alkatreszlista.md: {total} hely, {len(groups)} tétel')

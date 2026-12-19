# /// script
# dependencies = ["pymupdf"]
# ///
"""kele-rev-c-1-1.pdf: kétoldalas, 1:1 léptékű szerelési rajz a kele-c.kicad_pcb-ből.

Futtatás a projekt könyvtárából: uv run szerelesi_rajz.py
1. oldal: alkatrészoldal felülnézetben. 2. oldal: forrasztási oldal, tükrözve (alulnézet).
A lépték ellenőrzése: a panelkörvonal a PDF-ben pontosan 155 × 84 mm, és van egy 100 mm-es skála.
"""
import datetime, shutil, subprocess, tempfile
from pathlib import Path

import pymupdf

here = Path(__file__).resolve().parent
cli = shutil.which('kicad-cli') or '/Applications/KiCad/KiCad.app/Contents/MacOS/kicad-cli'
MM = 72 / 25.4
FONT = '/System/Library/Fonts/Supplemental/Arial.ttf'  # shortcut: macOS-útvonal; más gépen egy ő-t ismerő TTF kell
BOARD_W, BOARD_H = 155.0, 84.0
PAGES = [
    ('F.SilkS,F.Fab,Edge.Cuts', False, 'Alkatrészoldal', 'Felülnézet. A J9 jobb felül van.'),
    ('B.SilkS,B.Fab,Edge.Cuts', True, 'Forrasztási oldal', 'Alulnézet: a panel a függőleges tengely körül átfordítva, bal és jobb felcserélve.'),
]


def plot(layers, mirror, out):
    cmd = [cli, 'pcb', 'export', 'pdf', '--mode-single', '--black-and-white', '--scale', '1',
           '--layers', layers, '--sketch-pads-on-fab-layers', '-o', str(out), str(here / 'kele-c.kicad_pcb')]
    if mirror:
        cmd.insert(4, '--mirror')
    subprocess.run(cmd, check=True, capture_output=True)


def board_bbox(page):
    # A legnagyobb zárt rajzelem a panelkörvonal (Edge.Cuts).
    rects = [d['rect'] for d in page.get_drawings() if d['rect'].width > 100 * MM]
    r = max(rects, key=lambda r: r.width * r.height)
    return r


def main():
    out = pymupdf.open()
    with tempfile.TemporaryDirectory() as tmp:
        for n, (layers, mirror, title, sub) in enumerate(PAGES, 1):
            f = Path(tmp) / f'p{n}.pdf'
            plot(layers, mirror, f)
            src = pymupdf.open(f)
            out.insert_pdf(src)
            page = out[-1]
            r = board_bbox(page)
            w, h = r.width / MM, r.height / MM
            # Lépték-önellenőrzés: 0,2 mm-nél nagyobb eltérés hibás nyomtatási alapot jelentene.
            assert abs(w - BOARD_W) < 0.2 and abs(h - BOARD_H) < 0.2, (title, w, h)
            pw, ph = page.rect.width, page.rect.height
            page.insert_font(fontname='arial', fontfile=FONT)
            text = lambda xy, s, size: page.insert_text(xy, s, fontsize=size, fontname='arial')
            ty = r.y1 + 32 * MM  # címblokk a skála alatt, hogy egyik oldalon se fedje a panelt
            text((15 * MM, ty), f'KELE / REV C.0 · KOCSIPANEL · {n:02d} / 02 · A4 · 1 : 1', 9)
            text((15 * MM, ty + 8 * MM), title, 16)
            text((15 * MM, ty + 14 * MM), sub, 9)
            # 100 mm-es skála a panel alatt.
            x0, y0 = 15 * MM, r.y1 + 15 * MM
            page.draw_line((x0, y0), (x0 + 100 * MM, y0), width=0.6)
            for k in range(0, 101, 10):
                tick = 3 * MM if k % 50 == 0 else 1.5 * MM
                page.draw_line((x0 + k * MM, y0), (x0 + k * MM, y0 - tick), width=0.4)
            text((x0, y0 + 4 * MM), '0', 8)
            text((x0 + 100 * MM - 22, y0 + 4 * MM), '100 mm', 8)
            text((15 * MM, ph - 10 * MM), 'Nyomtatás 100%-on, laphoz igazítás nélkül. Ellenőrizd a 100 mm-es skálát és a '
                 f'155 × 84 mm-es panelkörvonalat. Készült: {datetime.date.today():%Y. %m. %d.}', 8)
            print(f'{n}. oldal: panelkörvonal {w:.2f} × {h:.2f} mm, lap {pw / MM:.0f} × {ph / MM:.0f} mm')
    out.save(here / 'kele-rev-c-1-1.pdf', garbage=4, deflate=True)


if __name__ == '__main__':
    main()

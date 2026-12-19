"""ZS-040 (HC-05 / HM-10 / BT05 hordozó) egyszerűsített 3D modellje a MOD3 helyére.

A mod3.step (KS0455) tüskesorát, távtartóját és elhelyezését megtartja, a hordozót
37,3 × 15,5 mm-re, a rádiómodult 27 × 13 × 2,2 mm-re cseréli (ZS-040 tipikus méretei;
a konkrét példányon mérendő).
Futtatás: cad run elektronika/rev-c/modellek/mod3_zs040.py  → mod3-zs040.step
"""
from pathlib import Path

import build123d as bd
from cad import model, step

HERE = Path(__file__).resolve().parent
HOSSZ, SZEL, VASTAG = 37.3, 15.5, 1.6
MODUL = (27.0, 13.0, 2.2)


@model
def mod3_zs040():
    ks = step.read(HERE / "mod3.step")
    regi = {c.label: c for c in ks.children}
    cb = regi["Carrier"].bounding_box()
    x1 = cb.max.X  # a tüskesor felőli vég marad
    yc = -6.35  # a 6 tű középvonala
    hordozo = bd.Pos(x1, yc, cb.min.Z) * bd.Box(HOSSZ, SZEL, VASTAG, align=(bd.Align.MAX, bd.Align.CENTER, bd.Align.MIN))
    hordozo.label, hordozo.color = "ZS040_carrier", "#1f5fa8"
    mx, my, mz = MODUL
    modul = bd.Pos(x1 - HOSSZ + 0.3, yc, cb.max.Z) * bd.Box(mx, my, mz, align=(bd.Align.MIN, bd.Align.CENTER, bd.Align.MIN))
    modul.label, modul.color = "BT_core_module", "#2c7a3f"
    marad = [c for c in ks.children if c.label in ("Spacer", "Header", "Header_tail", "Contact")]
    return bd.Compound(children=[hordozo, modul, *marad], label="MOD3_ZS040")


if __name__ == "__main__":
    mod3_zs040().export(HERE / "mod3-zs040.step")

"""KELE mérőkocsi, rev C: paraméteres felfogatólemez, doboz és fedél a rev C panellel.

Koordináták: a kocsi eredeti mechanikai rendszere (mechanika/kocsi-3d/README.md).
A felülnézet origója a felső lemez bal felső sarka, X jobbra, a rajzi Y lefelé nő,
ezért a modellben Y = -rajzi Y. Z = 0 a felső lemez felső síkja, a panel alja Z = 15.
A rev C panel (kele-c.step) saját rendszerében a panel alja Z = 0, ezért +15 mm-rel kerül fel.

Futtatás: cad run mechanika/kocsi-3d/kocsi_rev_c.py
Ellenőrzés: cad run mechanika/kocsi-3d/kocsi_rev_c_ellenorzes.py
"""
from pathlib import Path

import build123d as bd
from cad import model, step

HERE = Path(__file__).resolve().parent
REV_B = HERE / "modellek"
REV_C = HERE / "../../elektronika/rev-c"

# Felső (felfogató) lemez
LEMEZ = (200.0, 100.0, 4.0)
TARTO_XY = [(50, 10), (150, 10), (50, 90), (150, 90)]  # csapok, Ø14 alátét
TARTO_FURAT = 6.4

# Kábelnyílások a lemezen és a dobozfenéken (rajzi koordináták)
W03_NYILAS = ((122.5, 65.0), (25.0, 20.0))  # Leuze, téglalap
W04_NYILAS = ((155.0, 51.0), 10.0)  # Kübler, Ø
W07_NYILAS = ((103.7, 32.0), (10.0, 40.0))  # szalag, X × Y

# Doboz
DOBOZ_XY = (2.0, 2.0, 196.0, 96.0)  # bal felső sarok, külméret
FAL = 3.0
FENEK_Z = (9.0, 12.0)
DOBOZ_TETO_Z = 70.0  # fedél belső síkja
FEDEL_VASTAG = 3.0
LAB_XY = [(16, 10), (16, 90), (184, 10), (184, 90)]
LAB = (7.0, 7.0)

# Panel (C.1 körvonal, rev C ugyanaz) és bakok
PANEL_XY = (18.0, 8.0, 173.0, 92.0)
PANEL_Z = 15.0
FURAT_XY = [(23, 13), (168, 13), (23, 87), (168, 87)]
BAK_D, BAK_FURAT = 6.4, 3.1

# Hall-végállások (DRV5023, TO-92): tartó a kocsi alján, mágnesoszlop a végállás-konzolon.
# A gerenda X-e a sinpar.step rendszerében értendő (a kocsi alapállásban X = 0…200).
HALL_Y = 28.5  # rajzi Y, a rámpa (Y 33–43) és a konzolok kapcsolói között
HALL_X = (10.0, 194.5)  # bal és jobb szenzor középe a kocsin
HALL_TARTO = (8.0, 6.0, (-50.0, -42.0))  # X × Y, Z alja–teteje (az alsó lemez alja Z = −42)
TO92 = (4.6, 4.6, 3.6)  # tok, jelölt oldallal lefelé, alja a tartó aljában
MAGNES_X = (-114.0, 3664.6)  # bal: S2 és S5 közötti rés, jobb: S3 belső oldala
MAGNES = (8.0, 3.0)  # Ø × vastagság, NdFeB, déli pólus felfelé
OSZLOP = (5.0, (-84.0, -57.0))  # négyzetes oszlop a konzolpolcon, Z alja–teteje

# Oldalfali tömszelencefuratok (jobb fal): (rajzi Y, Z, Ø)
W01_FURAT = (14.0, 46.0, 12.0)
W08_FURAT = (31.0, 32.0, 12.0)


def P(x, y, z=0.0):
    """Rajzi felülnézeti (x, y) → modellkoordináta."""
    return bd.Pos(x, -y, z)


def nyilasok(vastag, z0):
    (cx, cy), (sx, sy) = W03_NYILAS
    (wx, wy), d = W04_NYILAS
    (rx, ry), (rsx, rsy) = W07_NYILAS
    al = bd.Align.MIN
    return [
        P(cx, cy, z0) * bd.Box(sx, sy, vastag, align=(bd.Align.CENTER, bd.Align.CENTER, al)),
        P(wx, wy, z0) * bd.Cylinder(d / 2, vastag, align=(bd.Align.CENTER, bd.Align.CENTER, al)),
        P(rx, ry, z0) * bd.Box(rsx, rsy, vastag, align=(bd.Align.CENTER, bd.Align.CENTER, al)),
    ]


def felso_lemez():
    sx, sy, t = LEMEZ
    lemez = bd.Box(sx, sy, t, align=(bd.Align.MIN, bd.Align.MAX, bd.Align.MAX))
    for x, y in TARTO_XY:
        lemez -= P(x, y, -t) * bd.Cylinder(TARTO_FURAT / 2, t, align=(bd.Align.CENTER, bd.Align.CENTER, bd.Align.MIN))
    for n in nyilasok(t, -t):
        lemez -= n
    lemez.label, lemez.color = "felso-lemez", "#b8bcc2"
    return lemez


def tartocsapok():
    """A négy meglévő rögzítőcsap: Ø14 alátét, M6 anya, csapvég (szerelési közelítés)."""
    reszek = []
    for x, y in TARTO_XY:
        alatet = P(x, y) * bd.Cylinder(7, 1.5, align=(bd.Align.CENTER, bd.Align.CENTER, bd.Align.MIN))
        anya = P(x, y, 1.5) * bd.extrude(bd.RegularPolygon(10 / 3**0.5, 6), 5)
        csap = P(x, y, 6.5) * bd.Cylinder(2.8, 1.5, align=(bd.Align.CENTER, bd.Align.CENTER, bd.Align.MIN))
        reszek.append(bd.Compound([alatet, anya, csap]))
    c = bd.Compound(children=reszek)
    c.label, c.color = "tartocsapok", "#6c7077"
    return c


def doboz():
    x0, y0, sx, sy = DOBOZ_XY
    z0, z1 = FENEK_Z
    ki = P(x0, y0, z0) * bd.Box(sx, sy, DOBOZ_TETO_Z - z0, align=(bd.Align.MIN, bd.Align.MAX, bd.Align.MIN))
    be = P(x0 + FAL, y0 + FAL, z1) * bd.Box(sx - 2 * FAL, sy - 2 * FAL, DOBOZ_TETO_Z - z1, align=(bd.Align.MIN, bd.Align.MAX, bd.Align.MIN))
    d = ki - be
    for n in nyilasok(z1 - z0, z0):
        d -= n
    for x, y in LAB_XY:
        d += P(x, y) * bd.Box(*LAB, z0, align=(bd.Align.CENTER, bd.Align.CENTER, bd.Align.MIN))
    for x, y in FURAT_XY:
        d += P(x, y, z1) * bd.Cylinder(BAK_D / 2, PANEL_Z - z1, align=(bd.Align.CENTER, bd.Align.CENTER, bd.Align.MIN))
        d -= P(x, y, z0) * bd.Cylinder(BAK_FURAT / 2, PANEL_Z - z0, align=(bd.Align.CENTER, bd.Align.CENTER, bd.Align.MIN))
    jobb_fal_x = x0 + sx - FAL
    for y, z, dia in (W01_FURAT, W08_FURAT):
        d -= bd.Pos(jobb_fal_x, -y, z) * bd.Rot(0, 90, 0) * bd.Cylinder(dia / 2, FAL, align=(bd.Align.CENTER, bd.Align.CENTER, bd.Align.MIN))
    d.label, d.color = "doboz", "#2f3a46"
    return d


def fedel():
    x0, y0, sx, sy = DOBOZ_XY
    f = P(x0, y0, DOBOZ_TETO_Z) * bd.Box(sx, sy, FEDEL_VASTAG, align=(bd.Align.MIN, bd.Align.MAX, bd.Align.MIN))
    f.label, f.color = "fedel", "#3d4a58"
    return f


def hall_tartok():
    """A kocsi alján, a bal és jobb végen ülő Hall-szenzor tartója és a TO-92 tok."""
    sx, sy, (z0, z1) = HALL_TARTO
    tx, ty, tz = TO92
    reszek = []
    for oldal, x in zip(("bal", "jobb"), HALL_X):
        tok = P(x, HALL_Y, z0) * bd.Box(tx, ty, tz, align=(bd.Align.CENTER, bd.Align.CENTER, bd.Align.MIN))
        tarto = P(x, HALL_Y, z0) * bd.Box(sx, sy, z1 - z0, align=(bd.Align.CENTER, bd.Align.CENTER, bd.Align.MIN)) - tok
        tarto.label, tarto.color = f"hall-tarto-{oldal}", "#d9d4c7"
        tok.label, tok.color = f"hall-{oldal}-DRV5023", "#1c1c1c"
        reszek += [tarto, tok]
    c = bd.Compound(children=reszek)
    c.label = "hall-vegallasok"
    return c


def magnes_oszlopok():
    """Rögzített rész a gerendán: oszlop a konzolpolcon és a mágnes (sinpar.step koordináták)."""
    a, (z0, z1) = OSZLOP
    d, v = MAGNES
    reszek = []
    for oldal, x in zip(("bal", "jobb"), MAGNES_X):
        oszlop = P(x, HALL_Y, z0) * bd.Box(a, a, z1 - z0, align=(bd.Align.CENTER, bd.Align.CENTER, bd.Align.MIN))
        magnes = P(x, HALL_Y, z1) * bd.Cylinder(d / 2, v, align=(bd.Align.CENTER, bd.Align.CENTER, bd.Align.MIN))
        oszlop.label, oszlop.color = f"magnesoszlop-{oldal}", "#8d939b"
        magnes.label, magnes.color = f"magnes-{oldal}", "#b03a2e"
        reszek += [oszlop, magnes]
    c = bd.Compound(children=reszek)
    c.label = "magnesoszlopok"
    return c


def importalt(path, label, z=0.0):
    s = step.read(path)
    s = bd.Pos(0, 0, z) * s if z else s
    s.label = label
    return s


@model
def kocsi_rev_c_nyitott():
    """A rev C kocsi fedél nélkül: a panel, a kábelek és az alváz."""
    return bd.Compound(children=reszek(fedeles=False), label="KELE-kocsi-rev-C")


@model
def kocsi_rev_c():
    """A zárt rev C kocsi."""
    return bd.Compound(children=reszek(fedeles=True), label="KELE-kocsi-rev-C")


@model
def kocsi_rev_c_step():
    """A zárt kocsi a mentett STEP rendszerében: a panel alja Z = 0 (−15 mm eltolás)."""
    return bd.Compound(children=[bd.Pos(0, 0, -PANEL_Z) * r for r in reszek(fedeles=True)], label="KELE-kocsi-rev-C")


@model
def kocsi_rev_c_doboz():
    """Csak a paraméteres mechanika: lemez, doboz, fedél."""
    return bd.Compound(children=[felso_lemez(), doboz(), fedel()], label="rev-C-mechanika")


@model
def hall_vegallas_bal():
    """A kocsi a bal Hall kapcsolópontjában a bal végállás-konzol fölött (nézeti összeállítás)."""
    d = HALL_X[0] - MAGNES_X[0]
    kocsi = [bd.Pos(-d, 0, 0) * r for r in reszek(fedeles=True)]
    bal = lambda c: c.bounding_box().max.X < 0  # csak a bal gerendavég
    veg = bd.Compound([c for c in step.read(REV_B / "vegutkozok.step").children if bal(c)], label="vegutkozo-bal")
    gerenda = [veg] + [importalt(REV_B / n, n[:-5]) for n in ("S2-bal-tulfutas.step", "S5-HOME.step")]
    magnes = bd.Compound([c for c in magnes_oszlopok().children if bal(c)], label="magnesoszlop-bal")
    return bd.Compound(children=kocsi + gerenda + [magnes], label="hall-vegallas-bal")


def reszek(fedeles):
    r = [
        felso_lemez(),
        tartocsapok(),
        doboz(),
        importalt(REV_C / "kele-c.step", "panel-rev-C", PANEL_Z),
        importalt(REV_C / "modellek/rev-C-szerelvenyek.step", "szerelvenyek"),
        importalt(REV_B / "W03.step", "W03"),
        importalt(REV_B / "W04.step", "W04"),
        importalt(REV_B / "W07-szalag.step", "W07"),
        importalt(REV_B / "W08-erintkezok.step", "W08"),
        importalt(REV_B / "alvaz.step", "alvaz"),
        importalt(REV_B / "szenzorok.step", "szenzorok"),
        importalt(REV_B / "kocsi-rampa.step", "kocsi-rampa"),
        hall_tartok(),
    ]
    if fedeles:
        r.append(fedel())
    return r


if __name__ == "__main__":
    kocsi_rev_c_doboz()
    kocsi_rev_c_nyitott()
    kocsi_rev_c_step()
    hall_vegallas_bal()

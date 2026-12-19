"""Méretezett gyártási rajzok a mérőkocsiról: kele-kocsi-rajzok.pdf (6 lap, A3).

A méretek a kocsi_rev_c.py állandóiból és a modellek/ STEP-jeiből jönnek.
Futtatás: cad run mechanika/rajzok/kocsi_rajzok.py
"""
import sys
from pathlib import Path

KOCSI = Path(__file__).resolve().parent.parent / "kocsi-3d"
sys.path.insert(0, str(KOCSI))

import build123d as bd
from cad import step
from cad.eng_drawing import Sheet, eng_drawing

import kocsi_rev_c as k

M = KOCSI / "modellek"
KOZOS = dict(revision="C", author="KELE")


def xy(x, y, z=0.0):
    """Rajzi (x jobbra, y lefelé) → modellpont."""
    return (x, -y, z)


def levelek(c):
    return [l for x in c.children for l in levelek(x)] if c.children else [c]


def test(fajl, *cimkek):
    """A STEP adott címkéjű testei; hiányzó címkénél hiba."""
    r = [c for c in levelek(step.read(M / fajl)) if c.label in cimkek]
    assert {c.label for c in r} == set(cimkek), (fajl, cimkek)
    return r


ALVAZ = "Lower chassis - DWG Kontur and Perem holes"


def lekerekit(test, nyilas, r):
    (cx, cy), (sx, sy) = nyilas
    sarkok = [e for e in test.edges().filter_by(bd.Axis.Z)
              if abs(abs(e.center().X - cx) - sx / 2) < 0.01 and abs(abs(-e.center().Y - cy) - sy / 2) < 0.01]
    assert len(sarkok) == 4
    return bd.fillet(sarkok, r)


def lap_osszeallitas():
    panel = k.P(*k.PANEL_XY[:2], k.PANEL_Z) * bd.Box(155, 84, 1.6, align=(bd.Align.MIN, bd.Align.MAX, bd.Align.MIN))
    reszek = [k.felso_lemez(), k.tartocsapok(), k.doboz(), k.fedel(), panel, k.hall_tartok(),
              *[c for c in levelek(step.read(M / "alvaz.step")) if not c.label.startswith("Spring")],
              *test("szenzorok.step", "Leuze ODSL 8 under plate", "Downward optical window",
                    "Kubler IS40 - flat on yellow deck"),
              *test("kocsi-rampa.step", "Double approach cam under carriage")]
    c = bd.Compound([s for r in reszek for s in r.solids()])
    s = Sheet("A3", scale=0.5, title="MÉRŐKOCSI – ÖSSZEÁLLÍTÁS", part_number="KELE-K-01", **KOZOS,
              notes=["Z = 0: A FELSŐ LEMEZ FELSŐ SÍKJA. X, Y: A LEMEZ BAL FELSŐ SARKÁTÓL.",
                     "AZ ALSÓ LEMEZ 4 mm VASTAGSÁGA ÉS Z HELYE FELTÉTELEZÉS, MÉRENDŐ."])
    elol = s.view(c, "front", at=(150, 170), hidden=False, label="ELÖLNÉZET")
    old = s.view(c, "right", at=(300, 170), hidden=False, label="JOBB OLDALNÉZET")
    x = 200
    elol.dim((0, -100, 0), (200, -100, 0), offset=62)
    elol.dim((x, -100, 0), (x, -100, 73), offset=22)
    elol.dim((x, -100, -38), (x, -100, -4), offset=22)
    elol.dim((x, -100, -80.7), (x, -100, 73), offset=38)
    elol.note("DOBOZ", (30, -98, 50), offset=(-28, 22))
    elol.note("FELSŐ LEMEZ", (4, -100, -2), offset=(-22, 8))
    elol.note("ALSÓ LEMEZ", (60, -100, -40), offset=(-60, -42))
    elol.note("LÉZER", (85, -80, -70), offset=(-18, -18))
    elol.note("RÁMPA", (140, -43, -50), offset=(22, -26))
    old.dim((200, 0, 0), (200, -100, 0), offset=62)
    old.dim((200, -2, 9), (200, -2, 73), offset=20)
    return s


def lap_felso_lemez():
    t = lekerekit(k.felso_lemez(), k.W03_NYILAS, 5)
    t = lekerekit(t, k.W07_NYILAS, 3)
    (lx, ly), (lsx, lsy) = k.W03_NYILAS
    (kx, ky), kd = k.W04_NYILAS
    (sx, sy), (ssx, ssy) = k.W07_NYILAS
    s = Sheet("A3", title="FELSŐ LEMEZ – ÚJ NYÍLÁSOK", part_number="KELE-K-02", **KOZOS,
              notes=["MEGLÉVŐ LEMEZ, 180°-KAL ELFORDÍTVA A FELFOGATÓ.PDF-HEZ KÉPEST.",
                     "ÚJ: Ø10 FURAT (DŐLÉSMÉRŐ) ÉS 10×40 RÉS (SZALAGKÁBEL).",
                     "A CSAPFURAT TÉNYLEGES ÁTMÉRŐJE MÉRENDŐ.",
                     "A NYÍLÁSOKBA ÉLVÉDŐ KELL."])
    f = s.view(t, "top", at=(180, 175), label="FELÜLNÉZET")
    f.overall()
    f.dim(xy(0, 100), xy(sx - ssx / 2, sy + ssy / 2), orientation="h", offset=-12)
    f.dim(xy(0, 100), xy(lx - lsx / 2, ly + lsy / 2), orientation="h", offset=-22)
    f.dim(xy(0, 100), xy(kx, ky), orientation="h", offset=-32)
    f.dim(xy(50, 10), xy(150, 10), offset=12)
    f.dim(xy(0, 0), xy(50, 10), orientation="h", offset=12)
    f.dim(xy(200, 0), xy(sx + ssx / 2, sy - ssy / 2), orientation="v", offset=12)
    f.dim(xy(200, 0), xy(kx, ky), orientation="v", offset=24)
    f.dim(xy(200, 0), xy(lx + lsx / 2, ly - lsy / 2), orientation="v", offset=36)
    f.dim(xy(0, 10), xy(50, 90), orientation="v", offset=-12)
    f.hole(xy(kx, ky), kd, thru=True, label="ÚJ", angle=35)
    f.note("ÚJ 10×40 R3", xy(sx - 5, 30), offset=(-8, 4))
    f.note("MEGLÉVŐ 25×20 R5", xy(lx - 12.5, 68), offset=(-6, -5))
    return s


def lap_doboz():
    d = k.doboz()
    s = Sheet("A3", scale=1, title="ELEKTRONIKAI DOBOZ", part_number="KELE-K-03", material="MŰANYAG", **KOZOS,
              notes=["FAL ÉS FENÉK 3 mm. 4 LÁB 7×7×9, KÖZÜK 168×80.",
                     "FEDÉL: 196×96×3 mm LAP A DOBOZ TETEJÉN.",
                     "AZ ALJÁN A NYÍLÁSOK A FELSŐ LEMEZÉVEL EGYTENGELYŰEK (KELE-K-02).",
                     "FÉM NEM JÓ: A BLUETOOTH ANTENNA BELÜL VAN."])
    f = s.view(d, "top", at=(140, 185), label="FELÜLNÉZET (FEDÉL NÉLKÜL)")
    j = s.view(d, "right", at=(332, 185), label="JOBB OLDALNÉZET")
    x0, y0, sx, sy = k.DOBOZ_XY
    f.overall()
    f.dim(xy(23, 13), xy(168, 13), offset=23)
    f.dim(xy(x0, y0), xy(23, 13), orientation="h", offset=12)
    f.dim(xy(x0 + sx, 13), xy(168, 87), orientation="v", offset=12)
    f.dim(xy(x0 + sx, y0), xy(168, 13), orientation="v", offset=12)
    f.dim(xy(16, 90), xy(184, 90), offset=-22)
    f.note("4 BAK Ø6,4, FURAT Ø3,1", xy(23, 87), offset=(10, 9))
    for (y, z, dia), szoveg, dz in ((k.W01_FURAT, "Ø12 · 24 V", 8), (k.W08_FURAT, "Ø12 · HOME, K1", 12)):
        j.note(szoveg, (198, -y - 6, z), offset=(-6, dz) if y == 14 else (-4, -dz))
    j.dim((198, -y0, 0), (198, -14, 46), orientation="v", offset=12)
    j.dim((198, -y0, 0), (198, -31, 32), orientation="v", offset=22)
    j.dim((198, -y0, 70), (198, -14, 46), orientation="h", offset=12)
    j.dim((198, -y0, 70), (198, -31, 32), orientation="h", offset=22)
    j.overall()
    return s


def lap_also_lemez():
    (c,) = test("alvaz.step", ALVAZ)
    s = Sheet("A3", title="ALSÓ LEMEZ – ÚJ FURATOK", part_number="KELE-K-04", **KOZOS,
              notes=["MEGLÉVŐ LEMEZ, KÖRVONAL: KELE-CAR.DWG.",
                     "ÚJ: 2× Ø4,5 A DŐLÉSMÉRŐNEK, 2× Ø3,2 A RÁMPÁNAK.",
                     "FÚRÁS ELŐTT A MÉRETEKET A KOCSIN ELLENŐRIZNI.",
                     "A 4 mm VASTAGSÁG FELTÉTELEZÉS."])
    f = s.view(c, "top", at=(160, 175), label="FELÜLNÉZET")
    f.overall()
    f.dim(xy(42, 0), xy(158, 0), offset=24)
    f.dim(xy(0, 20.5), xy(42, 0), orientation="h", offset=24)
    f.dim(xy(0, 20.5), xy(0, 79.5), offset=-14)
    f.dim(xy(0, 79.5), xy(59, 38), orientation="h", offset=-34)
    f.dim(xy(0, 79.5), xy(80.5, 30.5), orientation="h", offset=-44)
    f.dim(xy(0, 79.5), xy(129.5, 11.5), orientation="h", offset=-54)
    f.dim(xy(0, 79.5), xy(157, 38), orientation="h", offset=-64)
    f.dim(xy(200, 0), xy(129.5, 11.5), orientation="v", offset=14)
    f.dim(xy(200, 0), xy(80.5, 30.5), orientation="v", offset=26)
    f.dim(xy(200, 0), xy(157, 38), orientation="v", offset=38)
    f.hole(xy(129.5, 11.5), 4.5, thru=True, count=2, label="ÚJ, M4", angle=30)
    f.hole(xy(157, 38), 3.2, thru=True, count=2, label="ÚJ, M3", angle=-25)
    f.hole(xy(119.5, 72.5), 15, thru=True, label="MEGLÉVŐ", angle=-40)
    f.hole(xy(144.5, 87), 4, thru=True, count=8, label="MEGLÉVŐ", angle=-40)
    return s


def lap_kocsialj():
    (l,) = test("alvaz.step", ALVAZ)
    (r,) = test("kocsi-rampa.step", "Double approach cam under carriage")
    leuze = test("szenzorok.step", "Leuze ODSL 8 under plate", "Downward optical window")
    c = bd.Compound([s for x in (l, r, *leuze, k.hall_tartok()) for s in x.solids()])
    rb = r.bounding_box()
    s = Sheet("A3", title="KOCSIALJ – RÁMPA, HALL, LÉZER", part_number="KELE-K-05", **KOZOS,
              notes=["RÁMPA: 10 SZÉLES, VÉGEIN 5 MAGAS.",
                     "HALL-TARTÓ: HOSSZLYUK X-BEN."])
    f = s.view(c, "top", at=(195, 228), label="FELÜLNÉZET (SZAGGATOTT: A LEMEZ ALATT)")
    e = s.view(c, "front", at=(195, 88), label="ELÖLNÉZET")
    f.dim(xy(200, 0), xy(200, 38), orientation="v", offset=14)
    f.dim(xy(200, 0), xy(194.5, k.HALL_Y), orientation="v", offset=26)
    f.dim(xy(200, 0), xy(127.2, 65), orientation="v", offset=38)
    f.note("HALL-TARTÓ 8×6×8, 2 DB", xy(k.HALL_X[0], k.HALL_Y), offset=(-14, 22))
    z = rb.min.Z
    e.dim((0, -100, -38), (k.HALL_X[0], -28.5, -50), orientation="h", offset=10)
    e.dim((0, -100, -38), (k.HALL_X[1], -28.5, -50), orientation="h", offset=19)
    e.dim((rb.min.X, -43, -47), (rb.max.X, -43, -47), offset=46)
    e.dim((18, -43, z), (182, -43, z), offset=43)
    e.dim((0, -100, -42), (79.2, -80, -80), orientation="h", offset=-12)
    e.dim((79.2, -80, -80), (127.2, -80, -80), offset=-12)
    e.dim((198, -43, -42), (182, -43, z), orientation="v", offset=16)
    e.dim((79.2, -80, -42), (79.2, -80, -80), orientation="v", offset=-98)
    return s


def lap_vegallasok():
    s = Sheet("A3", title="VÉGÁLLÁSOK A GERENDÁN", part_number="KELE-K-06", **KOZOS,
              notes=["A MÉRETEK A SÍN VÉGÉTŐL. SÍN: 4000 mm.",
                     "A KAPCSOLÓK HOSSZLYUKBAN ÁLLÍTHATÓK LEGYENEK.",
                     "Y A LEMEZ SZÉLÉTŐL: POLC 23–47, GÖRGŐ 38, MÁGNES 28,5, ÜTKÖZŐ 65.",
                     "SZÍJKIVÁGÁS: KERESZTTARTÓ 22×6, KONZOLFÜL 22×9.",
                     "A KERESZTTARTÓ FURATAIT A HELYSZÍNEN KELL EGYEZTETNI."])
    kell = ("End member with local bracket holes", "Elastomer buffer", "Bracket mounting flange",
            "Local slotted switch shelf", "Folded stiffening lip")
    veg = test("vegutkozok.step", *kell)

    def kapcsolo(n, jel):
        return test(n, f"{jel} body envelope", "Roller plunger", "Roller")

    magnes = levelek(k.magnes_oszlopok())
    bal = [x for x in veg + magnes if x.bounding_box().max.X < 0]
    jobb = [x for x in veg + magnes if x.bounding_box().min.X > 0]
    bal += kapcsolo("s2-bal-tulfutas.step", "S2-bal-tulfutas") + kapcsolo("s5-home.step", "S5-HOME")
    jobb += kapcsolo("s3-jobb-tulfutas.step", "S3-jobb-tulfutas")
    szel = {}
    for nev, r, x0 in (("bal", bal, -240), ("jobb", jobb, 3760)):
        # a sín vége vékony lapként jelenik meg, ez a méretezés bázisa
        lap = bd.Pos(x0, -50, -59) * bd.Box(0.5, 100, 60)
        szel[nev] = bd.Compound([q for x in (*r, lap) for q in x.solids()])
    b = s.view(szel["bal"], "front", at=(120, 190), hidden=False, label="BAL VÉG, ELÖLNÉZET")
    j = s.view(szel["jobb"], "front", at=(310, 190), hidden=False, label="JOBB VÉG, ELÖLNÉZET")
    for i, x in enumerate((-171, -135, -93)):
        b.dim((-240, -50, -29), (x, -38, -47), orientation="h", offset=14 + 10 * i)
    b.note("S2", (-147, -43, -74), offset=(-8, 6))
    b.note("S5 HOME", (-81, -43, -74), offset=(16, 34))
    b.note("MÁGNES Ø8×3", (k.MAGNES_X[0], -28.5, -54), offset=(6, 22))
    j.note("S3", (3694, -43, -74), offset=(6, 6))
    b.dim((-240, -50, -89), (k.MAGNES_X[0], -28.5, -84), orientation="h", offset=-14)
    b.dim((-240, -50, -89), (-72, -47, -87), orientation="h", offset=-24)
    b.dim((-72, -47, -87), (-93, -38, -47), orientation="v", offset=12)
    b.dim((-72, -47, -87), (k.MAGNES_X[0], -28.5, -54), orientation="v", offset=22)
    for i, x in enumerate((3720, 3682)):
        j.dim((3760, -50, -29), (x, -38, -47), orientation="h", offset=14 + 10 * i)
    j.dim((3760, -50, -89), (k.MAGNES_X[1], -28.5, -84), orientation="h", offset=-14)
    j.dim((3760, -50, -89), (3662, -47, -87), orientation="h", offset=-24)
    return s


@eng_drawing(out="kele-kocsi-rajzok.pdf")
def kocsi_rajzok():
    return [lap_osszeallitas(), lap_felso_lemez(), lap_doboz(), lap_also_lemez(), lap_kocsialj(), lap_vegallasok()]


if __name__ == "__main__":
    kocsi_rajzok()

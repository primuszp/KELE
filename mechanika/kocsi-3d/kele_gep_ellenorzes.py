"""A teljes gép (kele_gep.py) mozgási és illesztési ellenőrzése.

A kocsit a bal ütközőtől a jobb ütközőig több helyzetben a fix részekhez méri, a szíjat a fix részekhez és
a kocsihoz, a kereket és a talpat az úthoz. Csak a csoportok közötti párokat nézi: a meglévő STEP-ek belső
(szerelési) átfedéseit és a tengely–tárcsa illesztéseket nem.

„inf”: 2 mm-en belül nincs pár.

Futtatás: cad run mechanika/kocsi-3d/kele_gep_ellenorzes.py
"""
import build123d as bd  # noqa: F401  (a cad run a build123d-integrációt ez alapján adja)

import kele_gep as g

# A kocsi helyzetei: bal ütköző (d = 171), HOME, alapállás, mérés, jobb Hall előtt, jobb ütköző
HELYZETEK = (-171.0, g.KOCSI_HOME, 0.0, g.KOCSI_MERES, g.KOCSI_JOBB, 3520.0)
# Szándékos érintkezés: a rámpa nyomja a kapcsológörgőt, az alváz a gumiütközőnek fekszik
# (a STEP a kapcsolót nyugalmi állásban mutatja; a löketet a kocsi_rev_c_ellenorzes.py méri)
MUKODTETES = {("Roller", "Double approach cam under carriage"),
              ("Roller plunger", "Double approach cam under carriage"),
              ("Elastomer buffer", "Lower chassis - DWG Kontur and Perem holes")}  # a gumiütköző a végállás


def levelek(c, ut=""):
    nev = f"{ut}/{c.label}" if ut else c.label
    if c.children:
        for ch in c.children:
            yield from levelek(ch, nev)
    elif c.solids():
        # a levél saját helye a szülők helyével együtt: a Pos(x) * összeállítás csak a szülőt mozgatja
        yield nev, (c.moved(c.parent.global_location) if c.parent is not None else c)


def kozel(a, b, tav):
    ba, bb = a.bounding_box(), b.bounding_box()
    return (ba.min.X - tav <= bb.max.X and bb.min.X - tav <= ba.max.X and ba.min.Y - tav <= bb.max.Y
            and bb.min.Y - tav <= ba.max.Y and ba.min.Z - tav <= bb.max.Z and bb.min.Z - tav <= ba.max.Z)


def hezag(a, b):
    """Pozitív: távolság; negatív: közös térfogat (mm³ előjellel)."""
    d = a.distance_to(b)
    if d > 1e-6:
        return d
    kozos = a & b
    return -kozos.volume if kozos is not None and kozos.solids() else 0.0


def legkisebb(as_, bs, tav=2.0, kihagy=lambda na, nb: False):
    best = (float("inf"), "", "")
    for na, a in as_:
        for nb, b in bs:
            if kihagy(na, nb) or not kozel(a, b, tav):
                continue
            h = hezag(a, b)
            if h < best[0]:
                best = (h, na, nb)
    return best


fix = [lv for c in g.gerenda() for lv in levelek(c)]
ut = list(levelek(g.ut()))


def ablak(reszek, x0, x1):
    """A hosszú fix részek az [x0, x1] sávra vágva: a 4 m-es sínfalak teljes hosszát fölösleges mérni."""
    sav = g.doboz(x0, x1, 400, -400, -500, 500, "", "")
    out = []
    for n, r in reszek:
        b = r.bounding_box()
        if b.max.X < x0 or b.min.X > x1:
            continue
        if b.size.X > 400:
            r = r & sav
            if r is None or not r.solids():
                continue
        out.append((n, r))
    return out


def utolso(n):
    return n.rsplit("/", 1)[-1].rsplit(".", 1)[0]


def mukodtet(na, nb):
    return (utolso(nb), utolso(na)) in MUKODTETES or (utolso(na), utolso(nb)) in MUKODTETES


print("1) Kocsi a fix részekhez, a teljes úton")
for x in HELYZETEK:
    kocsi = list(levelek(g.kocsi(x)))
    kozeli = ablak(fix, x - 30, x + 250)
    # a sínpárhoz a kocsi hozzáér (oldalvezetés a vezetőfalon, gumi a futóperemen), de nem lóghat bele
    h, na, nb = legkisebb(kocsi, [f for f in kozeli if f[0].startswith("sinpar")])
    print(f"   x = {x:7.1f}: sínpár {h:6.2f} mm  ({utolso(na)} ↔ {utolso(nb)})")
    assert h >= 0.0, (x, h, na, nb)
    h, na, nb = legkisebb(kocsi, [f for f in kozeli if not f[0].startswith("sinpar")], kihagy=mukodtet)
    print(f"   x = {x:7.1f}: többi fix rész {h:6.2f} mm  ({na} ↔ {nb})")
    assert h > 0.3, (x, h, na, nb)
    for na, a in kocsi:
        for nb, b in kozeli:
            if mukodtet(na, nb) and kozel(a, b, 0.0) and hezag(a, b) < 0:
                print(f"      működtet: {utolso(nb)} ← {utolso(na)}")

print("2) Szíj a fix részekhez (a saját tárcsáján kívül) és a kocsihoz (a szíjvégeken kívül)")
for x in HELYZETEK:
    szij = list(levelek(g.szij(x)))
    h, na, nb = legkisebb(szij, fix, kihagy=lambda a, b: "tarcsa" in b)
    print(f"   x = {x:7.1f}: fix részek {h:6.2f} mm  ({utolso(na)} ↔ {nb})")
    assert h > 0.3, (x, h, na, nb)
    kocsi = list(levelek(g.kocsi(x)))
    h, na, nb = legkisebb(szij, kocsi, kihagy=lambda a, b: utolso(b) in (
        "Belt", "Spring end belt", "Clamp strap", "Belt clamp base", "Clamp cap", "Spring hook"))
    print(f"   x = {x:7.1f}: kocsi {h:6.2f} mm  ({utolso(na)} ↔ {nb})")
    assert h > 0.3, (x, h, na, nb)
for nev in ("hajtotarcsa", "terelotarcsa"):
    t = next(b for n, b in fix if nev in n)
    iv = next(b for n, b in levelek(g.szij(0.0)) if ("hajto" if "hajto" in nev else "terelo") in n and "iv-" in n)
    print(f"   {nev}: szíj belső síkja ↔ tárcsa {t.distance_to(iv):.2f} mm")

print("3) Talaj: kerekek és talp az úton, lézertáv")
for nev in ("gumiabroncs", "talp"):
    for n, a in fix:
        if utolso(n) == nev:
            h = hezag(a, ut[0][1])
            print(f"   {n}: {h:.2f} mm")
            assert -1.0 <= h <= 0.5, (n, h)
for x in HELYZETEK[1:-1]:
    s = g.lezer_sugar(x).bounding_box()
    print(f"   x = {x:7.1f}: lézerablak – út {s.size.Z:.1f} mm")
    assert 20.0 <= s.size.Z <= 500.0, s.size.Z
also = g.SZIJ_Z - g.TARCSA_PD
print(f"   a visszatérő szíjág alja Z = {also - g.SZIJ_V / 2:.1f}, az út felett "
      f"{also - g.SZIJ_V / 2 - g.TALAJ_Z:.1f} mm")
print("OK")

"""A teljes KELE útkeresztszelvény-mérő: gerenda, hajtás, szíj, kerekes vég, szintezőláb, telep és a rev C kocsi.

Koordináták: a sínpár (sinpar.step) rendszere. X a gerenda hossza mentén a hajtásvég felé,
Y = -rajzi Y (a két sínfal Y = +4 … -104), Z = 0 a kocsi felső lemezének felső síkja alapállásban.
A kocsi X helyzete a felső lemez bal szélének X-e (alapállás: 0).

Forrás: a meglévő STEP-ek (sínpár, végütközők, kapcsolók, kábelköteg, kocsi) és a 2017-es építési fotók
(archiv/prototipus/Képek/Építés (2017)). Ahol nincs méret, ott a fotóból becsült érték áll, BECSLÉS jelöléssel.

Futtatás: cad run mechanika/kocsi-3d/kele_gep.py
Ellenőrzés: cad run mechanika/kocsi-3d/kele_gep_ellenorzes.py
"""
import math

import build123d as bd
from cad import model, step

import kocsi_rev_c as k

# --- Sínpár és szíj -------------------------------------------------------------------------
SIN_X = (-240.0, 3760.0)  # sinpar.step
SIN_Y = (4.0, -104.0)  # a két sínfal külső síkja
SZIJ_Y = (-44.5, -59.5)  # 15 mm; 1,5 mm-re a polcon álló S2/S3/S5 testétől (Y -43), a tárcsán 2 mm-rel kint
SZIJ_V = 2.8  # a kocsimodell szíjvastagsága
SZIJ_Z = -31.4  # felső ág osztóvonala, a kocsi bal szíjvégének közepe (alvaz.step)
KOCSI_SZIJ = ((-10.0, -31.4), (216.0, -20.6))  # bal és jobb szíjvég a kocsin (X, Z), kocsihoz képest
TARCSA_FOG = 30  # BECSLÉS a fotó alapján (20170105_160952583)
TARCSA_PD = 5.0 * TARCSA_FOG / math.pi  # 47,75 mm osztókör
TARCSA_Z = SZIJ_Z - TARCSA_PD / 2  # tengelymagasság, a visszatérő ág Z = SZIJ_Z - PD
HAJTO_X = 3800.0  # hajtótárcsa tengelye
TERELO_X = -300.0  # terelőtárcsa tengelye (feszíthető)

# --- Talaj és út ----------------------------------------------------------------------------
KEREK = (260.0, 85.0)  # 4.10/3.50-4 talicskakerék, Ø × szélesség (fotó: 20170109_125821919)
TALAJ_Z = -210.0  # a kerékkel meghatározott útszint: a sín alja 148 mm-rel az út felett
KEREK_X = -360.0
KEREK_Z = TALAJ_Z + KEREK[0] / 2
UT = (-700.0, 4300.0, 450.0, -550.0)  # X0, X1, Y0, Y1
UT_DOMBORUSAG = 40.0  # a tetőszelvény magassága középen, BECSLÉS
UT_KOZEP = (1760.0, 1990.0)  # tető közepe és félszélessége X-ben

# --- Végkeretek (horganyzott perforált lemez, 2 mm) -----------------------------------------
KERET_Z = (-97.0, -16.0)  # alaplemez alja – fedőlemez teteje; a jobb ütközőnél a felső szíjág Z -19,9-ig ér
HAJTOKERET_X = (3740.0, 3880.0)
KEREKKERET_X = (-442.0, -220.0)
LEMEZ_V = 2.0
ORSO_HAJTO = (3860.0, -50.0)  # M16 szintezőorsó a hajtásvégen, hajtókarral (fotó: 20170123_161049651)
ORSO_D = 16.0
TALP = (70.0, 10.0)
TELEP_X = (-660.0, -500.0)  # 2 × 12 V ólomakku lemezdobozban, a kerekek mögött (fotó: 20170123_135256974)
AKKU = (151.0, 65.0, 94.0)

KOCSI_HOME = -103.0  # az S5 kapcsolási tartományának közepe (kocsi_rev_c_ellenorzes: d = 95–110,9)
KOCSI_MERES = 1660.0  # a kocsi az út közepe felett
KOCSI_JOBB = 3460.0  # a jobb Hall (3470,1) előtt


def doboz(x0, x1, y0, y1, z0, z1, label, color):
    b = bd.Pos((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2) * bd.Box(abs(x1 - x0), abs(y1 - y0), abs(z1 - z0))
    b.label, b.color = label, color
    return b


def henger_y(x, z, y0, y1, d, label, color):
    """Y irányú henger (tengely, tárcsa, kerék)."""
    c = bd.Pos(x, (y0 + y1) / 2, z) * bd.Rot(90, 0, 0) * bd.Cylinder(d / 2, abs(y1 - y0))
    c.label, c.color = label, color
    return c


def henger_z(x, y, z0, z1, d, label, color):
    c = bd.Pos(x, y, z0) * bd.Cylinder(d / 2, z1 - z0, align=(bd.Align.CENTER, bd.Align.CENTER, bd.Align.MIN))
    c.label, c.color = label, color
    return c


# --- Javított végütközők: szíjkivágás és a merevítőperem a polc külső szélén ------------------
def vegutkozok():
    """A vegutkozok.step a szíj útjával összeegyeztetve; idempotens, többször is futtatható.

    A felső szíjág Z = -32,8 … -30 a végkereszttartók teteje (Z = -31) alatt fut, ezért azokba
    22 × 6 mm-es kivágás kerül. A konzolpolc kocsi felőli peremét (Y -47 … -45) a visszatérő ág
    (Y -44,5 … -59,5, Z -80,6 … -77,8) keresztezné, ezért a perem a polc külső szélére (Y -25 … -23) kerül.
    Ugyanez az ág a polctartó függőleges karimáján is átmenne, abba 22 × 9 mm-es kivágás kerül.
    """
    kivagas = doboz(-1e4, 1e4, -62.0, -40.0, -36.0, -30.0, "", "")
    karima_kivagas = doboz(-1e4, 1e4, -62.0, -40.0, -84.0, -75.0, "", "")
    reszek = []
    for c in step.read(k.REV_B / "vegutkozok.step").children:
        if c.label == "End member with local bracket holes":
            c = c - kivagas
            c.label = "End member with local bracket holes"
        elif c.label == "Bracket mounting flange":
            c = c - karima_kivagas
            c.label = "Bracket mounting flange"
        elif c.label == "Folded stiffening lip":
            b = c.bounding_box()
            c = bd.Pos(0, -23.0 - b.max.Y, 0) * c
            c.label = "Folded stiffening lip"
        c.color = c.color or bd.Color("#8d939b")
        reszek.append(c)
    return bd.Compound(children=reszek, label="vegutkozok")


# --- Szíj -------------------------------------------------------------------------------------
def szij_ag(x1, z1, x2, z2, label):
    h = SZIJ_V / 2
    profil = bd.Polygon((x1, z1 - h), (x2, z2 - h), (x2, z2 + h), (x1, z1 + h), align=None)
    s = bd.extrude(bd.Plane.XZ.offset(-SZIJ_Y[0]) * profil, SZIJ_Y[0] - SZIJ_Y[1], dir=(0, -1, 0))
    s.label, s.color = label, "#1e1e1e"
    return s


def szij_iv(x, oldal, label):
    """Fél gyűrű a tárcsán; oldal = -1 a bal (terelő), +1 a jobb (hajtó) tárcsán."""
    r = TARCSA_PD / 2
    gyuru = henger_y(x, TARCSA_Z, *SZIJ_Y, 2 * (r + SZIJ_V / 2), "", "") - henger_y(
        x, TARCSA_Z, *SZIJ_Y, 2 * (r - SZIJ_V / 2), "", "")
    fel = doboz(x, x + oldal * (r + 5), 10, -70, TARCSA_Z - r - 5, TARCSA_Z + r + 5, "", "")
    s = gyuru & fel
    s.label, s.color = label, "#1e1e1e"
    return s


def szij(kocsi_x):
    (bx, bz), (jx, jz) = KOCSI_SZIJ
    also = SZIJ_Z - TARCSA_PD
    return bd.Compound(children=[
        szij_ag(TERELO_X, SZIJ_Z, kocsi_x + bx, bz, "felso-ag-bal"),
        szij_ag(kocsi_x + jx, jz, HAJTO_X, SZIJ_Z, "felso-ag-jobb"),
        szij_ag(TERELO_X, also, HAJTO_X, also, "visszatero-ag"),
        szij_iv(TERELO_X, -1, "iv-terelo"),
        szij_iv(HAJTO_X, +1, "iv-hajto"),
    ], label="szij-HTD-5M-15")


def tarcsa(x, label):
    d = TARCSA_PD - SZIJ_V  # a szíj belső síkjáig
    yk = (SZIJ_Y[0] + SZIJ_Y[1]) / 2
    test = henger_y(x, TARCSA_Z, SZIJ_Y[0] + 0.5, SZIJ_Y[1] - 0.5, d, "", "")
    p1 = henger_y(x, TARCSA_Z, SZIJ_Y[0] + 2.0, SZIJ_Y[0] + 0.5, TARCSA_PD + 6, "", "")
    p2 = henger_y(x, TARCSA_Z, SZIJ_Y[1] - 0.5, SZIJ_Y[1] - 2.0, TARCSA_PD + 6, "", "")
    agy = henger_y(x, TARCSA_Z, yk + 14, yk - 14, 26, "", "")
    t = bd.Part() + [test, p1, p2, agy]
    t.label, t.color = label, "#2b2b2b"
    return t


# --- Hajtásvég ----------------------------------------------------------------------------------
def keret(x0, x1, label, lyukak=()):
    """Két oldallemez a sínfalakon kívül, alap-, fedő- és véglemez; lyukak: Z irányú Ø-k (x, y, d)."""
    z0, z1 = KERET_Z
    v = LEMEZ_V
    y0, y1 = SIN_Y  # az alap-, fedő- és véglemez a két oldallemez között
    vegx = (x1 - v, x1) if x0 > 0 else (x0, x0 + v)
    lemezek = [
        doboz(x0, x1, SIN_Y[0], SIN_Y[0] + v, z0, z1, "oldallemez-kulso", "#a9b0b6"),
        doboz(x0, x1, SIN_Y[1], SIN_Y[1] - v, z0, z1, "oldallemez-belso", "#a9b0b6"),
        doboz(x0, x1, y0, y1, z0, z0 + v, "alaplemez", "#a9b0b6"),
        doboz(x0, x1, y0, y1, z1 - v, z1, "fedolemez", "#a9b0b6"),
        doboz(*vegx, SIN_Y[0], SIN_Y[1], z0 + v, z1 - v, "veglemez", "#a9b0b6"),
    ]
    for x, y, d in lyukak:
        furat = henger_z(x, y, z0 - 1, z1 + 1, d, "", "")
        lemezek = [l - furat if l.label in ("alaplemez", "fedolemez") else l for l in lemezek]
        for l, n in zip(lemezek, ("oldallemez-kulso", "oldallemez-belso", "alaplemez", "fedolemez", "veglemez")):
            l.label, l.color = n, "#a9b0b6"
    return bd.Compound(children=lemezek, label=label)


def hajtasveg():
    x, z = HAJTO_X, TARCSA_Z
    y_kulso = SIN_Y[0] + LEMEZ_V  # +6
    tengely = henger_y(x, z, y_kulso + 40, SIN_Y[1] - LEMEZ_V - 14, 12, "tengely-D12", "#c8ccd0")
    csapagyak = [doboz(x - 22, x + 22, y_kulso, y_kulso + 12, z - 22, z + 22, "csapagy-motoroldal", "#3a3f44"),
                 doboz(x - 22, x + 22, SIN_Y[1] - LEMEZ_V, SIN_Y[1] - LEMEZ_V - 12, z - 22, z + 22,
                       "csapagy-tuloldal", "#3a3f44")]
    tengelykapcsolo = henger_y(x, z, y_kulso + 14, y_kulso + 40, 25, "tengelykapcsolo", "#c0392b")
    tarto = doboz(x - 35, x + 35, y_kulso + 40, y_kulso + 43, z - 35, z + 35, "motortarto-lemez", "#b8bcc2")
    tavtartok = [henger_y(x + dx, z + dz, y_kulso, y_kulso + 40, 8, "tavtarto", "#b8bcc2")
                 for dx in (-28, 28) for dz in (-28, 28)]
    motor = doboz(x - 28.2, x + 28.2, y_kulso + 43, y_kulso + 119, z - 28.2, z + 28.2, "motor-NEMA23", "#2b2b2b")
    keret_ = keret(*HAJTOKERET_X, "hajtokeret", lyukak=[(*ORSO_HAJTO, ORSO_D + 1)])
    fedel = [doboz(HAJTOKERET_X[0], HAJTOKERET_X[1], 128, SIN_Y[1] - LEMEZ_V, KERET_Z[1], KERET_Z[1] + 1,
                   "burkolat-teto", "#d5d8dc"),
             doboz(HAJTOKERET_X[0], HAJTOKERET_X[1], 128, 127, KERET_Z[0], KERET_Z[1], "burkolat-oldal",
                   "#d5d8dc")]
    fedel[0] = fedel[0] - henger_z(*ORSO_HAJTO, -50, 50, ORSO_D + 1, "", "")
    fedel[0].label, fedel[0].color = "burkolat-teto", "#d5d8dc"
    s1 = [doboz(3790, 3830, 70, 110, KERET_Z[1] + 1, KERET_Z[1] + 36, "S1-vesz-doboz", "#f1c40f"),
          henger_z(3810, 90, KERET_Z[1] + 36, KERET_Z[1] + 52, 40, "S1-vesz-gomb", "#c0392b")]
    return bd.Compound(children=[keret_, tengely, *csapagyak, tengelykapcsolo, tarto, *tavtartok, motor,
                                 tarcsa(x, "hajtotarcsa-30T"), *fedel, *s1], label="hajtasveg")


def szintezolab():
    x, y = ORSO_HAJTO
    orso = henger_z(x, y, TALAJ_Z + TALP[1], 60, ORSO_D, "orso-M16", "#c8ccd0")
    talp = henger_z(x, y, TALAJ_Z, TALAJ_Z + TALP[1], TALP[0], "talp", "#3a3f44")
    anya = henger_z(x, y, KERET_Z[0] + LEMEZ_V, KERET_Z[0] + LEMEZ_V + 13, 26, "", "") - henger_z(
        x, y, KERET_Z[0], 0, ORSO_D, "", "")
    anya.label, anya.color = "hegesztett-anya-M16", "#7f8c8d"
    agy = henger_z(x, y, 40, 60, 30, "", "") - henger_z(x, y, 39, 61, ORSO_D, "", "")
    agy.label, agy.color = "hajtokar-agy", "#b8bcc2"
    kar = doboz(x - 12, x + 150, y - 12.5, y + 12.5, 60, 68, "hajtokar", "#b8bcc2")
    fogo = henger_z(x + 138, y, 68, 168, 25, "hajtokar-fogantyu", "#ecf0f1")
    return bd.Compound(children=[orso, talp, anya, agy, kar, fogo], label="szintezolab-hajtasveg")


def telep():
    x0, x1 = TELEP_X
    y0, y1, z0, z1 = 20.0, -120.0, -120.0, -15.0
    v = 1.0
    hely = doboz(x0 + v, x1 - v, y0 - v, y1 + v, z0 + v, z1 + 1, "", "")
    tartaly = doboz(x0, x1, y0, y1, z0, z1, "", "") - hely
    tartaly.label, tartaly.color = "telepdoboz", "#d5d8dc"
    akkuk = [doboz(x0 + 4, x0 + 4 + AKKU[0], y0 - 3 - i * (AKKU[1] + 2), y0 - 3 - i * (AKKU[1] + 2) - AKKU[1],
                   z0 + v, z0 + v + AKKU[2], f"akku-12V-{i + 1}", "#1d1f21") for i in range(2)]
    # két laposvas tartókar a kerékkeret véglemezéig, a két kerék közötti sávban
    karok = [doboz(x1, KEREKKERET_X[0], y, y - 10, KERET_Z[0], KERET_Z[0] + 6, f"tartokar-{i + 1}", "#a9b0b6")
             for i, y in enumerate((-5.0, -85.0))]
    return bd.Compound(children=[tartaly, *akkuk, *karok], label="telep-2x12V")


# --- Kerekes vég (terelőtárcsa, feszítő, szállítókerekek) -------------------------------------
def kerekes_veg():
    x0, x1 = KEREKKERET_X
    keret_ = keret(x0, x1, "kerekkeret")
    z = TARCSA_Z
    terelo_tengely = henger_y(TERELO_X, z, SIN_Y[0] + LEMEZ_V, SIN_Y[1] - LEMEZ_V, 10, "terelotengely-D10", "#c8ccd0")
    feszitok = [henger_x(x0 + LEMEZ_V, TERELO_X - 14, y, z, 8, f"feszitocsavar-M8", "#c8ccd0") for y in (-20.0, -80.0)]
    tengely = henger_y(KEREK_X, KEREK_Z, 100, -205, 20, "kerektengely-D20", "#c8ccd0")
    kerekek = []
    for yk in (SIN_Y[0] + 8 + KEREK[1] / 2, SIN_Y[1] - 8 - KEREK[1] / 2):
        gumi = henger_y(KEREK_X, KEREK_Z, yk + KEREK[1] / 2, yk - KEREK[1] / 2, KEREK[0], "", "") - henger_y(
            KEREK_X, KEREK_Z, yk + 50, yk - 50, 130, "", "")
        gumi.label, gumi.color = "gumiabroncs", "#1b1b1b"
        felni = henger_y(KEREK_X, KEREK_Z, yk + 30, yk - 30, 130, "felni", "#bdc3c7")
        kerekek += [gumi, felni]
    return bd.Compound(children=[keret_, terelo_tengely, *feszitok, tarcsa(TERELO_X, "terelotarcsa-30T"),
                                 tengely, *kerekek], label="kerekes-veg")


def henger_x(x0, x1, y, z, d, label, color):
    c = bd.Pos((x0 + x1) / 2, y, z) * bd.Rot(0, 90, 0) * bd.Cylinder(d / 2, abs(x1 - x0))
    c.label, c.color = label, color
    return c


# --- Út és lézersugár ---------------------------------------------------------------------------
def ut_z(x):
    xc, f = UT_KOZEP
    u = (x - xc) / f
    return TALAJ_Z + UT_DOMBORUSAG * max(0.0, 1 - u * u)


def ut():
    x0, x1, y0, y1 = UT
    xs = [x0 + (x1 - x0) * i / 60 for i in range(61)]
    profil = bd.Polygon(*[(x, ut_z(x)) for x in xs], (x1, TALAJ_Z - 60), (x0, TALAJ_Z - 60), align=None)
    u = bd.extrude(bd.Plane.XZ.offset(-y0) * profil, y0 - y1, dir=(0, -1, 0))
    u.label, u.color = "ut-tetoszelveny", "#5d6164"
    return u


def lezer_sugar(kocsi_x):
    x, y, z = kocsi_x + 106.7, -72.0, -80.7  # a Leuze optikai ablakának közepe (szenzorok.step)
    s = henger_z(x, y, ut_z(x), z, 2.0, "lezersugar", "#ff2a2a")
    return s


# --- Összeállítás ---------------------------------------------------------------------------------
def gerenda():
    return [
        k.importalt(k.REV_B / "sinpar.step", "sinpar"),
        vegutkozok(),
        k.importalt(k.REV_B / "rogzitett-kabelkoteg.step", "rogzitett-kabelkoteg"),
        k.importalt(k.REV_B / "S2-bal-tulfutas.step", "S2-bal-tulfutas"),
        k.importalt(k.REV_B / "S5-HOME.step", "S5-HOME"),
        k.importalt(k.REV_B / "S3-jobb-tulfutas.step", "S3-jobb-tulfutas"),
        k.magnes_oszlopok(),
        hajtasveg(),
        szintezolab(),
        telep(),
        kerekes_veg(),
    ]


def kocsi(x):
    return bd.Compound(children=[bd.Pos(x, 0, 0) * r for r in k.reszek(fedeles=True)], label="kocsi-rev-C")


def gep(kocsi_x, label):
    return bd.Compound(children=[*gerenda(), kocsi(kocsi_x), szij(kocsi_x), lezer_sugar(kocsi_x), ut()],
                       label=label)


@model
def kele_gep():
    """Mérés: a kocsi az út közepe felett."""
    return gep(KOCSI_MERES, "kele-gep-meres")


@model
def kele_gep_home():
    """Referenciafelvétel: a kocsi rámpája az S5 HOME kapcsolót nyitja."""
    return gep(KOCSI_HOME, "kele-gep-home")


@model
def kele_gep_jobb():
    """A kocsi a jobb lágy végállás (Hall) előtt."""
    return gep(KOCSI_JOBB, "kele-gep-jobb")


def reszlet(kocsi_x, x0, x1, label):
    """Nézeti kivágás: a gép részei, amelyek X-ben belelógnak az [x0, x1] sávba; a sínpár és a szíj levágva."""
    sav = doboz(x0, x1, 300, -300, -400, 400, "", "")
    reszek = []
    for c in [*gerenda(), kocsi(kocsi_x), szij(kocsi_x)]:
        for r in c.children or [c]:
            b = r.bounding_box()
            if b.max.X < x0 or b.min.X > x1:
                continue
            if b.min.X < x0 or b.max.X > x1:
                vagott = r & sav
                if not vagott.solids():
                    continue
                vagott.label, vagott.color = r.label, r.color
                r = vagott
            reszek.append(r)
    return bd.Compound(children=reszek, label=label)


@model
def kele_hajtasveg():
    """Nézet: hajtásvég, telep, szintezőláb; a kocsi a jobb Hall előtt."""
    return reszlet(KOCSI_JOBB, 3350.0, 4060.0, "kele-hajtasveg")


@model
def kele_kerekes_veg():
    """Nézet: kerekes vég, terelőtárcsa, S2/S5; a kocsi a HOME-on."""
    return reszlet(KOCSI_HOME, -680.0, 250.0, "kele-kerekes-veg")


@model
def kele_meres():
    """Nézet: mérés közben, a lézersugár az útig; az út és a sínpár a kocsi környezetére vágva."""
    x0, x1 = KOCSI_MERES - 250.0, KOCSI_MERES + 450.0
    r = reszlet(KOCSI_MERES, x0, x1, "kele-meres")
    u = ut() & doboz(x0, x1, 250, -350, -400, 0, "", "")
    u.label, u.color = "ut-tetoszelveny", "#5d6164"
    return bd.Compound(children=[*r.children, u, lezer_sugar(KOCSI_MERES)], label="kele-meres")


@model
def vegutkozok_javitott():
    return vegutkozok()


if __name__ == "__main__":
    vegutkozok_javitott()
    kele_gep()
    kele_gep_home()
    kele_gep_jobb()
    kele_hajtasveg()
    kele_kerekes_veg()
    kele_meres()

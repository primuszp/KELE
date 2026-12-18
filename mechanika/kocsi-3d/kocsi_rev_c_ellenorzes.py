"""A rev C kocsi méretellenőrzése: KiCad-NYÁK ↔ mechanika egyezése és pontos hézagok.

Futtatás a repó gyökeréből: cad run mechanika/kocsi-3d/kocsi_rev_c_ellenorzes.py
Hibás illesztésnél AssertionError-ral áll le.
"""
import re
import sys
from pathlib import Path

import build123d as bd

sys.path.insert(0, str(Path(__file__).resolve().parent))
import kocsi_rev_c as k  # noqa: E402

PCB = Path(__file__).resolve().parent / "../../elektronika/rev-c/kele-c.kicad_pcb"
TUR = 0.01  # mm, koordináta-egyezés


def kicad_geometria():
    t = PCB.read_text()
    # gr_* blokkok az Edge.Cuts rétegen
    blokkok = []
    for m in re.finditer(r"\(gr_(rect|line|arc|circle)\b", t):
        d, i = 0, m.start()
        while True:
            d += {"(": 1, ")": -1}.get(t[i], 0)
            if d == 0:
                break
            i += 1
        b = t[m.start():i]
        if '(layer "Edge.Cuts")' in b:
            pt = {n: (float(x), float(y)) for n, x, y in re.findall(r"\((start|mid|end|center) ([-\d.]+) ([-\d.]+)\)", b)}
            blokkok.append((m.group(1), pt))
    (_, r), = [b for b in blokkok if b[0] == "rect"]
    keret = (*r["start"], *r["end"])
    (_, c), = [b for b in blokkok if b[0] == "circle"]
    w04 = (*c["center"], ((c["end"][0] - c["center"][0]) ** 2 + (c["end"][1] - c["center"][1]) ** 2) ** 0.5)
    # belső kivágások: közös végpontú szakaszok összefüggő láncai
    csoportok = []
    for pt in (pt for typ, pt in blokkok if typ in ("line", "arc")):
        uj = list(pt.values())
        kapcs = [g for g in csoportok if pt["start"] in g or pt["end"] in g]
        for g in kapcs:
            csoportok.remove(g)
            uj += g
        csoportok.append(uj)
    kivagas = [(min(x for x, _ in g), min(y for _, y in g), max(x for x, _ in g), max(y for _, y in g)) for g in csoportok]
    furatok = [(float(x), float(y)) for x, y in re.findall(r'\(footprint "MountingHole:[^"]+"[\s\S]*?\n\t\t\(at ([\d.]+) ([\d.]+)', t)]
    return keret, sorted(furatok), kivagas, w04


def kicad_vs_mechanika():
    keret, furatok, kivagas, w04 = kicad_geometria()
    print("1) KiCad NYÁK ↔ paraméteres mechanika")
    assert all(abs(a - b) < TUR for a, b in zip(keret, k.PANEL_XY)), (keret, k.PANEL_XY)
    print(f"   panelkeret {keret} = modell")
    assert len(furatok) == 4 and all(min(abs(fx - x) + abs(fy - y) for x, y in k.FURAT_XY) < TUR for fx, fy in furatok), furatok
    print(f"   4 szerelőfurat egytengelyű a bakokkal: {furatok}")
    x0, y0, sx, sy = k.DOBOZ_XY
    belso = (x0 + k.FAL, y0 + k.FAL, x0 + sx - k.FAL, y0 + sy - k.FAL)
    rés = (keret[0] - belso[0], keret[1] - belso[1], belso[2] - keret[2], belso[3] - keret[3])
    print(f"   panelél → belső fal: bal {rés[0]:.2f}, felső {rés[1]:.2f}, jobb {rés[2]:.2f}, alsó {rés[3]:.2f} mm")
    assert min(rés) > 0
    # a fém- és dobozfenék nyílása a NYÁK-kivágáson belül van-e (a kábel a NYÁK-on is átfér)
    nyil = {"W07": (k.W07_NYILAS[0], k.W07_NYILAS[1]), "W03": (k.W03_NYILAS[0], k.W03_NYILAS[1])}
    for nev, ((cx, cy), (nx, ny)) in nyil.items():
        kv = min(kivagas, key=lambda r: abs((r[0] + r[2]) / 2 - cx) + abs((r[1] + r[3]) / 2 - cy))
        marg = (cx - nx / 2 - kv[0], cy - ny / 2 - kv[1], kv[2] - (cx + nx / 2), kv[3] - (cy + ny / 2))
        kozep = ((kv[0] + kv[2]) / 2 - cx, (kv[1] + kv[3]) / 2 - cy)
        print(f"   {nev}: NYÁK-kivágás {kv[2]-kv[0]:.1f} × {kv[3]-kv[1]:.1f}, fenéknyílás {nx} × {ny}, peremtöbblet {min(marg):.2f} mm, középeltérés {kozep[0]:+.2f}/{kozep[1]:+.2f}")
        assert min(marg) >= 0 and max(map(abs, kozep)) < TUR
    (cx, cy), d = k.W04_NYILAS
    print(f"   W04: NYÁK Ø{2*w04[2]:.1f} a ({w04[0]}, {w04[1]}) ponton, fenék Ø{d}, középeltérés {w04[0]-cx:+.2f}/{w04[1]-cy:+.2f}")
    assert abs(w04[0] - cx) < TUR and abs(w04[1] - cy) < TUR and 2 * w04[2] >= d


def gyujt(shape, nev):
    for c in shape.children:
        if c.label == nev:
            return c
    raise KeyError(nev)


def hezag(a, b):
    return a.distance_to(b)


def hezagok():
    print("2) Pontos hézagok (OpenCascade BRepExtrema)")
    ossz = k.kocsi_rev_c_nyitott().shape
    doboz, panel, szer = (gyujt(ossz, n) for n in ("doboz", "panel-rev-C", "szerelvenyek"))
    lap = max(panel.solids(), key=lambda s: s.bounding_box().size.X * s.bounding_box().size.Y if s.bounding_box().size.Z < 1.7 else 0)
    pb = panel.bounding_box()
    also = pb.min.Z - k.FENEK_Z[1]
    print(f"   panel alatti legkisebb rés (lábvég → dobozfenék): {also:.3f} mm  (panel alatt {k.PANEL_Z - k.FENEK_Z[1]:.1f} mm)")
    assert also > 0.5
    teto = max(pb.max.Z, szer.bounding_box().max.Z)
    print(f"   legmagasabb elem Z {teto:.2f} → fedél belső síkja {k.DOBOZ_TETO_Z}: {k.DOBOZ_TETO_Z - teto:.2f} mm")
    assert teto < k.DOBOZ_TETO_Z
    eredm = {}
    for kabel in ("W03", "W04", "W07", "W08"):
        c = gyujt(ossz, kabel)
        # a tömszelence a falra ül fel (érintkezés, nem ütközés), a hézag a kábelé
        c = bd.Compound([s for s in c.children if "gland" not in (s.label or "")]) if c.children else c
        eredm[kabel] = (hezag(c, doboz), hezag(c, lap))
        print(f"   {kabel}: doboz {eredm[kabel][0]:.2f} mm, NYÁK-hordozó {eredm[kabel][1]:.2f} mm")
    w01 = [c for c in szer.children if c.label == "W01"][0]
    print(f"   W01: doboz {hezag(w01, doboz):.2f} mm, NYÁK-hordozó {hezag(w01, lap):.2f} mm")
    # J9 programozódugó függőleges útja levett fedéllel (12 × 14 mm, a rev B próbatest szerint)
    j9 = bd.Pos(153.73, -14.46, k.PANEL_Z + 1.6 + 8.5) * bd.Box(12, 14, k.DOBOZ_TETO_Z - (k.PANEL_Z + 10.1), align=(bd.Align.CENTER, bd.Align.CENTER, bd.Align.MIN))
    akad = {"doboz": doboz, "W08": gyujt(ossz, "W08"), "W01": w01}
    for c in panel.children:
        if c.bounding_box().max.Z > k.PANEL_Z + 1.7 and "2x03" not in (c.label or ""):
            akad[c.label] = c
    leg = sorted(((hezag(j9, s), n) for n, s in akad.items()))[:3]
    print("   J9 dugóút legközelebbi akadályai: " + ", ".join(f"{n} {d:.2f} mm" for d, n in leg))
    assert all(d > 0 for d, _ in leg)
    for kabel, (dd, dl) in eredm.items():
        assert dd > 0 and dl > 0, kabel


def hall_vegallasok():
    """Sorrend a gerenda mentén és szabad út: HOME (S5) → Hall → túlfutás (S2/S3) → ütköző."""
    print("3) Hall-végállások")
    from cad import step
    M = k.REV_B
    ossz = k.kocsi_rev_c_nyitott().shape
    rampa = max(step.read(M / "kocsi-rampa.step").solids(), key=lambda s: s.volume)
    rb = rampa.bounding_box()
    sik = rampa & bd.Pos(0, 0, rb.min.Z) * bd.Box(1000, 1000, 0.02, align=(bd.Align.CENTER, bd.Align.CENTER, bd.Align.MIN))
    fb = sik.bounding_box()  # a teljesen benyomó sík rámpaszakasz
    gorgo = {}
    for n in ("S2-bal-tulfutas", "S5-HOME", "S3-jobb-tulfutas"):
        r = [c for c in step.read(M / f"{n}.step").children if c.label == "Roller"][0].bounding_box()
        assert abs(r.max.Z - rb.max.Z) < 0.5 or r.max.Z > rb.min.Z, n  # a görgő a rámpa útjában van
        gorgo[n] = (r.min.X + r.max.X) / 2
    veg = step.read(M / "vegutkozok.step")
    buf = sorted((c.bounding_box() for c in veg.children if c.label == "Elastomer buffer"), key=lambda b: b.min.X)
    # a kocsi elmozdulása balra (d) és jobbra (e) az alapállásból; ütközés a gumibaknál
    savos = [s for c in ossz.children for s in c.solids()
             if s.bounding_box().max.Y > buf[0].min.Y and s.bounding_box().min.Y < buf[0].max.Y
             and s.bounding_box().max.Z > buf[0].min.Z and s.bounding_box().min.Z < buf[0].max.Z]
    d_max = min(s.bounding_box().min.X for s in savos) - buf[0].max.X
    e_max = buf[1].min.X - max(s.bounding_box().max.X for s in savos)
    s5_be, s5_teli = rb.min.X - gorgo["S5-HOME"], fb.min.X - gorgo["S5-HOME"]
    s2_be = rb.min.X - gorgo["S2-bal-tulfutas"]
    s3_be = gorgo["S3-jobb-tulfutas"] - rb.max.X
    d_hall = k.HALL_X[0] - k.MAGNES_X[0]
    e_hall = k.MAGNES_X[1] - k.HALL_X[1]
    print(f"   balra: S5 HOME {s5_be:.1f}–{s5_teli:.1f}, Hall-bal {d_hall:.1f}, S2 eleje {s2_be:.1f}, ütköző {d_max:.1f} mm")
    print(f"   jobbra: Hall-jobb {e_hall:.1f}, S3 eleje {s3_be:.1f}, ütköző {e_max:.1f} mm")
    assert s5_teli + 10 <= d_hall <= s2_be - 10, "a bal Hall nem az S5 és S2 között kapcsol"
    assert e_hall <= s3_be - 10 and s3_be < e_max, "a jobb Hall nem az S3 előtt kapcsol"
    # a másik oldali mágnest a tartomány végéig sem érhetik el
    assert k.HALL_X[1] - d_max > k.MAGNES_X[0] + 10 and k.HALL_X[0] + e_max < k.MAGNES_X[1] - 10
    # szabad út: az oszlop és a mágnes YZ-sávjában a kocsinak semmije sincs, bárhol áll
    mag = k.magnes_oszlopok()
    mb = mag.bounding_box()
    sav = bd.Pos(-1000, mb.min.Y, mb.min.Z) * bd.Box(6000, mb.size.Y, mb.size.Z, align=(bd.Align.MIN,) * 3)
    sav_hezag = min((c.distance_to(sav), c.label) for c in ossz.children if c.solids())
    print(f"   a mágnessáv (bármely kocsihelyzetben) legközelebbi kocsiteste: {sav_hezag[1]} {sav_hezag[0]:.2f} mm")
    assert sav_hezag[0] > 0.5, sav_hezag
    tok_z = min(s.bounding_box().min.Z for s in k.hall_tartok().solids())
    legres = tok_z - mb.max.Z
    print(f"   légrés szenzor ↔ mágnes {legres:.2f} mm")
    assert 2.0 <= legres <= 6.0, legres
    # rögzített részek: az oszlop ne érjen a kapcsolókhoz és a konzolhoz csak alul
    for n in ("S2-bal-tulfutas", "S5-HOME", "S3-jobb-tulfutas"):
        h = min(mag.distance_to(s) for s in step.read(M / f"{n}.step").solids())
        print(f"   mágnesoszlop ↔ {n}: {h:.2f} mm")
        assert h > 0.5, n
    # az oszlop talpa teljes egészében a konzolpolcon áll (XY-ban)
    polcok = [c.bounding_box() for c in veg.children if c.label == "Local slotted switch shelf"]
    for o in (c for c in mag.children if c.label.startswith("magnesoszlop")):
        ob = o.bounding_box()
        assert any(p.min.X <= ob.min.X and ob.max.X <= p.max.X and p.min.Y <= ob.min.Y and ob.max.Y <= p.max.Y
                   and abs(ob.min.Z - p.max.Z) < 0.01 for p in polcok), f"{o.label} nem a polcon áll"
    print("   mágnesoszlopok a konzolpolcon állnak")


if __name__ == "__main__":
    kicad_vs_mechanika()
    hezagok()
    hall_vegallasok()
    print("OK")

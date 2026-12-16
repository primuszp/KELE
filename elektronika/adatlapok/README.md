# KELE · rev B adatlapok

A két KiCad-kapcsolás **100 cikkszámos beültetési helyéhez** van helyi PDF. Az azonos sorozatba tartozó változatok közös adatlapot használhatnak. A rendelési számot a megfelelő sorban kell kiválasztani. A TP1 csupasz mérőpad, a H1–H4 mindkét panelen rögzítőfurat.

| Jegyzék | Pozíció | Különböző cikkszám | Tartalom |
| --- | ---: | ---: | --- |
| [C.1 mérő- és vezérlőpanel](c1.md) | 83 | 36 | ATmega, érzékelőillesztők, referencia, hajtásjelek és passzív alkatrészek |
| [P1 táp- és rádiópanel](p1.md) | 17 | 15 | Tápvédelem, átalakítók, rádióillesztés és JST csatlakozók. Külön tétel a két TR5 foglalat. |

[KiCad- és méretellenőrzés](../../docs/rev-b-meretellenorzes.md) · [Rendszerrajz](../rendszer/kele-rendszer.kicad_sch) · [Kábeljegyzék](../../docs/akkumulator-es-kabelkoteg.md) · [Kocsi és rögzítések](../../mechanika/kocsi-3d/README.md)

## A kocsi érzékelői és a gerendavégi hajtás

| Jel | Egység | Helyi forrás |
| --- | --- | --- |
| B1 | Leuze ODSL 8/D4-400-S12 | [Kézikönyv](leuze-odsl8-muszaki-leiras.pdf), 4.1 és 4.3 ábra · [A példány típustáblája](leuze-tipustabla.jpg) |
| B2 | Kübler 8.IS40.22121 | [IS40](kuebler-is40.pdf), a 2. PDF-oldalon méretek és bekötés |
| A4 | HM-10 BLE | [V303 modulleírás](hm-10-v303.pdf). A hordozó méretét és a tényleges modulváltozatot külön kell ellenőrizni. |
| M1 | Klavio NEMA 23, 23LC064-025-8W-F10 | [Kereshető adatlap](23lc064-025-8w-f10.pdf) · [Eredeti szkennelt példány](klavio-nema23-v1-szkennelt.pdf) |
| A3 | T2CNC meghajtó | [Meglévő készülék fényképe](../../archiv/prototipus/Képek/Építés%20(2017)/20170210_144325249_iOS.jpg). A pontos típus és a hozzá tartozó adatlap hiányzik. |

### M1 azonosítása

Mindkét Klavio dokumentum a négyoldalas 1.0 változat. Az 1. oldalon a **23LC064-025-8W-F10-1.5** sor tartozik a [korábban azonosított motorhoz](../../archiv/tervelozmenyek/hardware/sanguino/alkatreszjegyzek.md). A szkennelt példány több típust sorol fel, önmagában nem azonosítja a felszerelt motort.

- **1. oldal** — 1,8°/lépés, 1,5 Nm, 0,89 kg, 64 mm házhossz, F10 tengely. Tekercsenként 1,25 A, 1,2 Ω, 1,5 V és 2,1 mH.
- **2. oldal** — 56,2 ± 0,5 mm homlokméret, Ø5 mm furatok, a vízszintesen méretezett osztás 47,1 ± 0,2 mm, központosító Ø38,1 ± 0,1 mm, tengelykinyúlás 20,6 ± 1 mm, lapolás hossza 15 mm. A másik irány osztását, a tengelyátmérőt és a tárcsa helyzetét a gépen is mérni kell.
- **3–4. oldal** — tekercspárok és kötésváltozatok. A [tervezett soros kötés](../../docs/akkumulator-es-kabelkoteg.md) színei egyeznek a 4. oldallal. Az árambeállításhoz még kell az A3 típusa és az áramérték értelmezése.

## Még azonosítandó vagy kiválasztandó tételek

| Csoport | Mi hiányzik a véglegesítéshez? |
| --- | --- |
| BT1, A1, A2, F0, F1, F4, K1, SR1, S0–S5 | Pontos típusok és adatlapok. A rendszerrajz funkciókat ad meg. A kapcsolók működtetési útja, rögzítése és a terhelések DC adatai különösen fontosak. |
| Kocsiszerelés | DIP-40 foglalat, rövidzárdugó, Phoenix ellendarabok, tüskesorok kábeloldali párjai, krimpérintkezők, tényleges M12 dugók és HM-10 hordozó. A megnevezett JST házak a [P1 jegyzékben](p1.md) szerepelnek. |
| Mechanika és W01–W08 | Görgők, szíj és tárcsa, lánc, kábelek, tömszelencék, élvédők, doboz és távtartók. Kereskedelmi alkatrésznél cikkszám és méretlap, egyedi darabnál ellenőrzött méretrajz szükséges. |

## Az adatlapok eredete

A [panel](panel/) mappában a panelalkatrészek adatlapjai találhatók. A korábban hivatkozott teljes IC-adatlapok és rendszerleírások a jelen mappában maradtak. Az új PDF-ek letöltési helyét a két jegyzék **Forrás** hivatkozásai rögzítik, köztük gyártói dokumentumok forgalmazói másolatait is.

A korábbi automatikus letöltés naplói a [C.1](../kicad/datasheets/manifest.json) és a [P1](../tap-radio/datasheets/manifest.json) projektben maradtak. A régi, TSR 1-2450 néven letöltött [YLPTEC katalóguslap](../tap-radio/datasheets/ylptec-tsr-1-24xx-nem-traco.pdf) más gyártóhoz tartozik. P1.U1 forrása a [TRACO Power TSR 1 adatlapja](panel/traco-tsr1.pdf). A régi általános Murata katalógus helyett P1.C4-hez a [pontos GRM31MR71H104KA01 specifikáció](panel/grm31mr71h104ka01.pdf) tartozik.

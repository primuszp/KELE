# KELE · Keresztszelvény Egyenetlenség Letapogató Eszköz

**Rev C.0 · kézzel szerelhető egypaneles prototípus** — [KiCad-projekt](elektronika/rev-c/kele-c.kicad_pro) · [Huzalozott NYÁK](elektronika/rev-c/kele-c.kicad_pcb) · [Kocsi 3D](elektronika/rev-c/kele-kocsi-rev-c.step) · [1:1 szerelési rajz](elektronika/rev-c/kele-rev-c-1-1.pdf) · [Kapcsolási rajz](elektronika/rev-c/kele-c.pdf) · [Alkatrészlista](elektronika/rev-c/alkatreszlista.md) · [Döntések és beépítés](elektronika/rev-c/README.md)

[Fejlesztési állapot](docs/allapot.md) · [Adatlapjegyzék](elektronika/adatlapok/README.md) · [Rev B archívum](archiv/rev-b/)

A KELE gerendán futó mérőkocsival veszi fel az út keresztszelvényét. **A jelenlegi rev C.0 egyetlen, kézzel szerelhető panel a kocsi dobozában**, a rev B két paneljének (C.1 főpanel és P1 táp- és rádiópanel) feladatát egyesíti. A rev B terve az [archívumban](archiv/rev-b/) maradt meg. A kocsin lévő ATmega1284P összerendeli a kocsi helyét, a Leuze lézertávolságát és a Kübler két dőlésszögét. A tervezett kezelőfelület Bluetooth LE kapcsolaton kommunikáló mobiltelefon.

## Projektmappák

| Mappa | Tartalom |
| --- | --- |
| [elektronika/](elektronika/) | [Egypaneles rev C.0](elektronika/rev-c/README.md) · [Rendszerbekötés](elektronika/rendszer/kele-rendszer.pdf) · [Alkatrész-adatlapok](elektronika/adatlapok/README.md) |
| [mechanika/](mechanika/) | A mérőkocsi [alvázrajza](mechanika/kele-car.dwg), a rev C kocsi [paraméteres modellje](mechanika/kocsi-3d/kocsi_rev_c.py) és [méretellenőrzése](mechanika/kocsi-3d/kocsi_rev_c_ellenorzes.py), a [beépítési leírás](mechanika/kocsi-3d/README.md) méretekkel, és a [teljes gép modellje](mechanika/kocsi-3d/kele_gep.py) a hajtással, a szíjjal és a kerekes véggel. |
| [docs/](docs/) | [Rendszerterv](docs/rendszerterv.md) · [Bekötési táblázat](docs/bekotes.md) · [Táp és kábelkötegek](docs/akkumulator-es-kabelkoteg.md) · [Szenzorok és kalibrálás](docs/szenzorok.md) · [Firmware-specifikáció](docs/firmware-specifikacio.md) · [Fejlesztési állapot](docs/allapot.md) |
| [archiv/](archiv/README.md) | **Korábbi változatok, korai fázisok; panelt csak a rev C-ből gyárts.** **Rev B:** [C.1 főpanel](archiv/rev-b/fopanel/README.md) · [P1 táp- és rádiópanel](archiv/rev-b/tap-radio/README.md) · [mechanika](archiv/rev-b/mechanika/README.md) · [méretellenőrzés](archiv/rev-b/meretellenorzes.md) · [felülvizsgálat](archiv/rev-b/felulvizsgalat.md) · [Sanguino A.3 és B.1 hordozópanelek](archiv/sanguino/hordozopanel/README.md) · [Eredeti prototípus, forráskód, mérések és felvételek](archiv/forrasjegyzek.md) |

**Fájlnevek:** kisbetű, ékezet és szóköz nélkül, kötőjellel (`kele-kocsi-rev-c.step`); a Python-fájlokban aláhúzás. A mappák leírása `README.md`. Kivétel, mert a név azonosító: a KiCad-könyvtárak és footprintek, valamint az archivált Windows- és Arduino-források és Gerber-fájlok belső nevei.

Az eredeti prototípust a Soproni Egyetem Erdőmérnöki Kar Erdőfeltárási Kutatócsoportja készítette. Közreműködők: Markó Gergely, Primusz Péter és Péterfalvi József. [Az eredeti prototípus működés közben](https://www.youtube.com/watch?v=7qt-DjLZIYU)

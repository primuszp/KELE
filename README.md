# KELE · Keresztszelvény Egyenetlenség Letapogató Eszköz

**Rev C.0 · kézzel szerelhető egypaneles prototípus** — [KiCad-projekt](elektronika/rev-c/kele-c.kicad_pro) · [Huzalozott NYÁK](elektronika/rev-c/kele-c.kicad_pcb) · [Kocsi 3D](elektronika/rev-c/KELE-kocsi-rev-C.step) · [1:1 szerelési rajz](elektronika/rev-c/KELE-rev-C-1-1.pdf) · [Kapcsolási rajz](elektronika/rev-c/kele-c.pdf) · [Döntések és beépítés](elektronika/rev-c/DESIGN.md)

[Rev B méretellenőrzés és beépítési kérdések](docs/rev-b-meretellenorzes.md) · [Adatlapjegyzék](elektronika/adatlapok/README.md)

A KELE gerendán futó mérőkocsival veszi fel az út keresztszelvényét. **A rev B változatban két panelt terveztünk a kocsira.** Alul a C.1 mérő- és vezérlőpanel, fölötte négy közös távtartón a P1 táp- és rádiópanel kap helyet. A kocsin lévő ATmega1284P összerendeli a kocsi helyét, a Leuze lézertávolságát és a Kübler két dőlésszögét. A tervezett kezelőfelület Bluetooth LE kapcsolaton kommunikáló mobiltelefon.

## Projektmappák

| Mappa | Tartalom |
| --- | --- |
| [elektronika/](elektronika/) | [Egypaneles rev C.0](elektronika/rev-c/DESIGN.md) · **Rev B** [C.1 mérő- és vezérlőpanel](elektronika/kicad/README.md) · [P1 táp- és rádiópanel](elektronika/tap-radio/README.md) · [Rendszerbekötés](elektronika/rendszer/kele-rendszer.pdf) · [Alkatrész-adatlapok](elektronika/adatlapok/README.md) |
| [mechanika/](mechanika/) | A mérőkocsi [alvázrajza](mechanika/kele_car.dwg), [3D modellje (STEP)](mechanika/kocsi-3d/KELE-kocsi-rev-B.step), [beépítési dokumentációja](mechanika/kocsi-3d/README.md) és [1:1 beépítési sablonja](mechanika/kocsi-c1-illesztes-1-1.pdf). |
| [docs/](docs/) | [Rendszerterv](docs/rendszerterv.md) · [Bekötési táblázat](docs/bekotes.md) · [Szenzorok és kalibrálás](docs/szenzorok.md) · [Firmware-specifikáció](docs/firmware-specifikacio.md) · [Fejlesztési állapot](docs/allapot.md) |
| [archiv/](archiv/README.md) | **Korábbi változatok.** [Sanguino A.3 és B.1 hordozópanelek](archiv/tervelozmenyek/hardware/sanguino/hordozopanel/README.md) · [Eredeti prototípus, forráskód, mérések és felvételek](archiv/forrasjegyzek.md) |

Az eredeti prototípust a Soproni Egyetem Erdőmérnöki Kar Erdőfeltárási Kutatócsoportja készítette. Közreműködők: Markó Gergely, Primusz Péter és Péterfalvi József. [Az eredeti prototípus működés közben](https://www.youtube.com/watch?v=7qt-DjLZIYU)

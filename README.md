# KELE · Keresztszelvény Egyenetlenség Letapogató Eszköz

A KELE gerendán futó mérőkocsival veszi fel az út keresztszelvényét. **A kocsin két panel működését terveztük meg.** Alul a C.1 mérő- és vezérlőpanel, fölötte négy közös távtartón a P1 táp- és rádiópanel kap helyet. A kocsin lévő ATmega1284P összerendeli a kocsi helyét, a Leuze lézertávolságát és a Kübler két dőlésszögét. A tervezett kezelőfelület Bluetooth LE kapcsolaton kommunikáló mobiltelefon.

| Mit keresel? | Hol találod? |
| --- | --- |
| Teljes rendszerterv | [Olvasható rendszerterv](docs/rendszerterv.md) · [Nyomtatható PDF](docs/rendszerterv.pdf) |
| Elektronika megnyitása vagy módosítása | [KiCad C.1](elektronika/kicad/kele-c1.kicad_pro) · [Kapcsolási rajz PDF](elektronika/kicad/kele-c1.pdf) · [Beültetési rajz](elektronika/kicad/beultetes.svg) |
| 24 V-os telep, tápelosztás és a teljes köteg | [Kapocsrajz PDF](elektronika/rendszer/kele-rendszer.pdf) · [Szerkeszthető KiCad-rendszerrajz](elektronika/rendszer/kele-rendszer.kicad_pro) · [P1 táp- és rádiópanel](elektronika/tap-radio/README.md) · [Kábelezés és tápvédelem](docs/akkumulator-es-kabelkoteg.md) |
| Szenzorok, kábelek, csatlakozók és jelszintek | [Szenzorleírás és kalibrálás](docs/szenzorok.md) · [C.1 bekötési táblázat](docs/bekotes.md) |
| Alkatrészek és gyártói dokumentumok | [C.1 panel alkatrészjegyzéke](elektronika/alkatreszjegyzek.md) · [Adatlapok](elektronika/adatlapok/README.md) |
| Működés, készültség és nyitott próbák | [Rendszerterv](docs/rendszerterv.md) · [Fejlesztési állapot](docs/allapot.md) · [Felülvizsgálat, rev B javaslatok](docs/felulvizsgalat.md) · [kicad-happy ellenőrzés](docs/kicad-happy-felulvizsgalat.md) · [Firmware-specifikáció](docs/firmware-specifikacio.md) |
| Beépítés a kocsira | [Gerendavégek, HOME és működtetőrámpa](mechanika/kocsi-3d/gerenda-vegallasok.png) · [Mindkét panel a kocsin, KiCad 3D](mechanika/kocsi-3d/README.md) · [Teljes beültetés és huzalozás](mechanika/kocsi-3d/aramkori-elrendezes.html) · [Kábelutak felülnézetben](mechanika/kocsi-c1-kabelutak-felulnezet.png) · [1:1 beépítési sablon](mechanika/kocsi-c1-illesztes-1-1.pdf) · [Kocsi alvázrajza](mechanika/kele_car.dwg) · [Érzékelők és kábelút](mechanika/kocsi-szenzorkabelek.svg) · [Panelméret és rögzítés](elektronika/kicad/README.md) |
| Eredeti kód, mérési adatok, építési felvételek, korábbi elektronikák | [Archívum](archiv/README.md) |

Az eredeti prototípust a Soproni Egyetem Erdőmérnöki Kar Erdőfeltárási Kutatócsoportja készítette. Közreműködők: Markó Gergely, Primusz Péter és Péterfalvi József. [Az eredeti prototípus működés közben](https://www.youtube.com/watch?v=7qt-DjLZIYU)

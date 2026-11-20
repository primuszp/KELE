# Adat- és forrásjegyzék

| Anyag | Elsődleges forrás | Felhasználás |
| --- | --- | --- |
| Archivált mérési példa | [HF.kele](prototipus/Programoz%C3%A1s/KELE%20Desktop/HF.kele) | Szelvényazonosító, fotóhivatkozás és pontpárok, tizedesvesszővel. A fájl a korábbi desktop kiadáshoz tartozik. |
| Mérési próba | [SCAN_próba1.xlsx](prototipus/Documents/SCAN_pr%C3%B3ba1.xlsx) | Az eredeti szkennelési próba munkafüzete. |
| Dőlésmérő és hajtás | [Emelési méréssor](prototipus/Documents/Inclinometer.txt), [dőlésmérő-munkafüzet](prototipus/Documents/Inclinometer.xlsx), [motoridőzítés](prototipus/Documents/Motor%20id%C5%91z%C3%ADt%C3%A9s.xlsx) | Az új analóg bemenet és a hajtás próbatervezésének alapanyagai. |
| Villamos rendszer | [Eredeti működésleírás](prototipus/Documents/KELE%20vez%C3%A9rl%C3%A9s.txt), [szalagkábel](prototipus/Programoz%C3%A1s/KELE%20Source2/KELE/Szalagk%C3%A1bel.txt), [lézerkábel fotója](prototipus/Documents/K%C3%A1bel%20bek%C3%B6t%C3%A9s%20%28Leutz%29.jpg), [alkatrészfotók](prototipus/Alkatr%C3%A9szek) | Tápkörök, végállások, csatlakozók azonosítása. A színeket folytonosságméréssel ellenőrizd. |
| Mechanika és NYÁK | [Vázrajzok és NYÁK](prototipus/Documents), [kocsi DWG](../mechanika/kele_car.dwg) és [Sprint-Layout tervek](tervelozmenyek/Layout) | Eredeti szerkeszthető rajzok. |
| Terepi és építési dokumentáció | [Fotók](prototipus/K%C3%A9pek), [bemutatófelvétel](prototipus/Vide%C3%B3k) | A fotómappák a mérési helyszín és időpont, illetve az építés szerint csoportosulnak. |
| Szoftvergenerációk | [Korai forrás](prototipus/Programoz%C3%A1s/KELE%20Source1), [Source2](prototipus/Programoz%C3%A1s/KELE%20Source2), [desktop kiadás](prototipus/Programoz%C3%A1s/KELE%20Desktop) | A minta betöltését a hozzá tartozó klienssel vizsgáld. A Source2 olvasója és írója külön [projektformátumot](prototipus/Programoz%C3%A1s/KELE%20Source2/KELE/Project/C_Project.cs) kezel. |
| Kísérletek és ötletek | [Arduino](prototipus/Code), [jegyzetek](prototipus/Jegyzetek), [profilométer-ötletek](prototipus/%C3%96tletek) | Részegységpróbák és tervezési előzmények. |

Új méréssorhoz javasolt könyvtár: `data/ÉÉÉÉ-HH-NN_helyszín/`. A nyers mérés mellé kerüljön a szelvényazonosító, a mértékegység, a haladási irány, a hardver- és firmware-verzió, a kalibráció azonosítója és a kapcsolódó fotó neve. A származtatott profilt külön fájlban tárold, hogy az eredeti mérésből újraszámítható legyen.

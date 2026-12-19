# Adat- és forrásjegyzék

| Anyag | Elsődleges forrás | Felhasználás |
| --- | --- | --- |
| Archivált mérési példa | [HF.kele](prototipus/programozas/kele-desktop/HF.kele) | Szelvényazonosító, fotóhivatkozás és pontpárok, tizedesvesszővel. A fájl a korábbi desktop kiadáshoz tartozik. |
| Mérési próba | [scan-proba1.xlsx](prototipus/dokumentumok/scan-proba1.xlsx) | Az eredeti szkennelési próba munkafüzete. |
| Dőlésmérő és hajtás | [Emelési méréssor](prototipus/dokumentumok/inclinometer.txt), [dőlésmérő-munkafüzet](prototipus/dokumentumok/inclinometer.xlsx), [motoridőzítés](prototipus/dokumentumok/motor-idozites.xlsx) | Az új analóg bemenet és a hajtás próbatervezésének alapanyagai. |
| Villamos rendszer | [Eredeti működésleírás](prototipus/dokumentumok/kele-vezerles.txt), [szalagkábel](prototipus/programozas/kele-source2/KELE/Szalagk%C3%A1bel.txt), [lézerkábel fotója](prototipus/dokumentumok/kabel-bekotes-leutz.jpg), [alkatrészfotók](prototipus/alkatreszek) | Tápkörök, végállások, csatlakozók azonosítása. A színeket folytonosságméréssel ellenőrizd. |
| Mechanika és NYÁK | [Vázrajzok és NYÁK](prototipus/dokumentumok), [kocsi DWG](../mechanika/kele-car.dwg) és [Sprint-Layout tervek](prototipus/sprint-layout) | Eredeti szerkeszthető rajzok. |
| Terepi és építési dokumentáció | [Fotók](prototipus/kepek), [bemutatófelvétel](prototipus/videok) | A fotómappák a mérési helyszín és időpont, illetve az építés szerint csoportosulnak. |
| Szoftvergenerációk | [Korai forrás](prototipus/programozas/kele-source1), [Source2](prototipus/programozas/kele-source2), [desktop kiadás](prototipus/programozas/kele-desktop) | A minta betöltését a hozzá tartozó klienssel vizsgáld. A Source2 olvasója és írója külön [projektformátumot](prototipus/programozas/kele-source2/KELE/Project/C_Project.cs) kezel. |
| Kísérletek és ötletek | [Arduino](prototipus/arduino-probak), [jegyzetek](prototipus/jegyzetek), [profilométer-ötletek](prototipus/otletek) | Részegységpróbák és tervezési előzmények. |

Új méréssorhoz javasolt könyvtár: `data/ÉÉÉÉ-HH-NN_helyszín/`. A nyers mérés mellé kerüljön a szelvényazonosító, a mértékegység, a haladási irány, a hardver- és firmware-verzió, a kalibráció azonosítója és a kapcsolódó fotó neve. A származtatott profilt külön fájlban tárold, hogy az eredeti mérésből újraszámítható legyen.

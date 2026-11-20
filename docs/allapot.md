# Fejlesztési állapot · C.1

A tároló aktív változata a foglalatos ATmega1284P-PU-val készült egypaneles elektronika. **A terv huzalozott és ellenőrzött. A teljes mérőrendszer fizikai működése még nincs igazolva.**

| Terület | Kész | Következő igazolás |
| --- | --- | --- |
| Elektronika | Kapcsolási rajz, panel, saját alkatrészkönyvtárak, beültetési rajz. ERC: 0 hiba és 0 figyelmeztetés. DRC: 0 szabálysértés és 0 bekötetlen pad. A kapcsolás és a panel összevetése 246 egyező számozott padot adott. | Beültetés, tápok és fogyasztás mérése, ISP, órajel, UART és FRAM próbája. [ERC](../elektronika/kicad/C1-ERC.rpt) · [DRC](../elektronika/kicad/C1-DRC.rpt) |
| Mechanika | 155 × 84 mm-es panel, négy Ø3,2 mm-es furat, 145 × 74 mm osztás. A doboz tervezett alapterülete 196 × 96 mm. | Az ezüst lemez 200 × 100 mm-es feltételezésének ellenőrzése. Kábelablak, furatok, dugók, fedélmagasság és teljes kocsiút bemérése. |
| Szenzorok | Azonosított típusok, kábelkiosztás, 180 Ω-os X/Y mérőág, kalibrálási eljárás. | Ismert távolság- és szögpontok mérése, kétcsatornás 24 V-os félrekötési hőpróba, zajmérés a működő hajtás mellett. |
| Hajtás és táp | Motoradatlap, meghajtókapcsok, védőkör és biztosított ágak terve. | Meghajtó pontos típusa, optobemenetek és időzítés, fázisáram, lépés/mm, kábelvégi feszültség és tényleges fékút. |
| Szoftver | Mérési ciklus, két UART, nyugtázott BLE-átvitel, FRAM-napló és hibakezelés terve. | C.1 firmware és mobilalkalmazás implementálása, kapcsolatvesztési és tápmegszakítási próbák, ismert profil oda-vissza mérése. |

Gyártáskor a C.1 KiCad-projektből kell új CAM-csomagot előállítani és a kontúrt, furatokat, rétegeket visszaellenőrizni. A tárolóban megőrzött A.3 Gerber-csomag archív. [KiCad-forrás](../elektronika/kicad/kele-c1.kicad_pro) · [Integrációs átvétel](rendszerterv.md#integrációs-átvétel)

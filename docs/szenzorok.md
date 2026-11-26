# Szenzorok és kalibrálás

## Leuze ODSL 8/D4-400-S12

Az 50039615 cikkszámú lézer az alváz aljáról méri a felület távolságát. Tartománya 20–400 mm, a beépített példány címkéje 18–30 V DC, 30 mA. A nyolcpólusú M12 kábel az alsó lemezen át a felső lemez meglévő, 25 × 20 mm-es, R5 nyílásához, onnan J1-re vezet. A C.1-en az U1 fogadja az RS-232 adatot. Az UART1 beállítása 9600 baud, 8N1. A két bájt jelölőbitje sorrendben 0 és 1. Az összeállított nyers érték a két felső hét bites rész összefűzése, az első bájt adja az alsó hét bitet. Az átszámítást ismert céltávolságokon, a felszerelt kocsin kell ellenőrizni. [Adatlap](../elektronika/adatlapok/leuze-odsl8-muszaki-leiras.pdf) · [Típustábla](../elektronika/adatlapok/leuze-tipustabla.jpg) · [Archív kábelszerelési fotók](../archiv/tervelozmenyek/hardware/sanguino/lezer-rs232/README.md)

## Kübler 8.IS40.22121

Az alváz tetején, az ezüst platform alatt rögzített 60 × 30 × 20 mm-es érzékelő két tengelyen ±45°-ot mér. Csak a kábele jut fel a felső lemez tervezett külön furatán át J2-höz. Tápja 10–30 V DC. A két 4–20 mA-es kimenet terhelhetősége tengelyenként 200 Ω, ebbe a vezeték ellenállása is beleszámít. A C.1-en mindkét tengely saját 180 Ω-os eredő söntöt, védett bemenetet és ADC-csatornát kap. [Gyártói adatlap](../elektronika/adatlapok/kuebler-is40.pdf) · [Típustábla és eredeti mérési bizonyíték](../archiv/tervelozmenyek/hardware/sanguino/dolesmero/README.md)

| Szög | Áram | Feszültség | Névleges 10 bites ADC-kód, 5,00 V referencia |
| ---: | ---: | ---: | ---: |
| −45° | 4 mA | 0,72 V | 147 |
| 0° | 12 mA | 2,16 V | 442 |
| +45° | 20 mA | 3,60 V | 737 |

A névleges képlet mindkét tengelyre fokban **0,15258789 × ADC − 67,5**. A végleges kalibrációhoz vízszintes állásban rögzítsd az X és Y nyers nullpontját. Ismert pozitív és negatív szögnél számold külön a két meredekséget az ismert szögkülönbség és a mért kódkülönbség hányadosaként. Tengelyenként a korrigált szög a saját meredekség és a nullponttól vett kódeltérés szorzata. Köztes szöggel, mindkét irányból ellenőrizd a pontosságot. A rekord tartalmazza a kalibráció verzióját. A régi 220 Ω-os próbához illesztett állandók kizárólag az archív mérésre érvényesek.

[A két szenzor kábelútja](../mechanika/kocsi-szenzorkabelek.svg) · [Vezetékszínek és kiosztás](bekotes.md)

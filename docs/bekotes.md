# C.1 · Bekötés és jelszintek

A sorszámok a panel 1-es padjától indulnak. Az M12 betét számozását a szenzor csatlakozórajza adja meg. A Leuze színei a KELE eredeti kábelének kézzel feljegyzett erei. A kábelt csatlakoztatás előtt érintkezőről érintkezőre ellenőrizni kell. [Kapcsolási rajz](../elektronika/kicad/kele-c1.pdf)

| Panel | Kábel és funkció érintkezősorrendben | Illesztés |
| --- | --- | --- |
| J1 Leuze | 1 +24S → M12/1 piros · 2 GND → M12/3 fekete · 3 ← M12/6 sárga, szenzor Tx · 4 → M12/2 fehér, szenzor Rx | Bipoláris RS-232 ↔ U1 MAX3232 ↔ 5 V-os UART1. Szenzor Tx → PD2/DIP16, PD3/DIP17 → szenzor Rx. Teach ér külön szigetelve. |
| J2 Kübler | 1 +24S → M12/1 barna · 2 GND → M12/3 kék · 3 ← M12/4 fekete, X · 4 ← M12/2 fehér, Y | Tengelyenként 4–20 mA → 180 Ω eredő → védett analóg bemenet. X → PA0/DIP40, Y → PA1/DIP39. Szürke M12/5 teach ér külön szigetelve. |
| J3 táp | 1 biztosított +24S · 2 közös 0 V · 3 szabályozott +5L · 4 szabályozott +3V3 | A szabályozók külsők. A 24 V a szenzorokhoz, az 5 V a logikához, a 3,3 V a rádióhoz kerül. A motor tápja külön ágon fut. |
| J5 BLE | 1 +3V3 · 2 GND · 3 modul TX · 4 modul RX · 5 PIO1 | TX és PIO1 → 5 V-os HCT125 → PD0 és PB3. PD1 → 1 kΩ/2 kΩ osztó → modul RX. A kiosztás a KELE-adapteré. |
| J7 meghajtó | 1 PUL+ · 2 PUL− · 3 DIR+ · 4 DIR− · 5 ENA+ · 6 ENA− | A páratlan kapcsok +5L-en vannak. PD5, PD6, PD7 MOSFET-en át húzza le a megfelelő negatív kapcsot. Az 5 V-os közös anódos üzem, a bemeneti áram és az ENA polaritása a konkrét meghajtón igazolandó. |
| J8 végállások | 1 HOME · 2 GND · 3 END · 4 GND · 5 K1 visszajelzés · 6 GND | 5 V-ra felhúzott, potenciálmentes érintkezők. PB4/DIP5, PB1/DIP2, PB2/DIP3. A helyi STOP külön hardveres ágon tiltja a hajtást. |
| J9 ISP | 1 MISO · 2 +5L · 3 SCK · 4 MOSI · 5 RESET · 6 GND | A programozó a célpanel 5 V-os szintjéhez igazodik. Egyszerre egy forrás táplálja az 5 V-os sínt. |

J1, J2 és J3 azonos pólusszámú Phoenix Contact csatlakozók. A végleges kábelkötegekhez felirat és egymást kizáró mechanikai kódolás szükséges. A 2 × 3 pólusú ISP-tüskesoron az 1-es érintkezőt kell a programozókábellel egyeztetni. A motor nyolc erének soros vagy párhuzamos kötését a választott fázisáram és a [motoradatlap](../elektronika/adatlapok/23lc064-025-8w-f10.pdf) határozza meg.

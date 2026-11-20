# KELE alkatrészjegyzék és villamos illesztések

**Archív tervdokumentum.** Az aktuális változat a [KELE C.1](../../../../elektronika/kicad/README.md).



A hordozópaneles kivitelben a korábbi MAX3232 modult egy MAX3232ESE+ és öt kondenzátor váltja ki. A panelváltozat alkatrészértékei és csatlakozói a [Rev A tervben](hordozopanel/README.md) találhatók.

Egy mérőkocsi és egy vezérlődoboz összeállítása a [teljes bekötési rajzhoz](bekotes.svg). A **meglévő** jelölés projektfotóval, adatlap-azonosítással vagy kábeljegyzettel alátámasztott alkatrészt jelent. A **tervezett** tételek az új kapcsolás részei. A **méretezendő** tételeknél az utolsó oszlop vagy a záró táblázat adja meg a kiválasztási feltételt. Az adatlapok a KELE tárolóban, az [adatlapok mappában](../../../../elektronika/adatlapok) találhatók.

## Főegységek

| Db | Alkatrész és állapot | Lényeges adatok, feladat | Helyi forrás |
| ---: | --- | --- | --- |
| 1 | Sanguino, ATmega1284P-PU · tervezett | Kész 5 V-os, 16 MHz-es panel, DIP-40. 128 KiB flash, 16 KiB SRAM, két hardveres USART, 10 bites ADC. Az 5 V a szabályozott panelbemenetre kerül. | [Sanguino v1.0 szerelés](../../../../elektronika/adatlapok/sanguino-v10-szereles.pdf) · [MCU-adatlap](../../../../elektronika/adatlapok/atmega1284p.pdf) · [lábkiosztás](../../../../elektronika/adatlapok/atmega1284p-labkiosztas.pdf) |
| 1 | Leuze ODSL 8/D4-400-S12 · meglévő | Cikkszám 50039615. Mérési tartomány 20–400 mm, felbontás ≤0,1 mm. A konkrét példány címkéje 18–30 V DC, 30 mA. +24S táplálás, M12/8, folyamatos bináris adat RS-232-n. | [Típustábla](../../../../elektronika/adatlapok/leuze-tipustabla.jpg) · [műszaki leírás, 3.3.2 és 4. fejezet](../../../../elektronika/adatlapok/leuze-odsl8-muszaki-leiras.pdf) |
| 1 | MAX3232 panel · a videó példánya | Két adó és két vevő, 3,0–5,5 V IC-táp, beépített töltőszivattyú. Kész panel külső Tx/Rx/Vcc/Gnd tüskesorral, +5L tápról. A Sanguinóhoz egy vevőcsatorna szükséges. | [Maxim IC-adatlap](../../../../elektronika/adatlapok/max3232.pdf) · [tényleges panel és kábel](lezer-rs232/README.md) |
| 1 | Kübler 8.IS40.22121 · azonosított | Két tengely, ±45°, M12/5, 10–30 V DC, 4–20 mA tengelyenként. Megengedett terhelés ≤200 Ω/kimenet. | [IS40 adatlap](../../../../elektronika/adatlapok/kuebler-is40.pdf) · [Típustábla és próbapad](dolesmero/README.md) |
| 1 | NEMA 23, 23LC064-025-8W-F10 · azonosított | Két fázis, nyolc ér, 1,8°/teljes lépés, 1,5 Nm, 1,25 A/tekercs. Az adatlapon a -1.5 sorhoz 1,2 Ω és 2,1 mH tartozik tekercsenként. | [Motoradatlap, 1. és 4. oldal](../../../../elektronika/adatlapok/23lc064-025-8w-f10.pdf) |
| 1 | PUL/DIR/ENA léptetőmeghajtó · meglévő | 20–50 V DC, két motorfázis, DIP-es áram- és lépésszám-beállítás. A dokumentált állás 1600 impulzus/fordulat. A konkrét típus adatlapját a házjelölés alapján még azonosítani kell. | [Címketáblázat](../../../prototipus/K%C3%A9pek/%C3%89p%C3%ADt%C3%A9s%20%282017%29/20170130_091406692_iOS.jpg) · [kapcsolóállás](../../../prototipus/K%C3%A9pek/%C3%89p%C3%ADt%C3%A9s%20%282017%29/20170210_144300625_iOS.jpg) |
| 1 + 2 + 1 | MB85RC256V FRAM + buszfelhúzók + hidegítés · tervezett | 32 KiB, 2,7–5,5 V; a tervben +5L, két 4,7 kΩ és 100 nF. I²C napló a telefon nyugtájáig. | [Gyártói adatlap](../../../../elektronika/adatlapok/mb85rc256v.pdf) · [méretezés és visszaállítás](rendszerterv.md) |
| 1 | HM-10 BLE–UART · tervezett jelölt | A V303 dokumentum szerinti csupasz modul 3,3 V-os. Mobiltelefonhoz BLE periféria, UART alapérték 9600, 8N1. TX=1, RX=2, VCC=12, PIO1=24; a hordozópanel kivezetéseit külön azonosítsd. | [HM-10, 3–4. és 6–9. oldal](../../../../elektronika/adatlapok/hm-10-v303.pdf) |
| 1 | SN74HCT125 · tervezett | Négy neminvertáló háromállapotú puffer. +5L táplálás, két csatorna a BLE TX és PIO1 3,3 V-os jeleihez. 4,5–5,5 V tápnál VIH ≥2,0 V, VIL ≤0,8 V bemeneti követelmény. | [TI adatlap, Recommended Operating Conditions](../../../../elektronika/adatlapok/sn74hct125.pdf) |

## Illesztők, tápellátás és kábelezés

| Db | Tétel | Kivitel és szerep |
| ---: | --- | --- |
| 18 | Rev A.1 söntellenállások | 180 Ω, 0,1%, ≥1 W, 2512. Tengelyenként kilenc tag (3 soros × 3 párhuzamos), eredő 180 Ω, az IS40 kimenete és az analóg 0 V között. |
| 2 + 2 | ADC-szűrő | 1 kΩ soros ellenállás és 100 nF kondenzátor csatornánként. A kondenzátor az ADC-láb és a 0 V közé kerül. |
| 1 IC + 3 R + 2 C + 1 TP | U4 ADG7421FBCPZ-RL7 | Két védett feszültségbemenet, 2 × 1 MΩ ADC-lehúzó, 1 kΩ hibajel-felhúzó, 100 nF + 10 µF hidegítés, TP1. [Mé­retezés és próbapadi ellenőrzés](hordozopanel/README.md) |
| 1 + 1 | UART-osztó | 1 kΩ felül, 2 kΩ alul, célszerűen 1%. A BLE RX vonalhoz. |
| 2 + 1 | Helyi hidegítés és puffer | 100 nF a HCT125 és a BLE tápján, a rádióhoz további puffer a választott modul előírása szerint. A Sanguino és a MAX3232 saját panelalkatrészei a modulokkal együtt értendők. |
| 3 csatorna | Q1–Q3 meghajtóillesztő · méretezendő | Egy-egy nyitott kollektoros/drain kimenet a PUL−, DIR−, ENA− kapocshoz, egyenként alapállapoti lehúzással és a választott eszköz szerinti vezérlőellenállással. Az optobemeneti előtétek a tényleges meghajtótól függenek. |
| 1 + 1 + 1 | 24 V forrás, 24→5 V DC/DC, 5→3,3 V stabilizátor · méretezendő | 24 V a hajtásnak és a szenzoroknak, +5L a logikának, +3V3 a rádiónak. A konverterek bemeneti és kimeneti kondenzátorai a végleges típusok adatlapja szerint választandók. |
| 1 + 3 + 1 | Főbiztosító, F1–F3 ágankénti biztosítók, főkapcsoló | DC-kivitel. F1 motorág, F2 szenzorág, F3 logikai ág. Áramérték a vezetékezés, a mért csúcsterhelés és a bekapcsolási áram szerint. |
| 2 + 2 + 1 | HOME/END, két túlfutásérzékelő, helyi STOP | HOME/END üzemi bemenetek. A két túlfutás és a STOP külön, szakadásra letiltó hardveres kört alkot. |
| 1 + 1 | Letiltó egység és K1 · méretezendő | Kézi nyugtázás, DC motorágra alkalmas bontófunkció, állapot-visszajelzés segédérintkezővel. K1 meghúzva zárja a tápkört. A bontáskori energia, a fékút és a tekercs túlfeszültség-védelme ellenőrzendő. |
| 3 | 10 kΩ felhúzó | HOME, END, LIMIT_OK vonalanként egy a +5L-re, száraz érintkező esetén. Aktív ipari kimenethez annak típusa szerinti bemeneti fokozat kell. |
| 1–1 készlet | Kábelek és csatlakozók | Leuze M12/8 pár, IS40 M12/5 anya, J1 és logikai tüskesor, négyeres motorcsatlakozás, biztosított tápelosztás és hajlékony kocsikábel. Az érintkezőszámok és eredeti érszínek a [rajz 07-es részén](bekotes.svg) láthatók. |

## Jelszintek a csatlakozó két oldalán

| Jelút | Forrás → illesztő → fogadó | Ellenőrzési érték vagy feltétel |
| --- | --- | --- |
| Lézer → UART1 | M12/6 TxD, sárga → J1/3 RS-232 → U1 vevőkimenet → PD2/RXD1, DIP 16 | Az RS-232 bipoláris és invertált. A MAX3232 után 5 V-os logika, nyugalomban magas, 9600 baud, 8N1. M12/3 fekete → J1/2 jelföld. |
| UART1 → lézer, opcionális | PD3/TXD1, DIP 17 → U1 RS-232 adókimenet → J1/4 → fehér → M12/2 RxD | 5 V logika → RS-232. Távolságadat fogadásához a vételi ág elegendő. |
| IS40 X/Y → ADC | M12/4 és M12/2 → saját 180 Ω sönt → 1 kΩ → PA0/ADC0 (40), PA1/ADC1 (39) | 4 / 12 / 20 mA → 0,72 / 2,16 / 3,60 V; 5,00 V referencia mellett kb. 147 / 442 / 737 ADC-kód. 20 mA-nél 72 mW/sönt. A sönt és a kábel teljes hurokterhelése ≤200 Ω. |
| UART0 → BLE | PD1/TXD0 (15) → 1 kΩ → HM-10 RX; a csomópontból 2 kΩ → 0 V | 5,00 V magas szintből névleg 3,33 V lesz. Ellenőrizd a tápok tűrését, a tényleges modul bemeneti maximumát és a kikapcsolt rádióba visszatáplálást. |
| BLE → UART0 / státusz | HM-10 TX és PIO1 → külön HCT125 bemenet → PD0/RXD0 (14), illetve PB3 (4) | 0/3,3 V → 0/5 V. Használt /OE alacsony; a szabad csatornák /OE magas, bemeneteik rögzített szinten. A V303 szerinti AT+PIO11 módban bontva alacsony, kapcsolódva magas. A kész modulon próbáld ki mindkét állapotot. |
| STEP, DIR, ENA | PD5/OC1A (19), PD6 (20), PD7 (21) → Q1–Q3 → PUL−, DIR−, ENA− | Az 5 V-os közös anód feltételes. A jeláram, belső előtét, ENA-polaritás, megengedett impulzusszélesség és DIR beállási idő a meghajtó dokumentációjából vagy próbából véglegesíthető. |
| Meghajtó → motor | A+/A− és B+/B− → két áramvezérelt fázis | Párhuzamos kötéshez az adatlap 2,5 A/fázis, soroshoz 1,25 A/fázis maximumot ad. A meghajtó DIP-táblázatának csúcs/RMS megadását egyeztetni kell. [Tekercsszínek](README.md#motor-és-meghajtó-bekötése) |
| Üzemi és védelmi jelek | HOME → PB4 (5), END → PB1 (2), K1 segédérintkező → PB2 (3) | Száraz érintkezővel 10 kΩ felhúzás +5L-re, záráskor kb. 0 V és 0,5 mA. A 24 V-os szenzorkimenethez szintillesztő szükséges. |

## Méretezés a végleges rendelés előtt

- **Szenzortáp.** A lézer címkéje 30 mA-t, az IS40 adatlapja terheletlenül legfeljebb 20 mA-t ad meg. Két aktív, 20 mA-es kimenettel a számítási alap összesen 90 mA. Ehhez külön tartalék és a bekapcsolási áram ellenőrzése szükséges. A forrás minimuma és maximuma a teljes üzemi tartományban illeszkedjen a hajtás és mindkét szenzor megengedett tartományához.
- **Logikai táp.** Az 5 V-os ág terhelésébe számítsd bele a Sanguinót, a MAX3232-t, a FRAM-ot és felhúzóit, a HCT125-öt, a BLE szabályozójának bemeneti áramát és a meghajtó egyidejűleg aktív jelbemeneteit. A 3,3 V-os ág méretezését rádiós adás közben ellenőrizd.
- **Nyitott alkatrészválasztások.** Rögzítendő a BLE hordozópanel és firmware, a motorvezérlő azonosítója, az érzékelők kimenettípusa és a mért tápterhelés. Ezek alapján rendelhetők véglegesen Q1–Q3, a védelmek, K1, a konverterek és a biztosítók. A motor tápáramát a meghajtó bemenetén mérd; a fázisáram külön mennyiség.

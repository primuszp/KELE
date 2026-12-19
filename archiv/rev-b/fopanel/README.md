# KELE C.1 · A mérőkocsi főpanelje

**Archív terv, korai fázis, gyártásra nem való.** Az aktuális változat a [rev C](../../../elektronika/rev-c/README.md).

[Rev B alkatrész-adatlapok pozíció és cikkszám szerint](../adatlapok/c1.md)

A 155 × 84 mm-es, kétoldalas panelen a foglalatos ATmega1284P-PU végzi a Sanguino feladatát. A C.1-re közvetlenül beültetett processzorhoz az érzékelők és a hajtás illesztői tartoznak. A fölé szerelt P1 adja a tápsíneket és a rádió csatlakozását. Az érzékelők és a külső motorhajtás csatlakozóazonosítói megmaradnak. [KiCad-projekt](kele-c1.kicad_pro) · [Kapcsolás PDF-ben](kele-c1.pdf) · [Felülnézeti beültetési rajz](beultetes.svg)

## Vezérlő és jelutak

| Egység | Közvetlen kapcsolat az U5 foglalatával |
| --- | --- |
| J1 Leuze, U1 MAX3232 | Lézer Tx → U1 → PD2/RXD1 (16). A parancsirány PD3/TXD1 (17) → U1 → J1. |
| J2 Kübler, U4 ADG7421F | X és Y külön 180 Ω-os söntön és védett bemeneten át PA0 (40) és PA1 (39). Az ADC referenciája rev B-től az U6 LM4040 4,096 V-os sönt-referenciája az AREF (32) lábon, ezért a firmware csak külső referenciát (REFS = 00) választhat. Az U4 hibajele (TILT_FAULT_N) a PC2 (24) bemenetre fut. Az AVCC (30) FB1 ferriten át kap tápot. |
| J5 BLE | PD1 (15) osztón át ad, PD0 (14) a VHCT125A-ról vesz. PB3 (4) a kapcsolatjel. Kihúzott W05 mellett R41 (100 kΩ, +3V3) tartja magas nyugalmi szinten a rádió TX-et, R42 (100 kΩ, GND) alacsonyan a PIO1-et. |
| J7 hajtás | PD5/OC1A (19), PD6 (20), PD7 (21) vezérli a STEP, DIR és ENA kimeneti fokozatokat. A páratlan kapcsok +5D sínje az RT1 PTC-n (100 mA tartóáram) át kapcsolódik a +5L-re. |
| J8 érintkezők | S5 HOME → PB4 (5), K1 → PB2 (3). A csatlakozó felőli oldalon R15/R17 2,2 kΩ felhúzó és D1/D2 BAV99 kettős dióda, a láb felé R39/R40 4,7 kΩ soros ellenállás és C17/C18 10 nF szűrő (τ ≈ 47 µs). A W08 dugóban a 3–4. hely üres, PB1 (2) tartalék. |
| U2 FRAM | PC0/SCL (22), PC1/SDA (23). |
| J9 AVR ISP | 1 MISO (PB6/7), 2 +5L célfeszültség, 3 SCK (PB7/8), 4 MOSI (PB5/6), 5 RESET (9), 6 GND. A zárójelben a port és a DIP lábszáma szerepel. |

## Az újonnan beültetendő alkatrészek

| Pozíció | Alkatrész és beültetés |
| --- | --- |
| U5 | ATmega1284P-PU és széles DIP-40 foglalat, 2,54 mm osztás, 15,24 mm sortáv. A foglalat 1-es lába a panel pontjelölésénél legyen. |
| Y1 | Murata CSTLS16M0X53-B0, 16 MHz, három kivezetés, 2,5 mm osztás. Az 1-es és 3-as láb az oszcillátorhoz, a középső GND-re csatlakozik. A terhelőkapacitások a rezonátorban vannak. |
| R37 | 10 kΩ resetfelhúzó +5L-re. |
| C14, C15, C16 | Egyenként 100 nF kerámia. C14 a digitális VCC, C15 az AVCC, C16 az AREF helyi kondenzátora. |
| U6, R38 | Rev B. LM4040AIM3-4.1 (SOT-23, 0,1%) 4,096 V-os sönt-referencia az AREF-en, 1 kΩ előtétellenállással a +5L-ről (kb. 0,9 mA). Az U6 3-as lába szabadon marad. |
| FB1 | Rev B. BLM18PG221SN1 0603 ferrit a +5L és az AVCC között; C15 az AVCC oldalán. |
| RT1 | Rev B. Littelfuse 0805L010YR, 100 mA tartóáramú PTC a J7 optobemeneteinek +5D tápjában. |
| R39–R42, C17–C18, D1–D2 | Rev B. J8-bemenetvédelem és UART0 nyugalmi szintek, lásd a fenti táblázatot. R15 és R17 értéke 2,2 kΩ. |
| J9 | Egyenes, kulcsolatlan 2 × 3 tüskesor, 2,54 mm osztással. Az 1-es jelölést a programozókábelen is azonosítani kell. A P1 szélén kialakított 18 × 15 mm-es nyílás a fedél levétele után hozzáférést ad a J9-hez. [A dugó beillesztési próbája](../mechanika/j9-illesztes.png) |

A panel szabályozott 5 V-ot és 3,3 V-ot, valamint külön 24 V-os szenzorágat fogad J3-on. Az ISP-programozó a bekapcsolt célpanel feszültségét érzékelje. Egyszerre egy forrás táplálja az 5 V-os sínt. Első programozáskor lassú ISP órajellel olvasd ki az eszközazonosítót és mentsd el a biztosítékbitek értékeit. A kiválasztott 16 MHz-es rezonátorhoz állítsd be az órajelforrást, az indulási késleltetést és az osztást, majd ellenőrizd a tényleges frekvenciát és az UART-időzítést. A panel használható ISP-ről betöltött firmware-rel.

## Építés a Sanguino próbapaneljétől a C.1-ig

Az eredeti NYC Resistor Sanguino v1.0 közepén DIP-40 foglalat van, a hosszú széleken kivezetett portokkal, a programozóhoz külön ICSP csatlakozóval. A Breakout v1.0 kapcsolásán az egyes portok két párhuzamos csatlakozósorra jutnak. A készletpanel a dugaszolós próbapanelen alkalmas az egyes KELE-jelutak kipróbálására. A C.1-en a szenzorok és a hajtás saját, feliratozott csatlakozót kapnak. [Készletpanel szerelési rajza](../../sanguino/adatlapok/sanguino-v10-szereles.pdf) · [A meglévő Sanguino és MAX3232 próbapadi bekötése](../../sanguino/lezer-rs232/README.md)

| Próba | Bekötés az ATmega1284P-PU foglalatán |
| --- | --- |
| Táp és reset | J3/3-ról szabályozott +5 V a VCC (10), FB1-en át az AVCC (30) lábra. J3/2 a két GND (11, 31). Üres foglalattal itt mérhető a táp. A RESET (9) lábat R37, 10 kΩ húzza fel. |
| Órajel és referencia | A készlet próbapanelrajza 16 MHz-es kvarcot és 2 × 22 pF-ot mutat. A C.1 Y1 háromlábú, beépített kapacitású rezonátor. Két széle a 12/13-as lábra, közepe GND-re megy. A próbapanelrajzon AREF és AVCC össze van kötve. A C.1 rev B-n a 32-es AREF lábon U6 4,096 V-os referencia és C16 (100 nF) van, ezért a firmware csak külső referenciát választhat; a próbapanel AREF–AVCC kötését nem szabad átvenni. |
| Programozás és első jelpróba | A processzor behelyezése után J9-en olvasható az ISP-eszközazonosító. A lézer UART1-en (D10/RX1, D11/TX1), a dőlésmérő a két sönt és a védelem után A0/A1-en próbálható. |
| Hajtás | Sanguino D13/D14/D15 = PD5/PD6/PD7 = DIP 19/20/21. A próbapadon ezek a STEP/DIR/ENA logikai jelek. A C.1-en Q1–Q3 illeszti őket a J7 páros sorszámú kapcsaira. A dugóba a szalag hat azonosított ere kerül. A párok sorrendje az 1-es jelöléstől PUL+/−, DIR+/−, ENA+/−. |

## Beépítés és ellenőrzés

A fényképen látható négy anya az ezüst felfogatólemezt rögzíti a gördülő alvázhoz. A lemez 200 × 100 × 4 mm. A Leuze az alváz alatt mér, a Kübler az alváz tetején, a lemez alatt helyezkedik el. A lézer kábele a meglévő nyíláson jut fel J1-hez. A dőlésmérő kábele külön, új felsőlemez-furaton át érkezik J2-höz. A hajtás szalagkábelét szintén alulról kell felvezetni. A NYÁK a doboz saját négy M3-as bakjára kerül. [Eredeti méretrajz](../../../mechanika/felfogato.pdf) · [1:1 beépítési sablon](../mechanika/kocsi-c1-illesztes-1-1.pdf) · [Kábelutak felülnézetben](../mechanika/kocsi-c1-kabelutak-felulnezet.png) · [Oldalnézet](../../../mechanika/kocsi-szenzorkabelek.svg)

Az alábbi koordináták mm-ben értendők a fotó szerinti felülnézetben, az anyák felől. Az origó a lemez bal felső sarka. Az X a sín mentén jobbra, az Y lefelé mutat.

| Elem | Hely a felfogatólemezen |
| --- | --- |
| Négy meglévő csap | X = 50 és 150, Y = 10 és 90. Az alátét Ø14, a kötés 8 mm-re nyúlik ki a lemez felső síkjából. A menet átmérőjét a rajz nem adja meg. |
| Fémlemez meglévő lézerkábel-ablaka | X = 110…135, Y = 55…75. Méret 25 × 20, saroksugár 5. |
| C.1 panel | X = 18…173, Y = 8…92. A panel beültetési rajzához képest a dobozban 180°-kal elfordítva, alkatrészoldallal felfelé áll. |
| NYÁK négy Ø3,2-es furata | X = 23 és 168, Y = 13 és 87. A dobozbakok osztása 145 × 74. |
| NYÁK lézerkábel-ablaka | X = 108,5…136,5, Y = 53,5…76,5. Méret 28 × 23, saroksugár 6,5. A koncentrikus marás oldalanként 1,5 mm névleges ráhagyást ad a fémnyíláshoz. |
| Dőlésmérő kábelének külön felvezetése | Tervezett tengely (155, 51), a NYÁK marása Ø12. A felső lemezen a szabad kábelvéghez és a 4 mm vastag lemezbe illő átvezetőhöz kell méretezni a furatot. Az M12 csatlakozó lent marad. |
| Hajtás szalagkábele és J7 | A lemez és a dobozfenék próbarésének közepe (103,7; 32), mérete 40 × 10, a saroksugár 2. A NYÁK koncentrikus marása 42 × 12, R3. A hosszú oldal a sínre merőleges. J7/1 a (91,5; 37) ponton van, J7/6 a (91,5; 56,05) ponton. A dugó a rés mellől felülről csatlakozik. A fémrés széle és az aljzat névleges háza között felülnézetben 2,95 mm van. A szalagot a dobozfenéknél kell tehermentesíteni. |
| Szenzorcsatlakozók közepe | J1 Leuze (152, 84), J2 Kübler (124, 84). A két kábel tehermentesítése a dobozhoz tartozik. |

A KiCad panelnézetben a megfelelő koordináták `X_KiCad = 185 − X_lemez` és `Y_KiCad = 105 − Y_lemez`. A lézerablak befoglaló téglalapja itt (48,5; 28,5)–(76,5; 51,5). Az `Edge.Cuts` réteg a panel külső kontúrját és a három kábel belső marását tartalmazza. A `User.Drawings` rétegen a fémlemez, a csapok, az alátétek, a meglévő lézerablak és a szalagkábel javasolt lemezrésének vetülete látható. Két külön tengelykereszt jelzi a dőlésmérő és a szalagkábel új, próbaillesztésre javasolt átvezetési helyét. A lemez fúrása előtt a tényleges kocsin ellenőrizendő az alsó lemez, a görgők, a szíj és a rugó szabad tere, a lánc kilépési iránya, valamint az élvédő és a tehermentesítő mérete.

A tervezett, középre helyezett 196 × 96 mm-es, 3 mm falú doboz belmérete 190 × 90 mm. A panel és a belső fal közötti névleges hézag a fotó bal oldalán 13 mm, jobb oldalán 22 mm, a két hosszú oldalon 3–3 mm. A dobozfenéken mindhárom felvezetésnek és az élvédelemnek szabad helyet kell hagyni. A fenék és az oldalfalak az alátétek vetületében csak a kiálló kötések fölött vagy helyi kimunkálással férnek el.

A lemez felső síkjától számítva **15 mm-es NYÁK-alsósíkot** vettem fel szerelési célméretként. A 8 mm-re kiálló kötések és a dobozfenék alsó síkja között névleg 1 mm marad. A dobozfenék felső síkja és a C.1 között mindössze 3 mm van, így 3 mm-es lábkinyúlásnál már elfogy a hézag. [Méretellenőrzés](../meretellenorzes.md) Ez különösen J1 és J9 alatt fontos. A szerelt állapoton ellenőrizni kell a tényleges lábhosszt és az anya helyét. A fedélmagasságot a bedugott csatlakozók, az ISP-kábel, a BLE-adapter és a két kábel hajlítási sugara alapján kell véglegesíteni. A teljes kocsiúton ellenőrizendő a kábel húzása és a doboz szabad mozgása.

A rev B módosítás után (2026. november) KiCad 10.0.8 alatt az ERC, a DRC és a kapcsolási rajz–NYÁK összevetés egyaránt nulla hibát jelzett, bekötetlen pad nélkül. A kicad-happy ellenőrzés nyomán a nyitott maszkú padokba eső nyolc via (Q2, Q3, R9, R34, R35, R40, U2, U3) a padok mellé került, a `+5D` sín PWR_FLAG-et kapott. Minden BOM-pozíció rejtett `MPN` és `Manufacturer` mezőt kapott a kapcsolási rajzon és a lábnyomon is (lásd [alkatrészjegyzék](../alkatreszjegyzek.md)); a TP1 nincs a BOM-ban. [kicad-happy ellenőrzés](../kicad-happy-felulvizsgalat.md) Az új alkatrészek a meglévő huzalozás megtartásával kerültek be; a TILT_FAULT_N a lézerablak és a szalagrés közötti átjárón, részben az alsó rétegen fut. A decemberi méretkorrekció során az U1 és U3 forrasztási felülete a gyártói rajzhoz igazodott. Az U4 új CP-10-16 modellt kapott. Az Y1 a C14-től távolabb, (51,94 · 85,40) mm-re került. Az XTAL1 és XTAL2 vezetősáv az alsó rétegen kb. 6,42 és 7,44 mm hosszú. A működési átvételhez a tápfeszültségek, az ISP és az órajel után a két szenzort hajtás nélkül kell ellenőrizni. Ezt követi a félrekötés hőpróbája áramkorlátozott táppal, a mérési zaj vizsgálata mozgó motor mellett és a teljes úton végzett kábelpróba. [ERC](kele-c1-erc.rpt) · [DRC](kele-c1-drc.rpt) · [Mérési és átvételi folyamat](../../../docs/rendszerterv.md)

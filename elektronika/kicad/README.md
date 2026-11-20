# KELE C.1 · Egypaneles kocsivezérlő

A 155 × 84 mm-es, kétoldalas panelen a foglalatos ATmega1284P-PU végzi a Sanguino feladatát. A B.1 készletpanelje, J4/J6 kábelkötege és külön felső tartója elhagyható. Az érzékelők és a külső motorhajtás csatlakozóazonosítói megmaradnak. [KiCad-projekt](kele-c1.kicad_pro) · [Kapcsolás PDF-ben](kele-c1.pdf) · [Felülnézeti beültetési rajz](beultetes.svg)

## Vezérlő és jelutak

| Egység | Közvetlen kapcsolat az U5 foglalatával |
| --- | --- |
| J1 Leuze, U1 MAX3232 | Lézer Tx → U1 → PD2/RXD1 (16). A parancsirány PD3/TXD1 (17) → U1 → J1. |
| J2 Kübler, U4 ADG7421F | X és Y külön 180 Ω-os söntön és védett bemeneten át PA0 (40) és PA1 (39). Az ADC referenciáját AVCC-re kell választani. |
| J5 BLE | PD1 (15) osztón át ad, PD0 (14) a HCT125-ről vesz. PB3 (4) a kapcsolatjel. |
| J7 hajtás | PD5/OC1A (19), PD6 (20), PD7 (21) vezérli a STEP, DIR és ENA kimeneti fokozatokat. |
| J8 érintkezők | HOME → PB4 (5), END → PB1 (2), K1 → PB2 (3). |
| U2 FRAM | PC0/SCL (22), PC1/SDA (23). |
| J9 AVR ISP | 1 MISO (PB6/7), 2 +5L célfeszültség, 3 SCK (PB7/8), 4 MOSI (PB5/6), 5 RESET (9), 6 GND. A zárójelben a port és a DIP lábszáma szerepel. |

## Az újonnan beültetendő alkatrészek

| Pozíció | Alkatrész és beültetés |
| --- | --- |
| U5 | ATmega1284P-PU és széles DIP-40 foglalat, 2,54 mm osztás, 15,24 mm sortáv. A foglalat 1-es lába a panel pontjelölésénél legyen. |
| Y1 | Murata CSTLS16M0X53-B0, 16 MHz, három kivezetés, 2,5 mm osztás. Az 1-es és 3-as láb az oszcillátorhoz, a középső GND-re csatlakozik. A terhelőkapacitások a rezonátorban vannak. |
| R37 | 10 kΩ resetfelhúzó +5L-re. |
| C14, C15, C16 | Egyenként 100 nF kerámia. C14 a digitális VCC, C15 az AVCC, C16 az AREF helyi kondenzátora. |
| J9 | Egyenes, kulcsolatlan 2 × 3 tüskesor, 2,54 mm osztással. Az 1-es jelölést a programozókábelen is azonosítani kell. |

A panel szabályozott 5 V-ot és 3,3 V-ot, valamint külön 24 V-os szenzorágat fogad J3-on. Az ISP-programozó a bekapcsolt célpanel feszültségét érzékelje. Egyszerre egy forrás táplálja az 5 V-os sínt. Első programozáskor lassú ISP órajellel olvasd ki az eszközazonosítót és mentsd el a biztosítékbitek értékeit. A kiválasztott 16 MHz-es rezonátorhoz állítsd be az órajelforrást, az indulási késleltetést és az osztást, majd ellenőrizd a tényleges frekvenciát és az UART-időzítést. A panel használható ISP-ről betöltött firmware-rel.

## Beépítés és ellenőrzés

A négy Ø3,2 mm-es furat osztása 145 × 74 mm. A feltételezett 200 × 100 mm-es ezüst platformon a 196 × 96 mm külső alapterületű, 3 mm falú doboz belseje 190 × 90 mm. A középre szerelt panelnél a végeken 17,5 mm, a hosszú oldalakon 3 mm a névleges hézag. A tényleges dobozmagasságot a foglalatba helyezett MCU, a bedugott Phoenix-csatlakozók, az ISP és a kábelívek közül a legnagyobb helyigény adja, a fenék, a távtartók, a fedél és a szerelési ráhagyás hozzáadásával. Az alsó kábelnyílás, a BLE adapter és a kész doboz mechanikai próbája még hátravan. [Kábelút](../../mechanika/kocsi-szenzorkabelek.svg)

A KiCad 7.0.11 ERC és DRC ellenőrzése egyaránt tiszta. A kapcsolási rajzból külön exportált hálózatlista és a végső panel 246 számozott padjának összevetése nulla eltérést adott. A rezonátor két aktív vezetéke az alsó rétegen körülbelül 5 és 6 mm hosszú. A működési átvételhez a tápfeszültségek, az ISP és az órajel után a két szenzort hajtás nélkül kell ellenőrizni. Ezt követi a félrekötés hőpróbája áramkorlátozott táppal, a mérési zaj vizsgálata mozgó motor mellett és a teljes úton végzett kábelpróba. [ERC](C1-ERC.rpt) · [DRC](C1-DRC.rpt) · [Mérési és átvételi folyamat](../../docs/rendszerterv.md)

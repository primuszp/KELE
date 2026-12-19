# C.1 · Beültetési alkatrészjegyzék

A rev B KiCad-kapcsolásból kiolvasott 84 villamos pozíció azonos érték szerint csoportosítva. Az összeállítás a csatlakozókat, jumpereket és a mérőpontot is tartalmazza. [Kapcsolási rajz](fopanel/kele-c1.pdf) · [Beültetési rajz](fopanel/beultetes.svg) · [Adatlapjegyzék](../../elektronika/adatlapok/README.md)

| Pozíció | Db | KiCad-érték vagy funkció | Gyártó · MPN |
| --- | ---: | --- | --- |
| C1, C5–C10, C12, C14–C16 | 11 | 100n | 0805 (C1, C5–C8, C12): Murata GRM21BR71H104KA01L; 0603 (C9, C10, C14–C16): Murata GRM188R71H104KA93D |
| C17–C18 | 2 | 10n, 0603 | Murata GRM188R71H103KA01D |
| C2–C4 | 3 | 1u | Murata GRM21BR71H105KA12L |
| C11 | 1 | 4u7 | Murata GRM188R61E475KE11D |
| C13 | 1 | 10u | Murata GRM21BR61E106KA73L |
| D1–D2 | 2 | BAV99, SOT-23 | Nexperia BAV99,215 |
| FB1 | 1 | BLM18PG221SN1, 0603 ferrit | Murata BLM18PG221SN1D |
| J1 | 1 | LEUZE | Phoenix Contact 1803442 |
| J2 | 1 | IS40 | Phoenix Contact 1803442 |
| J3 | 1 | SENSOR / LOGIC SUPPLY | Phoenix Contact 1803442 |
| J5 | 1 | HM10 adapter | Samtec TSW-105-07-G-S |
| J7 | 1 | Drive | Phoenix Contact 1803468 |
| J8 | 1 | Dry contacts | Samtec TSW-106-07-G-S |
| J9 | 1 | AVR ISP | Samtec TSW-103-07-G-D |
| JP1 | 1 | COMMAND | Samtec TSW-102-07-G-S |
| JP2 | 1 | BLE UART link | Samtec TSW-102-07-G-S |
| Q1–Q3 | 3 | 2N7002 | Nexperia 2N7002,215 |
| R1, R3, R18–R33 | 18 | 180R 1% 1W, 2512 | Vishay Dale CRCW2512180RFKEG |
| R2, R4, R7, R36 | 4 | 1k | 0805 (R2, R4, R36): Yageo RC0805FR-071KL; 0603 (R7): Yageo RC0603FR-071KL |
| R5–R6 | 2 | 4k7 | Yageo RC0805FR-074K7L |
| R8 | 1 | 2k | Yageo RC0603FR-072KL |
| R9, R11, R13 | 3 | 100R | Yageo RC0603FR-07100RL |
| R10, R12, R14 | 3 | 47k | Yageo RC0603FR-0747KL |
| R15, R17 | 2 | 2k2 | Yageo RC0603FR-072K2L |
| R16, R37 | 2 | 10k | 0603 (R16): Yageo RC0603FR-0710KL; 0805 (R37): Yageo RC0805FR-0710KL |
| R38 | 1 | 1k, 0603 | Yageo RC0603FR-071KL |
| R39–R40 | 2 | 4k7, 0603 | Yageo RC0603FR-074K7L |
| R41–R42 | 2 | 100k, 0603 | Yageo RC0603FR-07100KL |
| RT1 | 1 | 0805L010YR, PTC 100 mA | Littelfuse 0805L010YR |
| R34–R35 | 2 | 1M | Yageo RC0805FR-071ML |
| TP1 | 1 | TILT FAULT | – (csupasz pad, nincs a BOM-ban) |
| U1 | 1 | MAX3232ESE+ | Analog Devices (Maxim) MAX3232ESE+ |
| U2 | 1 | MB85RC256V | Fujitsu (RAMXEED) MB85RC256VPNF-G-JNERE1 |
| U3 | 1 | MC74VHCT125ADR2G | onsemi MC74VHCT125ADR2G |
| U4 | 1 | ADG7421FBCPZ-RL7 | Analog Devices ADG7421FBCPZ-RL7 |
| U5 | 1 | ATmega1284P-PU | Microchip ATMEGA1284P-PU |
| U6 | 1 | LM4040AIM3-4.1, 4,096 V 0,1% | Texas Instruments LM4040AIM3-4.1/NOPB |
| Y1 | 1 | 16 MHz CSTLS16M0X53-B0 | Murata CSTLS16M0X53-B0 |

**Beszerzési részletek.** Az MPN és a gyártó mindkét kapcsolási rajzon és NYÁK-on rejtett `MPN` és `Manufacturer` mezőként szerepel, így a KiCad BOM-exportja közvetlenül rendelhető listát ad. A TP1 csupasz mérőpad, ki van zárva a BOM-ból. J1–J3 Phoenix Contact 1803442, J7 1803468. U2 kivitele MB85RC256VPNF-G-JNERE1. U5-höz a 15,24 mm sortávú DIP-40 foglalat külön szerelési tétel. A két 180 Ω-os sönt egyenként kilenc 180 Ω-os, 1 W-os, 2512 méretű ellenállásból áll (3 × 3 soros-párhuzamos lánc). 0,1%-os 2512-es vékonyréteg ellenállás a szokásos gyártóknál nem kapható, ezért a rev B 1%-os, ±100 ppm/K-es Vishay CRCW2512180RFKEG-t ír elő. A lánc garantált kezdeti tűrése ±1% (178,2–181,8 Ω). A két tengely erősítését külön kalibráljuk 4 és 20 mA-en, majd 12 mA-en ellenőrizzük a középpontot. A hőfoktényező 40 K-en legfeljebb 0,4% meredekségváltozást okoz, ez a skála végén kb. 0,3°; a Kübler saját hődriftje (0,03°/K, 40 K-en 1,2°) ennél nagyobb. Rev C-ben 0,1%-os, ±25 ppm/K-es 1206-os Vishay TNPW1206180RBEEA (0,52 W) is szóba jöhet: 24 V-os hibánál a lánc 3,2 W-ot vesz fel, tagonként kb. 0,36 W-ot, ezt a 0,52 W-os tok is bírja. Ehhez új lábnyom kell. A lézer és a dőlésmérő, a HM-10 modul és adaptere, a motor és meghajtó, a tápegységek, a védőkör, a dugók, a kábelkötegek és a doboz külön rendszeralkatrészek.

A külön építendő [P1 panel alkatrészjegyzéke](tap-radio/README.md) és a [rendszer táp- és kábeljegyzéke](../../docs/akkumulator-es-kabelkoteg.md) tartalmazza a helyi 5 V-os és 3,3 V-os fokozatot, a 24 V-os telepet és a gerendavégi ágvédelmeket.

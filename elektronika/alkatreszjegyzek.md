# C.1 · Beültetési alkatrészjegyzék

A KiCad-kapcsolásból kiolvasott 72 villamos pozíció azonos érték szerint csoportosítva. Az összeállítás a csatlakozókat, jumpereket és a mérőpontot is tartalmazza. [Kapcsolási rajz](kicad/kele-c1.pdf) · [Beültetési rajz](kicad/beultetes.svg) · [Adatlapjegyzék](adatlapok/README.md)

| Pozíció | Db | KiCad-érték vagy funkció |
| --- | ---: | --- |
| C1, C5–C10, C12, C14–C16 | 11 | 100n |
| C2–C4 | 3 | 1u |
| C11 | 1 | 4u7 |
| C13 | 1 | 10u |
| J1 | 1 | LEUZE |
| J2 | 1 | IS40 |
| J3 | 1 | SENSOR / LOGIC SUPPLY |
| J5 | 1 | HM10 adapter |
| J7 | 1 | Drive |
| J8 | 1 | Dry contacts |
| J9 | 1 | AVR ISP |
| JP1 | 1 | COMMAND |
| JP2 | 1 | BLE UART link |
| Q1–Q3 | 3 | 2N7002 candidate |
| R1, R3, R18–R33 | 18 | 180R 0.1% 1W |
| R2, R4, R7, R36 | 4 | 1k |
| R5–R6 | 2 | 4k7 |
| R8 | 1 | 2k |
| R9, R11, R13 | 3 | 100R |
| R10, R12, R14 | 3 | 47k |
| R15–R17, R37 | 4 | 10k |
| R34–R35 | 2 | 1M |
| TP1 | 1 | TILT FAULT |
| U1 | 1 | MAX3232ESE+ |
| U2 | 1 | MB85RC256V |
| U3 | 1 | MC74VHCT125ADR2G |
| U4 | 1 | ADG7421FBCPZ-RL7 |
| U5 | 1 | ATmega1284P-PU |
| Y1 | 1 | 16 MHz CSTLS16M0X53-B0 |

**Beszerzési részletek.** J1–J3 Phoenix Contact 1803442, J7 1803468. U2 kivitele MB85RC256VPNF-G-JNERE1. U5-höz a 15,24 mm sortávú DIP-40 foglalat külön szerelési tétel. A két 180 Ω-os sönt egyenként kilenc 180 Ω, 0,1%, legalább 1 W-os, 2512 méretű ellenállásból áll. A lézer és a dőlésmérő, a HM-10 modul és adaptere, a motor és meghajtó, a tápegységek, a védőkör, a dugók, a kábelkötegek és a doboz külön rendszeralkatrészek.

A külön építendő [P1 panel alkatrészjegyzéke](tap-radio/README.md) és a [rendszer táp- és kábeljegyzéke](../docs/akkumulator-es-kabelkoteg.md) tartalmazza a helyi 5 V-os és 3,3 V-os fokozatot, a 24 V-os telepet és a gerendavégi ágvédelmeket.

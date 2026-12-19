# Rev C · Alkatrészválasztás

[Alkatrészlista](../rev-c/alkatreszlista.md) · [Tervezési döntések](../rev-c/README.md) · [A 83 hely befoglalója](../rev-c/helyigeny.csv) · [Adatlapjegyzék](README.md)

A jegyzék a [C.0 kapcsolási rajzhoz](../rev-c/kele-c.kicad_sch) tartozik. [Alkatrészek gyártói cikkszámmal](../rev-c/alkatreszek.csv). A kiválasztott méretek az adott gyártmányra vonatkoznak. A modulok SMD alkatrészeit a modul gyártója ülteti be. A foglalat, jumper, tüskesor, kábeloldali dugó és rögzítő külön beszerzendő tétel lehet. Az értékek és a darabszámok a próbapadi ellenőrzés után változhatnak.

## Modulok

| Hely | Helyi dokumentum és kiadó | Ellenőrzött csatlakozás |
|---|---|---|
| MOD1 | [SparkFun BOB-11189](sparkfun-bob-11189.pdf) · [forrás](https://media.digikey.com/pdf/Data%20Sheets/Sparkfun%20PDFs/BOB-11189_Web.pdf) | A [gyári Eagle fájl](https://github.com/sparkfun/MAX3232_Breakout/blob/master/Hardware/SparkFun_MAX3232_Breakout.brd) JP2 sora 1 × 10, 2,54 mm. 1–10 sorrendben T1OUT, T2OUT, R1IN, R2IN, VCC, GND, T1IN, T2IN, R1OUT, R2OUT. A lézer jele R1IN → R1OUT → PD2. JP1 a KELE-n alapból nyitott. |
| MOD2 | [Adafruit 1895, 5. és 16. oldal](adafruit-1895-fram.pdf) · [forrás](https://cdn-learn.adafruit.com/downloads/pdf/adafruit-i2c-fram-breakout.pdf) | A feliratos oldalról, alul a tüskesorral VCC, GND, WP, SCL, SDA, A2, A1, A0. 1 × 8, 2,54 mm. 5 V, PC0/PC1. WP és A2…A0 alacsony. Az I²C felhúzásokat a modul rajzával együtt kell méretezni. |
| MOD3 | ZS-040 kék hordozó (HM-10 / BT05) · [HM-10 V303 kézikönyv](jnhuamao-hm-10.pdf) | STATE, RXD, TXD, GND, VCC, EN. EN szabadon marad. STATE → PB3, TXD → PD0, PD1 → RXD az illesztőkön keresztül. 5 V-os VCC, FFE0/FFE1. A BLE-voltot és a lábsorrendet a konkrét példányon kell igazolni; a klónok hőmérséklet-tartománya nem dokumentált. |
| U8 | [TRACO TSR 1-2450](traco-tsr1.pdf) | SIP-3, 2,54 mm. 1 bemenet, 2 GND, 3 kimenet. A rajzon az alaprajz alulnézet. A bemeneti tartomány 6,5–36 V. |

A [Soldered 101685](https://eu.mouser.com/en/ProductDetail/Soldered/101685?qs=sGAEpiMZZMu3sxpa5v1qrjuDctyeGdYBLzappaq4mg8%3D) kifutott. A névtelen HM-10, AT-09 és más hordozók lábkiosztása, AT-parancsai és tápfeszültsége változhatnak.

## Vezérlő és jelutak

| Hely | Alkatrész és dokumentum | Ellenőrzési pont |
|---|---|---|
| U5 | [ATmega1284P-PU](microchip-atmega1284p.pdf) és [ASSMANN A 40-LC-TT](https://www.digikey.jp/en/products/detail/assmann-wsw-components/A-40-LC-TT/821762) | [Lábkiosztás](microchip-atmega1284p-labkiosztas.pdf) és [rev B porttérkép](../../archiv/rev-b/fopanel/README.md). A foglalat sorai 15,24 mm-re vannak, a forrasztóláb 3,15 mm hosszú. A gyári foglalatrajz és a minta még kell. |
| Y1 | [Murata CSTLS16M0X53-B0](murata-cstls16m0x53.pdf) | 16 MHz, két széle XTAL1 és XTAL2, közepe GND. |
| U3 | [TI SN74AHCT125N](ti-sn74ahct125.pdf) · [forrás](https://www.ti.com/lit/ds/symlink/sn74ahct125.pdf) | DIP-14. 1/2/3 és 4/5/6 engedélyezés, bemenet, kimenet. 7 GND, 14 VCC. A másik két csatornán 10/9/8 és 13/12/11 a sorrend. Minden bemenet kapjon definiált szintet. |
| U4 | [ADI LT1490AIN8#PBF](adi-lt1490a.pdf) · [gyártó](https://www.analog.com/media/en/technical-documentation/data-sheets/14901afd.pdf) · [PDF másolata](https://static.mercateo.com/64/6996b3ad28464d939bc17e037ed63c99/pdf/Linear_Technology_LT149xA_eng_tds.pdf?v=115) | DIP-8. 1 OUT A, 2 −A, 3 +A, 4 V−, 5 +B, 6 −B, 7 OUT B, 8 V+. A 2. és 11. oldal különösen fontos a határértékekhez. |
| U7 | [TI LM2903P, közös LM393 adatlap](ti-lm2903.pdf) · [forrás](https://www.ti.com/lit/ds/symlink/lm393.pdf) | DIP-8. 1 OUT1, 2 IN1−, 3 IN1+, 4 GND, 5 IN2+, 6 IN2−, 7 OUT2, 8 VCC. A bemeneti közös módus felső határát leosztással kell betartani. |
| U6 | [TI LM4040AIZ-4.1/NOPB](ti-lm4040-n.pdf) | TO-92, 4,096 V, 0,1%. A 4-1. táblázat szerint 1 szabadon hagyható, 2 katód, 3 anód. AREF külső referencia, REFS = 00. |
| Q1–Q3 | 3 × [Fairchild 2N7000](onsemi-2n7000.pdf) · [forrás](https://media.digikey.com/pdf/Data%20Sheets/Fairchild%20PDFs/2N7000.pdf) | TO-92, S/G/D a tokrajz nézetében. A 2N7002 SMD kiosztása nem másolható át. Az optobemenetek áramát 5 V-os kapujellel ellenőrizni kell. |
| D1–D4 | 4 × [Vishay 1N4148](vishay-1n4148.pdf) · [forrás](https://www.vishay.com/docs/81857/1n4148.pdf) | A két BAV99 helyére két-két külön kapcsolódióda. Az irányok és a tápba jutó áram ellenőrzendők. |

## Passzív elemek és védelem

| Hely | Alkatrész és dokumentum | Megjegyzés |
|---|---|---|
| R1, R3 | 2 × [Vishay ALSR05180R0FE12](vishay-alsr.pdf) · [forrás](https://www.vishay.com/docs/31800/alsralvr.pdf) | 180 Ω, 1%, 5 W, ±30 ppm/°C. Ø0,813 mm névleges kivezetés. Az induktivitás, a hő és a hibaterhelés próbát igényel. |
| R23–R28 | [Yageo MFP-25](yageo-mfr.pdf) · 5 × [10 kΩ](https://www.digikey.jp/en/products/detail/yageo/MFP-25BRD52-10K/2058797), 1 × [11 kΩ](https://www.digikey.com/en/products/detail/yageo/MFP-25BRD52-11K/9126918) | 0,1%, 0,25 W. Az R27 a 11 kΩ-os darab. |
| További R-ek | 25 × [Yageo MFR-25](yageo-mfr.pdf) · [forrás](https://media.digikey.com/pdf/Data%20Sheets/Yageo%20PDFs/Leaded%20Resistors.pdf) | 1%, 0,25 W, test 6,3 × Ø2,4 mm. Álló szerelés, 2,54 mm-es tervezett lábtáv. Az R38 értéke 680 Ω. A komparátor hat precíziós ellenállása külön sorban szerepel. |
| C5, C14–C18, CA1–CA4, C21–C22 | [Vishay K sorozat](vishay-k.pdf) · [forrás](https://mm.digikey.com/Volume0/opasdata/d220001/medias/docus/8932/Kxxx.pdf) | 10 × K104K15X7RF5TH5 és 2 × K103K15X7RF5TH5, 100 illetve 10 nF, 5 mm. A helyi tápszűrőket a tényleges táplábakhoz kell igazítani a nyomvonaltervezéskor. |
| C20, C23 | 2 × [Panasonic EEU-FC1H220](panasonic-fc.pdf) | 22 µF / 50 V, Ø5 × 11, lábtáv 2 mm. C23 tartalék a kimeneti pufferhez. |
| FB1 | [Murata BL01RN1A1D2B](murata-bl01.pdf) · [forrás](https://media.digikey.com/pdf/Data%20Sheets/Murata%20PDFs/BL01RN1A_Spec.pdf) | Axiális ferrit. Az AVCC szűrését a rev B-vel össze kell mérni. |
| RT1 | [Littelfuse 60R010XU](littelfuse-60r.pdf) · [forrás](https://media.digikey.com/pdf/Data%20Sheets/Littelfuse%20PDFs/60R%20Series.pdf) | 100 mA tartóáram, 5,08 mm lábtáv. A +5D feszültségesést és a hőmérsékletfüggést ellenőrizni kell. |
| D20, D21 | [Diodes 1N5819-T](diodes-1n5817-1n5819.pdf) és [Littelfuse P6KE33A](littelfuse-p6ke.pdf) · [TVS forrás](https://media.digikey.com/pdf/Data%20Sheets/Littelfuse%20PDFs/P6KE%20Series.pdf) | A polaritásvédelem és a tranziensvédelem helyigénye. A TVS kiválasztása még nyitott. |
| F2, F3 | 2 × [Littelfuse 56000001009](littelfuse-559-560.pdf), a [372 sorozat](littelfuse-372.pdf#page=2) 37202500411 és 37203150411 betétjeivel | 250 és 315 mA, lassú. A 2025. július 17-i lap 50 A-t ad meg 125 V DC-nél, 1 A névleges áramig. [Gyártó](https://www.littelfuse.com/assetdocs/littelfuse-fuse-372-datasheet?assetguid=1a83e408-fdbe-48de-8389-c4f8ebb8232e) · [PDF forrása](https://cdn.promelec.ru/upload/items/2025/09/04/LF/datasheets/Littelfuse-Fuse-372-Datasheet.pdf) |
| F5, F6 | 2 × [Littelfuse 0251.062MXL](littelfuse-251.pdf), forrasztott axiális | 62 mA, nagyon gyors. 7 Ω névleges hidegellenállás. A repóban a 2024. szeptemberi kiadás van, a 2026. augusztusi gyártói táblázatban az érintett adatok egyeznek. [Gyártó](https://www.littelfuse.com/assetdocs/littelfuse_fuse_251_253_datasheet.pdf?assetguid=f47a0bb7-8ede-4679-9646-7114c3787688) · [PDF forrása](https://datasheet.lcsc.com/datasheet/pdf/516a08c7c82373bdf93ba9c30029eee7.pdf?productCode=C5459497) |

## Csatlakozók

| Hely | Paneloldal | Kábeloldal vagy ellenőrzés |
|---|---|---|
| J1, J2 | 2 × [Phoenix Contact 1803442](phoenix-1803442.pdf) | 2 × [1803594](phoenix-1803594.pdf) · [forrás](https://media.digikey.com/pdf/Data%20Sheets/Phoenix%20Contact%20PDFs/1803594.pdf) |
| J7 | [Phoenix Contact 1803468](phoenix-1803468.pdf) | [1803617](phoenix-1803617.pdf) · [forrás](https://media.digikey.com/pdf/Data%20Sheets/Phoenix%20Contact%20PDFs/1803617.pdf) |
| J24 | [JST B2P-VH(LF)(SN)](jst-vh.pdf) | VHR-2N. 1 biztosított 24 V, 2 RET0. Érintkező a tényleges vezetékhez választandó. |
| J8, J9, J10, JP1, JP2 | [Samtec TSW](samtec-tsw.pdf) | 106-07-G-S, 103-07-G-D, 104-07-G-S, kétszer 102-07-G-S. A J10 a Hall-végállások csatlakozója (1 +5L, 2 HALL_L, 3 HALL_R, 4 GND). [Bekötési sorrend](../../docs/bekotes.md). A J8 ellenpárját, J9 dugóját és JP2 rövidzárát mintával kell ellenőrizni. |

## A kocsira kerülő Hall-végállások

| Tétel | Alkatrész és dokumentum | Ellenőrzési pont |
| --- | --- | --- |
| B3, B4 | 2 × [TI DRV5023AJQLPG](ti-drv5023.pdf), TO-92 · [forrás](https://www.ti.com/lit/ds/symlink/drv5023.pdf) | 1 VCC, 2 GND, 3 OUT (nyitott nyelő, ≤ 30 mA). AJ: BOP 3–12 mT, BRP 1–5 mT. A jelölt oldalra néző déli pólus húzza le a kimenetet. VCC 2,5–38 V, az 5 V megfelel. |
| — | 2 × [Vishay K](vishay-k.pdf) 100 nF, az érzékelő lábán | Az adatlap ≥ 10 nF-os hidegítést kér a VCC és GND közé. |
| — | 2 × NdFeB Ø8 × 3 mm, N35 tárcsamágnes | Déli pólussal felfelé ragasztandó az oszlopra. A 4 mm-es légrésnél a kapcsolás a helyszínen igazolandó. |

## Költségellenőrzéshez

A kis tételes nettó webes támpontok a [SparkFun modulnál kb. 2333 Ft](https://hu.mouser.com/en/ProductDetail/SparkFun/BOB-11189?qs=sGAEpiMZZMvI685ayE5SayA2ng9ZE33%252B%2FeN%2FaNUdSbrt3lZMOApm5Q%3D%3D), az [Adafruit modulnál kb. 3178 Ft](https://www.digikey.hu/en/products/detail/adafruit-industries-llc/1895/4990784). A MOD3 (ZS-040) a meglévő készletből kerül be. Ezek nem tartalmazzák a többi alkatrészt, az áfát és a szállítást. Több forrásból rendelés előtt érdemes egy kosárban is összevetni a részösszeget és a postaköltséget.

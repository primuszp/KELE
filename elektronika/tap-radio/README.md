# P1 · Kocsitáp és rádióillesztés

A P1 kétoldalas, 155 × 84 × 1,6 mm-es panel. A lánc kéteres kábelén érkező 24 V-ból állítja elő a C.1 J3 csatlakozója számára a védett szenzortápot, az 5 V-ot és a 3,3 V-ot. A P1 másik két csatlakozója a C.1 UART0 portját köti a HM-10 adapterhez. [KiCad-projekt](kele-p1.kicad_pro) · [Kapcsolási rajz](kele-p1.pdf) · [Panel](kele-p1.kicad_pcb) · [Rendszerbekötés](../../docs/akkumulator-es-kabelkoteg.md)

| Pozíció | Alkatrész és szerep |
| --- | --- |
| J1 | JST B2P-VH, 3,96 mm. 1 = névleges 24 V az F4 felől, 2 = RET0. |
| D1 | 1N5819, DO-41, soros fordítottpolaritás-védelem. A katódcsík a biztosítók felé néz. |
| F2, F3 | TR5 foglalat, Littelfuse 560. Az első próbához T250 mA a szenzoroknak és T315 mA az 5 V-os szabályozó bemenetén. DC-re minősített, legalább 32 V-os betét szükséges. Az F4 és a helyi biztosítók szelektivitását a telep várható zárlati áramával és a betétek görbéivel kell ellenőrizni. |
| U1, C1 | TRACO TSR 1-2450 kapcsolóüzemű átalakító. 1 = IN, 2 = RET0, 3 = 5 V. Bemeneti puffer 22 µF / 50 V, Ø6,3 mm, 2,5 mm lábtáv. [TRACO adatlap](https://www.tracopower.com/sites/default/files/products/datasheets/tsr1_datasheet.pdf) |
| U2, C2, C3 | MCP1700-3302E/TO, TO-92. 1 = GND, 2 = IN, 3 = OUT. Kondenzátorok 2,2 µF / 16 V X7R, 1206. Mindkettőnél legalább 1 µF üzemi kapacitást kell biztosítani. 50 mA rádióárammal a 3,3 V-os fokozat számított disszipációja 85 mW. [Microchip adatlap](https://www.microchip.com/en-us/product/mcp1700) |
| J2, J3, J4 | B4B-XH-A a C.1.J3 tápjához, B5B-XH-A a C.1.J5 jeleihez és B5B-PH-K a rádióadapterhez. A teljes érlista a rendszerbekötésben található. |
| U3, C4 | SN74LVC1G17DBVR, SOT-23-5, 100 nF kerámia tápszűréssel. A C.1 osztott TX jelét fogadja. A 3,3 V-os kimenet a modullal együtt kap tápot, az Ioff funkció kikapcsolt állapotban véd a jeloldali visszatáplálástól. [TI adatlap](https://www.ti.com/product/SN74LVC1G17) |
| R1, R2 | 47 kΩ, 0805. R1 a PIO1 bemenetet RET0-ra húzza. R2 a rádió TX vonalát a rádió tápjára húzza, így a leválasztott modul mellett az UART nyugalmi szintje magas. |

Az első terhelési keret a szenzorágon 30 mA a Leuze címkéje szerint, és legfeljebb 20 mA saját áram plusz 2 × 20 mA az IS40 számára. Az 5 V-os ág 250 mA becsült terhelésével (a rádióval együtt) és 80% feltételezett DC/DC-hatásfokkal további kb. 66 mA jut a 24 V-os bemenetre. Így a várható összesen kb. 0,16 A, az első kábelvizsgálat 0,25 A-es terhelési pontot használ. A tényleges áramot, tápzajt és a zárt doboz hőmérsékletét beültetett kártyával kell mérni.

A P1 alkatrészoldallal felfelé a C.1 fölé kerül. A négy Ø3,2 mm-es rögzítőfurat a bal felső panelsarokhoz képest X = 5 és 150 mm, Y = 5 és 79 mm. A 145 × 74 mm-es furatkiosztás a C.1-ével azonos. A C.1-et leszorító négy M3 apa–anya távtartó vállára ül a P1. Felül négy M3 csavar és alátét fogja meg. A 25 mm távtartóhossz a szerelési modell tervezési értéke. A P1 egyik hosszanti hídja és két oldalsó szára szabad hozzáférést hagy a J7 és a szenzorcsatlakozók fölött. A HM-10 hordozó a P1 elülső szélén szigetelő rögzítőtalpat kap. [KiCad-összeállítás és beépítési méretek](../../mechanika/kocsi-3d/README.md)

KiCad 10.0.8-cel a kapcsolási rajz, a huzalozás és a panel–kapcsolási rajz egyezése ellenőrizhető. A P1 rendszerszintű próbamérései a beültetés után végezhetők el. [ERC-jegyzőkönyv](P1-ERC.rpt) · [DRC-jegyzőkönyv](P1-DRC.rpt)

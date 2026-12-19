# P1 · Kocsitáp és rádióillesztés

**Archív terv, korai fázis, gyártásra nem való.** Az aktuális változat a [rev C](../../../elektronika/rev-c/README.md).

[Rev B alkatrész-adatlapok pozíció és cikkszám szerint](../adatlapok/p1.md)

A P1 kétoldalas, 155 × 84 × 1,6 mm-es panel. A lánc kéteres kábelén érkező 24 V-ból állítja elő a C.1 J3 csatlakozója számára a védett szenzortápot, az 5 V-ot és a 3,3 V-ot. A P1 másik két csatlakozója a C.1 UART0 portját köti a HM-10 adapterhez. [KiCad-projekt](kele-p1.kicad_pro) · [Kapcsolási rajz](kele-p1.pdf) · [Panel](kele-p1.kicad_pcb) · [Rendszerbekötés](../../../docs/akkumulator-es-kabelkoteg.md)

| Pozíció | Alkatrész és szerep |
| --- | --- |
| J1 | JST B2P-VH, 3,96 mm. 1 = névleges 24 V az F4 felől, 2 = RET0. |
| D1 | 1N5819, DO-41, soros fordítottpolaritás-védelem. A katódcsík a biztosítók felé néz. |
| D2 | Rev B. SMBJ28A TVS (SMB) a D1 után, VPROT és 0V között: a hajtás és K1 kapcsolásából eredő tranziensek ellen. A 28 V a TVS üzemi zárófeszültsége. A szenzortáp és az U1 tranziensvédelmét [külön igazolni kell](../meretellenorzes.md). |
| F2, F3 | TR5 foglalat, Littelfuse 560. Az első próbához T250 mA a szenzoroknak és T315 mA az 5 V-os szabályozó bemenetén. DC-re minősített, legalább 32 V-os betét szükséges. Az F4 és a helyi biztosítók szelektivitását a telep várható zárlati áramával és a betétek görbéivel kell ellenőrizni. |
| U1, C1 | TRACO TSR 1-2450 kapcsolóüzemű átalakító. 1 = IN, 2 = RET0, 3 = 5 V. A 22 µF / 50 V-os EEU-FC1H220 teste Ø5 × 11 mm, lábtávja 2,0 mm. A helyi P1 lábnyom és a STEP-modell ezeket a méreteket követi. [Ellenőrzés és beültetési feltételek](../meretellenorzes.md) [TRACO adatlap](../../../elektronika/adatlapok/traco-tsr1.pdf) |
| U2, C2, C3 | MCP1700-3302E/TO, TO-92. Az egyenes lábak osztása 1,27 mm. A nyákon három Ø0,85 mm-es furat fogadja őket. 1 = GND, 2 = IN, 3 = OUT. Kondenzátorok 2,2 µF / 16 V X7R, 1206. Mindkettőnél legalább 1 µF üzemi kapacitást kell biztosítani. 50 mA rádióárammal a 3,3 V-os fokozat számított disszipációja 85 mW. [Microchip adatlap](../adatlapok/microchip-mcp1700.pdf) |
| J2, J3, J4 | B4B-XH-A a C.1.J3 tápjához, B5B-XH-A a C.1.J5 jeleihez és B5B-PH-K a rádióadapterhez. A teljes érlista a rendszerbekötésben található. |
| U3, C4 | SN74LVC1G17DBVR, SOT-23-5, 100 nF kerámia tápszűréssel. A C.1 osztott TX jelét fogadja. A 3,3 V-os kimenet a modullal együtt kap tápot; rev B-től ez közvetlenül az U2 kimenete (a korábbi VRAD hálózat megszűnt, a C.1 J5/1 párhuzamos ér). Az Ioff funkció kikapcsolt állapotban véd a jeloldali visszatáplálástól. [TI adatlap](../adatlapok/ti-sn74lvc1g17.pdf) |
| R1, R2 | 47 kΩ, 0805. R1 a PIO1 bemenetet RET0-ra húzza. R2 a rádió TX vonalát a rádió tápjára húzza, így a leválasztott modul mellett az UART nyugalmi szintje magas. |

**Rendelési számok.** Mindkét fájlban (kapcsolási rajz és NYÁK) rejtett `MPN` és `Manufacturer` mezőként szerepelnek; az F2 és F3 a `Holder` mezőben a foglalat számát is hordozza.

| Pozíció | Gyártó · MPN |
| --- | --- |
| C1 | Panasonic EEU-FC1H220 (22 µF / 50 V, FC sorozat) |
| C2, C3 | Murata GRM31MR71C225KA35L |
| C4 | Murata GRM31MR71H104KA01L |
| D1 | Diodes Inc. 1N5819-T |
| D2 | Littelfuse SMBJ28A |
| F2 | Littelfuse 37202500411 (TR5, T250 mA), foglalat 56000001009 |
| F3 | Littelfuse 37203150411 (TR5, T315 mA), foglalat 56000001009 |
| J1 | JST B2P-VH(LF)(SN) |
| J2 | JST B4B-XH-A(LF)(SN) |
| J3 | JST B5B-XH-A(LF)(SN) |
| J4 | JST B5B-PH-K-S(LF)(SN) |
| R1, R2 | Yageo RC0805FR-0747KL |
| U1 | TRACO Power TSR 1-2450 |
| U2 | Microchip MCP1700-3302E/TO |
| U3 | Texas Instruments SN74LVC1G17DBVR |

A 372-es TR5 betétek adatlapja váltakozó áramú megszakítóképességet ad meg; a fenti „DC-re minősített, legalább 32 V-os” követelményt rendelés előtt a betét adatlapján vagy a gyártónál ellenőrizni kell.

Az első terhelési keret a szenzorágon a Leuze kézikönyve szerinti legfeljebb 50 mA (a típustábla 30 mA-t ír), valamint az IS40 legfeljebb 20 mA saját árama és 2 × 20 mA kimeneti árama, összesen kb. 110 mA. Az 5 V-os ág 250 mA becsült terhelésével (a rádióval együtt) és 80% feltételezett DC/DC-hatásfokkal további kb. 66 mA jut a 24 V-os bemenetre. Így a várható összesen kb. 0,18 A; az F2 T250 mA-es betéte a szenzorágon kb. 2,3-szoros tartalékot ad, az első kábelvizsgálat 0,25 A-es terhelési pontot használ. A tényleges áramot, tápzajt és a zárt doboz hőmérsékletét beültetett kártyával kell mérni. A Leuze típustáblája szerinti 18–30 V-os tartomány miatt a szenzortáp a D1 esése után is legyen legalább 18 V.

A [P1.pretty](P1.pretty/) az EEU-FC1H220, az egyenes lábú MCP1700 és az 5,08 mm-es TR5 foglalat helyi lábnyomait tartalmazza. A három alkatrésztípus könyvtári hivatkozása a kapcsolási rajzon is frissült. Az U2 1,06 mm-es padjainál a névleges rézgyűrű legkeskenyebb része 0,105 mm, a padok között 0,21 mm marad. A gyártó tűréseit ehhez kell ellenőrizni.

**J9 szerviznyílás.** A P1 bal felső sarkától X = 126–144 mm között, a felső éltől 15 mm mélyen nyitott kivágás található R2 belső sarkokkal. A kivágás mögötti híd 10 mm széles. A J9 a C.1-en marad, a kivágás a függőleges hozzáférést biztosítja. [P1 beültetés](../mechanika/p1-rev-b.png) · [Próbatest](../mechanika/j9-illesztes.png)

A P1 alkatrészoldallal felfelé a C.1 fölé kerül. A négy Ø3,2 mm-es rögzítőfurat a bal felső panelsarokhoz képest X = 5 és 150 mm, Y = 5 és 79 mm. A 145 × 74 mm-es furatkiosztás a C.1-ével azonos. A C.1-et leszorító négy M3 apa–anya távtartó vállára ül a P1. Felül négy M3 csavar és alátét fogja meg. A 25 mm távtartóhossz a szerelési modell tervezési értéke. A P1 egyik hosszanti hídja és két oldalsó szára szabad hozzáférést hagy a J7 és a szenzorcsatlakozók fölött. A HM-10 hordozó a P1 elülső szélén szigetelő rögzítőtalpat kap. [KiCad-összeállítás és beépítési méretek](../mechanika/README.md)

A rev B panel alsó (B.Cu) rétegén 0V-os kitöltés van, a HM-10 antennája alatt (x 28–61, y 74–92 mm) kitöltést tiltó zónával; a D2 TVS anódja mellett két 0V-os via köti a kitöltést. KiCad 10.0.8-cel a rev B kapcsolási rajz ERC-je, a panel DRC-je és a panel–kapcsolási rajz összevetése egyaránt hibamentes. [kicad-happy ellenőrzés](../kicad-happy-felulvizsgalat.md) A P1 rendszerszintű próbamérései a beültetés után végezhetők el. [ERC-jegyzőkönyv](kele-p1-erc.rpt) · [DRC-jegyzőkönyv](kele-p1-drc.rpt)

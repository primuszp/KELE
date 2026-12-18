# Sanguino mérőkocsi · elektronikai előterv

[Sanguino v1.0 szerelési útmutató](adatlapok/sanguino-v10-szereles.pdf) · [A korábbi U3 puffer adatlapja (TI SN74HCT125)](adatlapok/sn74hct125.pdf)

**Archív tervdokumentum.** Az aktuális változat a [KELE C.1](../../../rev-b/kicad/README.md).



[Rev A.3 hordozópanel · KiCad, Gerber, furatfájlok és mechanikai rajz](hordozopanel/README.md). Az alábbi rendszerábrán szereplő külön MAX3232 próbapanel funkcióját a hordozón U1 veszi át.

[Rendszerterv, időzítés és adatmegőrzés](rendszerterv.md) · [Alkatrészjegyzék, adatlapok és jelszintek](alkatreszjegyzek.md) · [Teljes bekötési rajz – nagyítható SVG](bekotes.svg)

![Sanguino, motorvezérlő, szenzorok, BLE és a tápágak bekötése](bekotes.svg)

A telefonról indítható a referenciakeresés és a szelvénymérés. A Sanguino vezérli a kocsi mozgását, kiolvassa a lézeres távolságot és a két dőlésszöget, majd egy mérési ponthoz rendeli őket. Ez új rendszerterv. Az archív Windows-kliens a történeti adatok értelmezéséhez használható.

```mermaid
flowchart LR
    Tel[Telefon] <-->|Bluetooth LE| BLE[BLE modul]
    BLE <-->|UART0, szintillesztés| MCU[Sanguino ATmega1284P]
    Laser[Leuze a kocsin] --> IF[MAX3232 · RS-232 / 5 V] -->|UART1| MCU
    Tilt[Kübler IS40 a kocsin] --> ADC[Két analóg bemenet] --> MCU
    MCU <-->|I²C| FRAM[Nem felejtő pontnapló]
    MCU -->|STEP / DIR| Driver[Áramszabályozott meghajtó] --> Motor[NEMA 23]
    Limit[Túlfutás és helyi leállítás] -->|Hardveres tiltás| Driver
    Limit --> MCU
    Home[Referencia és mérési végpont] --> MCU
```

## Elhelyezés és villamos illesztés

### A kocsi kábelvégei

[Képes szerelési útmutató a lézerkábelhez és a Sanguino UART1 bekötéséhez](lezer-rs232/README.md)

A rajz 07-es részén a Leuze nyolcpólusú és a Kübler ötpólusú M12 csatlakozójának érintkezőnézete látható. Szereléskor a betét számozását használd. A lézer kábelére kézzel felírt színek és az IS40 belső szalagkábelének színei a régi gépre vonatkoznak. [Leuze kábeljegyzet és elölnézet](../../../prototipus/Documents/K%C3%A1bel%20bek%C3%B6t%C3%A9s%20%28Leutz%29.jpg) · [Szalagkábel-jegyzék](../../../prototipus/Programoz%C3%A1s/KELE%20Source2/KELE/Szalagk%C3%A1bel.txt)

A lézer M12/6 sárga ere a felvételen látható MAX3232 panel J1/3 pontjára, az M12/3 fekete ere a J1/5 jelföldre kerül. A panel külső **Tx** tüskéje a sárgászöld próbavezetéken át az új tervben a **PD2/RXD1** lábra csatlakozik. Opcionális visszirány: **PD3/TXD1 → narancssárga → külső Rx → J1/2 → fehér → M12/2**. A külső Vcc piros vezetéke +5L, a Gnd fekete vezetéke közös 0 V. A lézer külön +24S táplálást kap az M12/1 piros erén. A „fekete (árnyék)” feljegyzés miatt ellenőrizd az M12/3 folytonosságát. [A próbapadi összekötés](lezer-rs232/kepek/05-sanguino-osszekotes.jpg)

Az IS40 kábeloldali párja ötpólusú M12 anya. A régi szalagkábel lila ere +12 V-ot vitt az 1-es lábra. A +24S az új terv külön szenzorága a 10–30 V-os áramkimenetű kivitelhez. A gyári kábel **szürke** ere (M12/5, nullázás) külön szigetelendő, míg a belső szalagkábel **szürke** ere az X jelet viszi (M12/4). A két szürke ér eltérő funkciójú.

Az első prototípushoz a vezérlő és a meghajtó a váz motor felőli végére kerülhet. A kocsi szenzorkábelét hajlékony kábelvezető viszi, a motorvezetéktől elkülönítve. Ezzel a motorimpulzusok helyben keletkeznek. Kiindulási táplálás a korábbi gerenda 24 V-os rendszere, külön biztosított motor- és szenzorággal. A 24 V-os ág tényleges maximumát teljesen töltött akkumulátornál is ellenőrizni kell. Az MCU számára stabilizált 5 V-os DC/DC, a BLE modulhoz annak adatlapja szerinti 3,3 V-os táp és UART-szintillesztés szükséges.

| Egység | Terv és kiválasztási feltétel |
| --- | --- |
| Sanguino | ATmega1284P, 16 MHz, 5 V. A két hardveres UART egyidejűleg kezeli a folyamatos lézeradatot és a telefont kiszolgáló modult. Programozás ISP-n, a RESET és az SPI lábak kivezetésével. [Electronics-Hub Sanguino](https://github.com/primuszp/Electronics-Hub/blob/02a6b94a3ed7738bc45029e7805f99bfc5c394a7/Boards/Sanguino/sanguino.md) |
| Leuze ODSL 8/D4-400-S12 | A felvételen azonosított cikkszám **50039615**. Mérési tartomány 20–400 mm, soros RS-232/RS-485 kimenetek. A konkrét példány címkéjén **18–30 V DC, 30 mA** szerepel; a tervezett szenzorág 24 V. Az RS-232 adatkimenet a nyolcpólusú M12 csatlakozó 6-os érintkezője (9600 baud, 8N1). [A beépített példány címkéje](../../../../elektronika/adatlapok/leuze-odsl8-tipustabla.jpg). [Leuze katalógus, 210. oldal](https://automation-dfw.com/pdf_elec/leuze-04measuringsensors.pdf) |
| Kübler 8.IS40.22121 | A típustábla és az adatlap alapján ±45°, két 4–20 mA-es kimenet és 10–30 V DC táp. [Típustábla, kábel és próbapadi mérés](dolesmero/README.md) A gyártói terhelési határ csatornánként 200 Ω. Javaslat X és Y csatornánként 180 Ω, 0,1%, 0,25 W precíziós sönt, közös analóg referenciafölddel. A névleges jel 0,72–3,60 V, a maximális disszipáció 72 mW. A kábel soros ellenállásával együtt is tartsd a terhelési határt. A bemenet kapjon RC-szűrést és túlfeszültség-védelmet. |
| NEMA 23 | Az azonosított 23LC064-025-8W-F10 motor adatlapjának -1.5 jelű sora szerinti kétfázisú, 1,8° lépésszögű, 1,25 A/tekercs, 1,5 Nm névleges nyomatékú motor. Nyolc kivezetésénél a gyári táblázat szerint bipoláris soros kapcsolásban 1,25 A, párhuzamosban 2,5 A a megadott maximum. Bekötés előtt ellenőrizd a tekercspárokat és a meghajtó áramértékeinek értelmezését. |
| Motorvezérlő | A beépített meghajtó címkéjén 20–50 V DC szerepel. Vezérlőbemenetei PUL+/− (lépés), DIR+/− (irány) és ENA+/− (engedélyezés). A tápkapcsok GND és +V, a két motortekercs kapcsai A+/A− és B+/B−. A pontos típusjel, a bemeneti áram, a minimális impulzusszélesség és az ENA aktív szintje még ellenőrzendő. A Sanguino kimeneti illesztőjét ezek alapján kell méretezni. Reset, tápvesztés vagy szakadt engedélyező kör esetén a hajtás tervezett alapállapota tiltott. [A meghajtó címkéje](../../../prototipus/K%C3%A9pek/%C3%89p%C3%ADt%C3%A9s%20%282017%29/20170210_144334507_iOS.jpg) · [Csatlakozók és DIP-kapcsolók](../../../prototipus/K%C3%A9pek/%C3%89p%C3%ADt%C3%A9s%20%282017%29/20170210_144300625_iOS.jpg) |
| Mobilkapcsolat | Tervezett jelölt a csupasz HM-10 (3,3 V), UART0-n. A TX és PIO1 jelet a SN74HCT125 illeszti az 5 V-os MCU-hoz, a visszirányt 1 kΩ/2 kΩ osztó. A PIO1 állandó kapcsolatjeléhez a V303 firmware-ben AT+PIO11 beállítás szükséges. A modulváltozat, a tényleges párosítási mód és a hordozópanel ellenőrzendő. [HM-10 adatlap](../../../../elektronika/adatlapok/jnhuamao-hm-10.pdf) |

A 2017. február 10-i fotón az 5–8. DIP-kapcsoló sorrendben OFF, OFF, ON, ON állásban van. A január 30-i címkefotó táblázata ehhez 1600 impulzus/fordulatot rendel. Az 1,8°-os motorral ez 1/8 mikrolépés. Közvetlen orsóhajtásnál az impulzus/mm érték 1600 osztva az orsó egy fordulatára jutó elmozdulással (mm). Az új gépen a kapcsolóállást és az előtolást újra fel kell venni. [Beállítási táblázat](../../../prototipus/K%C3%A9pek/%C3%89p%C3%ADt%C3%A9s%20%282017%29/20170130_091406692_iOS.jpg) · [A kapcsolók állása](../../../prototipus/K%C3%A9pek/%C3%89p%C3%ADt%C3%A9s%20%282017%29/20170210_144300625_iOS.jpg)

## Motor és meghajtó bekötése

A motor nyolc gyári vezetékszínét az adatlap 4. oldaláról vettük. A köztes kábel vagy sorkapocs színei eltérhetnek. Áramtalanított, leválasztott motoron folytonosságméréssel kövesd végig a vezetékeket. Az ellenállásmérés az összetartozó tekercsvégeket igazolja, a tekercsek polaritását a gyári színkiosztás adja meg.

| Meghajtókapocs | Bipoláris párhuzamos | Bipoláris soros |
| --- | --- | --- |
| A+ | citromsárga és fekete | citromsárga |
| A− | piros és kék | kék |
| B+ | zöld és narancs | zöld |
| B− | barna és fehér | fehér |
| Külön kötések | Mind a nyolc ér a négy kapocshoz csatlakozik. | Piros a feketével, barna a naranccsal összekötve. A két kötést külön szigeteld. |
| Adatlap szerinti fázisáram felső határa | 2,5 A | 1,25 A |

A két oszlop két teljes bekötési változat. A választást a meghajtó beállítható áramtartománya határozza meg. A DIP-kapcsolók áramértékeit a motoréval azonos alapon (csúcs vagy effektív) kell összevetni. Csak olyan kapcsolást használj, amelyhez van megengedett áramfokozat.

| Forrás | Cél | Bekötés |
| --- | --- | --- |
| 24 V DC tápegység | Meghajtó +V, GND | Biztosított pozitív ág a +V kapocsra, negatív ág a GND-re. A Sanguino külön stabilizált 5 V-os ágat kap. |
| Sanguino PD5/OC1A | PUL+/PUL− | Egy illesztőcsatorna adja a lépésimpulzusokat. |
| Sanguino PD6 | DIR+/DIR− | Második csatorna állítja az irányt az első lépés előtt. |
| Sanguino PD7 és a helyi védőkör | ENA+/ENA− | Az engedélykérést a védőkör felülbírálja. Az árammentes bemenet hatását ellenőrizni kell a letiltó kapcsolás véglegesítéséhez. |

**Lehetséges 5 V-os jelillesztés.** Ha a bemenetek igazoltan alkalmasak 5 V-os közös anódos vezérlésre, a három pozitív jelkapocs a stabilizált +5 V-ra kerülhet. A három negatív kapcsot külön nyitott kollektoros csatorna húzza a jeloldali 0 V-ra. A jeloldali 0 V közös a Sanguino földjével. A meghajtó a 24 V-ot a +V tápkapcson kapja. A bemeneti névleges áram és a beépített előtét alapján választható ki az illesztő és az esetleges külső soros ellenállás.

Az első próbán álló gépen ellenőrizd a táp polaritását, az áramfokozatot és a hardveres tiltást. A motorcsatlakozót csak feszültségmentes meghajtón bontsd vagy kösd át. Kis lépésfrekvencián, rövid elmozdulással ellenőrizd a menetirányt és a megállítást. A csatlakoztatáshoz az orsó előtolása nem szükséges, a milliméterben megadott mozgatáshoz viszont be kell mérni.

## MCU-lábfoglalás az első próbapanelhez

| ATmega1284P port | Jel | Funkció |
| --- | --- | --- |
| PD0/RXD0, PD1/TXD0 | BLE TX, RX | Keresztezett UART. Bootloaderes soros programozáskor a BLE adóját le kell választani. |
| PD2/RXD1, PD3/TXD1 | Lézer UART1 | 16-os láb: MAX3232 Tx → RXD1. 17-es láb: opcionális TXD1 → MAX3232 Rx. |
| PA0/ADC0, PA1/ADC1 | TILT_X, TILT_Y | Külön bemenet a két söntön |
| PD5/OC1A, PD6, PD7 | STEP, DIR, ENABLE_REQUEST | Timer1 időzíti a lépéseket. A meghajtót csak zárt hardveres védőkör mellett lehet engedélyezni. |
| PB4, PB1 | HOME, END | Üzemi referencia és mérési végpont |
| PB2, PB3 | LIMIT_OK, BLE_CONNECTED | A hardveres letiltás és a rádió állapotának visszaolvasása |
| PC0/SCL, PC1/SDA | FRAM napló | DIP 22 és 23, 5 V-os I²C, 0x50. |
| PB5, PB6, PB7, RESET | ISP | Programozócsatlakozó |

A két mechanikai vég túlfutás-érzékelője és a helyi leállító a védőkörön át ejtse el K1-et. A rajz szerint K1 bontja a meghajtó motoroldali betáplálását, a Sanguino a segédérintkezőt olvassa. A kapcsolás polaritását és az érzékelők szakadáskori viselkedését a konkrét meghajtóval kell igazolni. A HOME és END érzékelők az üzemi mozgást vezérlik.

## Mérés és telefonos vezérlés

1. Bekapcsoláskor a pozíció ismeretlen. A telefon kapcsolódás után állapotot kér, a kezelő HOME parancsot ad. A vezérlő korlátozott úton és időn belül, lassú második ráállással rögzíti a nullpontot.
2. A SCAN parancs megadja a hosszt és a mintaközt milliméterben. A vezérlő ellenőrzi az értékeket a bemért úthosszhoz. A lépés/mm értéket az orsó előtolásából, az áttételből és a mikrolépésből számítja, majd ismert elmozduláson ellenőrizni kell. A számolt pozíció nyílt hurkú.
3. Első mérési módként a kocsi minden mintaponton megáll. A firmware kivárja a mechanika és az IS40 beállását, majd friss lézer- és dőlésmintát rendel az adott pozícióhoz. Az IS40 adatlap szerinti 90%-os válaszideje 0,1 s. A szükséges várakozás a kocsi rezgésével együtt mérendő.
4. A lézer két bájtjának alsó bitje sorrendben 0 és 1. A 14 bites adat: `(low >> 1) | ((high >> 1) << 7)`. Új alsó bájt felülírja a félbemaradt párt. A távolság skáláját ismert céltávolságokon, az IS40 két tengelyét külön kell kalibrálni. A történeti sönt 220 Ω. Az új 180 Ω és 5,00 V referencia névleges induló képlete `fok = 0,15258789 × ADC − 67,5`. A felszerelt kocsin az X és Y csatornához külön nullpontot és meredekséget kell felvenni. [Átszámítás és kalibrálási eljárás](dolesmero/README.md#tengelyenkénti-kalibrálás-a-felszerelt-kocsin)
5. A telefon pon­tonként megkapja a mérésazonosítót, sorszámot, időbélyeget, számolt kocsipozíciót (mm), távolságot (mm), X/Y dőlést (°) és érvényességi jelzést. A firmware frissességet és tartományt ellenőriz. A profil geometriai korrekciójához fel kell mérni a lézertengely és a két dőléstengely helyzetét a sínhez képest.

**Tervezett BLE-protokoll.** Parancsok: STATUS, HOME, SCAN, STOP. Minden kérés kapjon azonosítót és ACK vagy ERR választ. Ugyanazon azonosító ismétlése ne indítson második mozgást. Az állapotok: alaphelyzet nélküli, referenciakeresés, kész, mérés, hiba. A STOP mozgás közben is elsőbbséget kap. A lezárt pontok FRAM-ba kerülnek. A telefon tartós mentés után nyugtáz. Kapcsolatvesztésnél vagy a napló megtelése előtt a kocsi megáll; a hiányzó sorszámok visszaolvashatók. Újracsatlakozáskor a telefon lekéri az állapotot, a mérés folytatása külön kezelői művelet.

## Próbapadi átvétel

| Próba | Elfogadási feltétel |
| --- | --- |
| Tápok, motor nélkül | Mért 5 V és modultáp az adatlap szerinti tartományban. Reset alatt tiltott meghajtó. |
| Szenzorok | Legalább három ismert távolságon és mindkét tengelyen ismert dőlésekkel rögzített nyers és átszámított adatok. Szakadt érzékelő vagy elavult minta hibajelzést ad. |
| Hajtás, kis sebességgel | Ismételt HOME után mért nullpontszórás, ismert úton mért lépés/mm, dokumentált fékút. Mindkét túlfutás és a helyi leállítás a telefontól függetlenül tilt. |
| Telefon | Kapcsolódás, HOME, rövid SCAN, STOP, majd kapcsolatbontás menet közben. Nincs önálló újraindulás. A mentett profil sorszámaiból kimutatható a hiányzó pont. |
| Teljes szelvény | Ismert profil ismételt mérése mindkét irányban. A pontossági célhoz a megengedett magassági és helyzethibát még rögzíteni kell. |

**A kapcsolási rajz lezárásához** szükséges a meghajtó bemeneti adatai, az orsó előtolása, a tényleges táptartomány és a végállásérzékelők kimenettípusa. Az alkatrészek darabszámait, a gyártói PDF-eket és a jelszintenkénti ellenőrzési értékeket az [alkatrészjegyzék](alkatreszjegyzek.md) tartalmazza.

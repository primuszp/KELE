# KELE • A keresztszelvény-mérő rendszerterve

> **Rev C:** a leírás a rev B elnevezéseit (C.1 főpanel, P1 táppanel, W02/W05/W06) használja. A kocsi elektronikája ma az egypaneles [rev C](../elektronika/rev-c/DESIGN.md): a J1, J2, J7, J8, J9 és a W03, W04, W07, W08 változatlan, a P1 és a W02/W05/W06 elmaradt, a betáp a W01-en a J24-re érkezik.

A mérőkocsi fogasszíjhajtással halad a gerendán, és kijelölt pontokban megáll az útfelület fölött. Minden ponthoz a referenciahelytől számított keresztirányú hely, a lézerrel mért távolság és a kocsi két dőlésszöge tartozik. A cél a kalibrált útkeresztszelvény előállítása úgy, hogy a nyers adatok és az érvénytelen minták utólag is visszakereshetők legyenek.

A terv két huzalozott KiCad-panelt, rendszer-kapocsrajzot és gépészeti beépítési modellt tartalmaz. A mérési ciklus, a telefonos kezelés és a hibakezelés alább leírt működése fejlesztési specifikáció. A beültetett gép működését, pontosságát és megállási útját méréssel kell igazolni. [Fejlesztési állapot](allapot.md) · [Felülvizsgálat és rev B javaslatok](../archiv/rev-b/felulvizsgalat.md) · [Firmware-specifikáció](firmware-specifikacio.md)

## A gerenda és a mérőkocsi

| Hely | Beépítés és feladat |
| --- | --- |
| Fix gerendavég | A 24 V-os telep, az ágvédelem, a leállítóegység, a kontaktor, a léptetőmeghajtó és a motor a vázon van. A motor fogasszíjon mozgatja a kocsit. A hajtásdoboz a modellben a jobb végen áll, a telep a bal, kerekes végen, a kerekek mögött; a 24 V-os tápkábel a gerenda mentén fut át. |
| Kocsialváz | A sárga alsó lemez alján a Leuze lefelé néz. Kábele a felső lemez meglévő 25 × 20 mm-es ablakán jut fel. A Kübler az alsó lemez tetején, elfektetve ül. Külön felső furaton csak a kábel szabad vége halad át. |
| Panelpár | A 200 × 100 × 4 mm-es ezüst felfogatón lévő dobozban alul a C.1 főpanel, fölötte a P1 táp- és rádiópanel ül. Mindkettő 155 × 84 mm. A négy közös M3 csavartengely osztása 145 × 74 mm. A P1 a C.1-et leszorító négy távtartóra fekszik. A 25 mm-es távtartóhossz szerelési célméret. |
| Telefon | Bluetooth LE kapcsolaton adja meg a menet paramétereit, fogadja a mérési rekordokat és nyugtázza a tartós mentést. A pozíciót és a szenzoradatokat a kocsi vezérlője rendeli össze. |

Az archív vázrajz szerinti gerendahossz **4000 mm**. A hasznos mérési hossz a felszerelt kocsin, a HOME-hoz és a biztonságos lassítási pontokhoz képest mérendő. A felső lemez négy rögzítőcsapján a Ø14 mm az alátét külső átmérője. A csapmenet és a szükséges átmenőfurat a gépen ellenőrizendő. [Méretrajz](../mechanika/felfogato.pdf) · [Szerelési méretek és KiCad 3D](../mechanika/kocsi-3d/README.md) · [A teljes gép 3D-modellje és működése](../mechanika/kocsi-3d/README.md#a-teljes-gép)

![A két panel és a négy közös távtartó a kocsiban](../archiv/rev-b/mechanika/panelszendvics.png)

## Tápellátás és a három mozgó kábel

A fix BT1 egy névlegesen 24 V-os akkumulátor, vagy két, soros üzemre alkalmas 12 V-os egység. A pozitív sarutól az út F0 főbiztosítón, A1 telepvédelmen és S0 főkapcsolón át az elosztásig vezet. **F1 → K1 → A3** a hajtás ága. Az A3-tól a négy fázisvezeték közvetlenül a motorhoz megy. **F4 → W01 → P1.J1** a műszerág. Ez K1 bontásakor tovább táplálja az elektronikát. A két ág saját visszavezetője a fix RET0 csillagpontban találkozik.

A P1-en a D1 után a D2 TVS (SMBJ28A) vágja a tranzienseket, az F2-vel védett szenzortáp pedig követi a telepfeszültséget. Az F3 ágban a TSR 1-2450 állítja elő az 5 V-ot, az MCP1700 ebből a rádió 3,3 V-ját. A tápkapcsokon a teljes teleptartományban ellenőrizni kell a hajtás 20–50 V-os, a Leuze 18–30 V-os és a Kübler 10–30 V-os üzemi tartományát. A1 határértékei, a biztosítók végleges méretezése és a K1 utáni fékegység (A2) kivitele a választott telephez és a tényleges hajtáshoz igazítandó. [Tápelosztás és kábeljegyzék](akkumulator-es-kabelkoteg.md) · [Rendszer-kapocsrajz](../elektronika/rendszer/kele-rendszer.pdf)

| A fix és a mozgó rész között | Bevezetés és végpont |
| --- | --- |
| W01 • műszertáp | Kéteres kábel a jobb oldalfal saját tömszelencéjén át. P1.J1/1 a biztosított +24 V, P1.J1/2 a visszavezetés. |
| W07 • hajtásvezérlés | Egybefüggő szalagkábel, a lánc és a szíjfeszítő felől, alulról felvezetve közvetlenül a C.1.J7-hez. Az 1–2. érintkező a PUL, a 3–4. a DIR, az 5–6. az ENA jelpár. A modellben a szalag 32 mm széles, a felső lemez próbarése 40 × 10 mm. A tényleges szalagot élvédővel és hajlítási rádiusszal együtt kell bepróbálni. |
| W08 • üzemi visszajelzések | Külön, két érpáros hajlékony körkábel saját jobb oldali tömszelencével. A C.1.J8/1–2 a bal HOME nyitóérintkezője, az 5–6 a K1 záró segédérintkezője. A 3–4. hely üres a dugóban. A két érintkező saját jelvisszavezetést kap. |

A kocsin belül W02 köti a P1.J2 tápkimenetét a C.1.J3-hoz. W03 a Leuze kábele a C.1.J1-re, W04 a Kübler kábele a C.1.J2-re. W05 a C.1.J5 és P1.J3 közötti rádiós jelköteg, W06 a P1.J4-et köti a HM-10 adapteréhez. [Csatlakozók felülnézete](../archiv/rev-b/mechanika/csatlakozok-felulnezet.png) · [Lábkiosztás és vezetékszínek](bekotes.md)

![A kocsi csatlakozói és a kábelek bekötési helyei](../archiv/rev-b/mechanika/csatlakozok-felulnezet.png)

## Mérőjelek, kommunikáció és hajtás

A C.1 rev B főpanelen foglalatos, 5 V-ról működő, 16 MHz-es ATmega1284P-PU látja el a Sanguino szerepét. A két hardveres soros port külön szolgálja ki a lézert és a rádiót. [C.1 kapcsolási rajz](../archiv/rev-b/kicad/kele-c1.pdf) · [P1 kapcsolási rajz](../archiv/rev-b/tap-radio/kele-p1.pdf)

| Funkció | A jel útja |
| --- | --- |
| Leuze ODSL 8 • UART1 | C.1.J1 → a főpanelre beültetett U1 MAX3232 → PD2/RXD1. Az ODSL 8 parancs nélkül, folyamatosan küldi a kétbájtos 14 bites értéket (0,1 mm); a PD3/TXD1 → JP1 parancsirány csak tartalék, JP1 alaphelyzetben nyitott. A szenzoroldal RS-232, a processzoroldal 5 V-os logika. |
| Kübler IS40 • ADC0 és ADC1 | A C.1.J2-n beérkező két 4–20 mA-es jel külön 180 Ω eredőjű söntön 0,72–3,60 V-ot ad. Tengelyenként 1 kΩ, ADG7421F bemenetvédelem és az ADC oldalán 100 nF-os szűrés vezet a PA0 (X), illetve PA1 (Y) lábra. Az ADC referenciája az U6 4,096 V-os sönt-referenciája, az ADG7421F hibajele a PC2 bemenetre fut. Mindkét csatorna saját nullpontot és meredekséget kap. |
| HM-10 • UART0 | A rádió TX-je az 5 V-os VHCT125A-n át PD0/RXD0-ra jut. PD1/TXD0 egy 1 kΩ / 2 kΩ osztón és a P1 3,3 V-os pufferén át hajtja a rádió RX-ét. PIO1 külön kapcsolatjel a PB3 bemeneten. |
| Motorvezérlés • J7 | PD5/OC1A adja a STEP-et, PD6 az irányt, PD7 az üzemi engedélyt. A Q1–Q3 kimeneti fokozatok a meghajtó három optobemenetének negatív ágát kapcsolják, a páratlan kapcsok az RT1 PTC-vel leválasztott +5D sínen vannak. |
| Helyzet és napló | S5 HOME → PB4, K1 visszajelzés → PB2, mindkettő 2,2 kΩ felhúzással, BAV99 bilinccsel és 4,7 kΩ + 10 nF szűréssel. Az U2 MB85RC256V FRAM a PC0/SCL és PC1/SDA I²C buszon tárolja a rekordokat. A J9 ISP szolgál a vezérlő programozására. |

![A két panel teljes beültetése, alkatrészoldali nézet](../archiv/rev-b/mechanika/teljes-beultetes.png)

## Belső végálláskapcsolók és leállítás

A bal végkereszttartóra belülről rögzített rövid konzol hordja az **S5 HOME** és az **S2 bal túlfutás** görgőjét. A jobb végkereszttartó belső konzolján az **S3 jobb túlfutás** áll. A sárga kocsilemez alá csavarozott, két végén lejtős rámpa mindhárom görgőt működteti. A kapcsolók vezetékeit a meglévő sínperem alatt lehet rögzíteni.

![A teljes gerenda, a két belső kapcsolókonzol és a kocsi működtetőrámpája](../mechanika/kocsi-3d/gerenda-vegallasok.png)

A modellben a bal végtől az S2 görgője 105 mm-re, az S5-é 147 mm-re áll. Balra haladva a kocsi először az S5-öt éri el, majd további 42 mm után az S2-t. Az S3 a jobb végtől 78 mm-re van. A rámpa görgővonala a belső sínfaltól 38 mm-re fut. A 6 mm-es működtetőút és a konzolok furathelyei próbaméretek. A konzol alja 6,3 mm-rel a lézer optikai ablaka alá ér, a sugártól oldalra. [Forgatható KiCad-modell](../archiv/rev-b/mechanika/kele-kocsi.kicad_pcb)

A HOME az üzemi referencia. A jobb üzemi végpontot a vezérlő a HOME-tól számított, bemért hasznos út alapján éri el, előtte lassít. Az S1 helyi vészleállító és az S2/S3 két-két kényszernyitású nyitóérintkezője a fix oldali SR1 két felügyelt csatornájára csatlakozik. Túlfutáskor az SR1 elejti a K1 kontaktort, amely bontja az A3 hajtás betápját. A kocsi a K1 külön segédérintkezőjét olvassa vissza. A tükörérintkezős kontaktor-ellenőrzés és a kézi visszaállítás helyben történik. A leállításhoz a mikrovezérlő és a rádió működésétől független áramút tartozik. [Szerkeszthető kapocsrajz](../elektronika/rendszer/kele-rendszer.kicad_sch)

A kapcsolás pontjától a mechanikus ütközőig rendelkezésre álló út mindkét irányban haladja meg a legnagyobb engedélyezett sebességgel és terheléssel mért teljes leállási utat, szerelési és mérési tartalékkal együtt. A rámpa az ütközőnél is tartsa nyitva a kapcsolót. A szükséges kényszernyitási utat és a megengedett túllöketet a választott kapcsoló adatai alapján kell ellenőrizni. [A kapcsoló beépítése és működtetőútja](https://www.ia.omron.com/support/guide/30/further_information.html)

**Az ENA kapocs szerepe.** A felszerelt T2CNC meghajtó pontos típusa ismeretlen. A forgalmazó egyes MSD hajtásoknál kifejezetten leírja, hogy nyitott ENA bemenet mellett a hajtás engedélyezett. Ezért egy sorosan az ENA vezetékébe tett bontóérintkezőre nem alapozható a védelem. A K1 bontása után a hajtás kondenzátoraiban maradhat energia, a szabadon gördülő kocsinak pedig kifutása van. Ha a két vég felé mért megállási út meghaladja a rendelkezésre álló helyet, a sebességet korlátozni vagy a fékezést át kell tervezni. A védőkör végleges kialakítását és szükséges hibatűrését a gép kockázatértékelése és a próba határozza meg. [T2CNC, az MSD hajtások ENA működése](https://www.t2cnc.hu/downloads/T2-CNCUSB/usbcnc-kezikonyv.pdf) · [Pilz, nyomatéklevétel és kifutás](https://www.pilz.com/en-IE/lexicon/sicher-abgeschaltetes-moment-sto)

**Visszaállítás túlfutás után.** A leállítás reteszelt. A kezelő a hajtást leválasztja, megvárja a közbenső kör kisülését, majd a mozgás ellen biztosított kocsit ellenőrzötten visszahelyezi a munkatartományba. Csak a két csatorna és a kontaktor-visszajelzés helyreállása után legyen lehetséges a helyi kézi nyugtázás. A nyugtázás önmagában ne indítson mozgást. Külön indítóparancs és új referenciafelvétel szükséges. Motoros visszajáratás működtetett túlfutáskapcsolóról külön tervezett feloldási üzemmódot igényelne.

## Tervezett mérési ciklus

1. **Indítás.** Reset után tiltott léptetés, ismeretlen pozíció. A Leuze bekapcsolás után legfeljebb 300 ms múlva ad értéket, a megadott pontosságot 10 perc üzem után éri el; a Kübler ismétlési pontossága 30 perc bemelegedés után érvényes. A firmware a tápfelfutás óta eltelt időt figyeli, és ennél korábbi menetet „bemelegedés alatt” jelzéssel rögzít. A Sanguino beolvassa K1 segédérintkezőjének állapotát, a naplót, a szenzorok frissességét és a kalibráció azonosítóját. HOME közben irányonkénti lépés- és időkorlát, majd lassú ismételt ráállás szükséges. Új SCAN csak ismert nullponttal, engedélyezett kezelővel és elegendő naplóhellyel indulhat.
2. **Mozgás.** Timer1 állítja elő az impulzusokat. A számláló az átadott STEP-éleket számolja; gyorsítás, lassítás és irányváltás közben is kötelező a meghajtó DIR-beállási ideje. Mozgás közben is folyamatosan fogadni kell a két soros port adatait. A pozíció nyílt hurkú: beragadás vagy elvesztett lépés külön útadó nélkül rejtve maradhat. Véghelyzeti eltérésnél a menet minősítése hibás.
3. **Megállás és mintavétel.** A célpozíció elérésekor rögzítsd az utolsó STEP idejét. A mechanikán bemért nyugalmi idő után fogadj új teljes lézer-bájtpárt, és ugyanabban a mérési ablakban olvasd az ADC0 és ADC1 csatornát. A lézer saját válaszideje legfeljebb 20 ms, az IS40 90%-os beállása 0,1 s. Első próbára 300 ms nyugalmi idő, majd legfeljebb 50 ms közös mintaablak javasolt; vibrációval és billentési próbával igazolandó. Korábbi szűrt értéket vagy állás előtti fél bájtpárt ne vegyél át. Tárold az adat korát, a minták közti időeltérést és a hibajelzőket.
4. **Mérési rekord.** Minden tervezett helyhez egy sorszám tartozik, az érvénytelen méréshez is. Mezők: menetazonosító, sorszám, monotonikus idő a menet elejétől, lépésszámláló, számított hely, nyers lézerkód, ADC X/Y, mm-ben mért lézertáv, X/Y dőlés, kalibrációverzió, állapot és CRC. A fogasszíjas hajtás lépés/mm értékét a végleges mikrolépés-beállítás mellett, ismert hosszúságú elmozduláson kell bemérni. A magassági profilhoz a lézer irányát és eltolását a sínhez képest kalibrálni kell. A dőlés két komponenséből adódó geometriai korrekció képletét, a sínkorrekciós táblázatot és a megfordításos nullpont-kalibrációt a [firmware-specifikáció](firmware-specifikacio.md#profilszámítás-és-dőléskorrekció) adja; ismert dőlésű síkon és lépcsős próbatesten kell ellenőrizni.
5. **Mentés és továbbítás.** Először a helyi rekordot zárd le, utána küldd el a telefonra. Ha a telefon lassul, a már tárolt rekord várhat. A következő pozícióra csak lefoglalt szabad naplóhellyel induljon a kocsi. A szelvény akkor teljes, ha minden várt sorszámhoz ismert minőségű pont tartozik, a zárórekord beérkezett és a telefon a teljes tartományt tartósan elmentette. Az érvénytelen pontok számát a kezelő lássa.

## Villamos és időzítési ellenőrzés

| Határfelület | Megállapítás és tervezési döntés |
| --- | --- |
| Leuze → MAX3232 → UART1 | Külön 24 V-os szenzortáp és 5 V-os logika. A sárga M12/6 ér a J1/3-ra, a MAX3232 logikai vevőkimenete PD2/RXD1-re jut. 9600 baud, 8N1 mellett a vonali felső határ 960 bájt/s. A katalógus szerinti 200 mérés/s és két bájt/minta 400 bájt/s hasznos adat. A bejövő folyam mozgás közben is ürítendő. Hibás bájtsorrend, UART framing/overrun vagy időtúllépés után dobd el a fél párt; a következő szabályos pártól lehet újraszinkronizálni. |
| IS40 → ADC0/1 | X és Y külön 180 Ω-os eredő söntön, a C.1 panelen 1 kΩ után ADG7421F túl­feszültség-leválasztón és ADC-oldali szűrésen át a 4,096 V-os külső referenciájú ADC-re érkezik. Névleg 180–900 kód, nulla körül 540. A szakadás és tartományhiba kapjon külön hibajelzést; a küszöbökhöz a szenzor és a referencia tűrése szükséges. Az X és Y meredeksége és nullpontja külön tárolandó. Motorindításkor és tartóáramnál is mérni kell az AREF, a ferrittel szűrt AVCC és az analóg 0 V zaját. Az ADG7421F hibajelét (PC2) a firmware minden mintaablakban olvassa. [Kalibrálás](szenzorok.md) · [Kapcsolási rajz](../archiv/rev-b/kicad/kele-c1.kicad_sch) |
| UART0 ↔ HM-10 | PD1 → 1 kΩ/2 kΩ osztó → P1 U3, 3,3 V-os puffer → modul RX. TX és PIO1 → két 5 V-os VHCT125A csatorna → PD0 és PB3; kihúzott W05 mellett R41 és R42 rögzíti a nyugalmi szintet. Ellenőrizni kell a feszültségosztó legnagyobb kimenetét, valamint az eltérő tápbekapcsolási sorrend melletti visszatáplálást. A modul PIO1 állapota és egy alkalmazási életjel együtt figyelendő: a rádiókapcsolat aktív maradhat befagyott telefonnál is. ISP használható az UART0 felszabadítására; soros feltöltésnél a VHCT125A → RXD0 ágat (JP2) jumperrel le kell választani a programozó TX-ről. |
| STEP/DIR/ENA és hajtás | PD5/OC1A, PD6 és PD7 külön illesztőkön megy a meghajtóra. Az ENA polaritását, az optobemenetek áramát és időzítését igazolni kell. A meghajtó tartóárama és a nyugalmi várakozás befolyásolja az ADC zaját és a kocsi rezgését. Túláram vagy tiltás után a számolt pozíció elveszti érvényességét. |
| Táp és leállítás | F1 és K1 a hajtást, F2 a szenzorokat, F3 a logikát és a naplót táplálja. A K1 bontásakor a vezérlő működésben maradhat. A motoráram saját vezetőn tér vissza a RET0 csillagpontra. A söntök és a MAX3232 a W01 műszerági visszavezetéséhez csatlakoznak. A tényleges kábelhossz melletti földeltolást, túlfeszültséget és fékutat mérni kell. Az AVR brown-out és watchdog resetje mozgástiltott állapotba vezessen. |

**Ütemezés.** Az UART RX megszakítás csak adatot, időt és hibabitet tesz gyűrűpufferbe. Induló méret UART-onként 128 bájt. Lézervonalon 960 bájt/s mellett ez kb. 132 ms tartalék (127 használható bájt); a főciklus célja legfeljebb 10 ms-onkénti ürítés. Megszakításokat ennél sokkal rövidebb időre szabad tiltani: 9600 baud mellett egy bájt 1,04 ms. A timerkezelő, ADC és UART megszakítások futásidejét egyszerre aktív motorral kell mérni. I²C-tranzakció, BLE-küldés, várakozás és tároló-újrapróbálkozás csak határidős, megszakítható lépésekben történjen. AVR-en a többbájtos pozíció/idő pillanatképét rövid atomi másolással vedd át.

## A még nyugtázatlan pontok naplója

A C.1 U2 pozíciójában **MB85RC256V** szerepel, 32 KiB nem felejtő I²C FRAM, 5 V-on közvetlenül illeszkedik a vezérlőhöz. PC0/SCL = DIP 22, PC1/SDA = DIP 23. A0–A2 és WP = 0 V (7 bites cím 0x50). A memória mellett 100 nF, a két buszvezetékre egy-egy 4,7 kΩ felhúzó +5L-re. Rövid, dobozon belüli buszon 100 kHz-ről induljon; szkóppal ellenőrizendő a felfutás. [Gyártói adatlap](../elektronika/adatlapok/fujitsu-mb85rc256v.pdf)

- 512 bájt két váltott, generációszámos és CRC-vel védett fejlécnek; a többi **504 × 64 bájtos** rekesz. Egy rekeszhez egy verziózott, ellenőrzőösszeges rekord tartozik. Legalább egy helyet tarts fenn lezáráshoz. Például 3000 mm hossz és 10 mm mintaköz mellett a két végponttal 301 mérési rekord keletkezik. Finomabb osztásnál a telefon menet közben felszabadíthatja a már elmentett pontokat.
- Új rekordhoz előbb érvénytelenítsd a szabad rekesz régi lezárójelét, írd a tartalmat és CRC-t, majd utolsó műveletként a lezárójelet. Indításkor a fejlécek és a rekeszek ellenőrzésével álljon helyre a sorrend. Félbemaradt írás kimaradásként jelölendő. Az utolsó teljes rekordig a mérés visszaolvasható; a reset pillanatában még készülő pont újramérendő. Érvénytelen fejlécek esetén diagnosztika és mentés következzen automatikus törlés helyett.
- A telefon menetazonosító és sorszám szerint egyszer menti a pontot, majd a legmagasabb **hézagmentesen, tartósan mentett** sorszámot nyugtázza. Csak az adott menethez tartozó, ténylegesen elküldött tartomány nyugtája szabadíthat fel rekeszt. Elveszett nyugtánál ugyanazt a rekordot újra kell küldeni. A telefon újracsatlakozáskor megadja a legutolsó mentett sorszámot. Menetazonosító reset után sem használható újra.
- BLE-kerethez hossz, típus, menet/sorszám és CRC szükséges. A vevő újraépíti a darabolva érkező kereteket. A tervezési plafon 5 pont/s és pontonként legfeljebb 80 vonali bájt, azaz 400 bájt/s a 960 bájt/s UART0 határból. A tényleges BLE-sebességet és késleltetést a céltelefonnal kell megmérni. Legyen elsőbbsége a STOP-nak és az állapotnak a napló újrajátszásával szemben.
- Rádióvesztés, életjel lejárta vagy szabad hely hiánya esetén szabályozott megállás és szünet következik. A kezelő explicit parancsára, érvényes pozícióval folytatható; reset vagy mechanikai tiltás után ismételt HOME és új menetszakasz kell. Helyi STOP/túlfutás a hardveres védőkörben közvetlenül tilt. Tárolóhibánál nincs új pont vagy újabb lépéscél; a régi rekordokat meg kell őrizni.

## Pontossági keret

A két szenzor gyártói adatai együtt adják a hibakeretet. [Szenzoradatok és kalibrálás](szenzorok.md) · [Felülvizsgálat](../archiv/rev-b/felulvizsgalat.md) · [Firmware-specifikáció](firmware-specifikacio.md)

| Hibaforrás | Gyártói adat | Hatás a profilra |
| --- | --- | --- |
| Lézer, abszolút | ±1% 200 mm-ig, ±2% 200–400 mm között (6–90% reflexió) | 150 mm-en ±1,5 mm, 300 mm-en ±6 mm. Üzemi távolság 200 mm alatt, lépcsős próbatestes kalibrálás. |
| Lézer, ismételhetőség | ±0,25% 200 mm-ig | 150 mm-en ±0,4 mm |
| Dőlésmérő, abszolút | 0,5° | Gyári állandókkal 1 m-en ±8,7 mm; ezért tengelyenkénti saját nullpont és meredekség kötelező. |
| Dőlésmérő, ismétlés | 0,2% a tartományra, 30 perc bemelegedés után 0,1% (kb. 0,09°) | 1 m-en kb. 1,6 mm |
| Dőlésmérő, hődrift | 0,03°/K | 10 K-en 0,3°, 1 m-en 5,2 mm. Nullpont-ellenőrzés a menet elején és végén, hőmérséklet a menetnyitó rekordban. |
| Dőlésmérő, kereszt-érzékenység | 3% | Kalibrálás a beépítési helyzet közelében |
| ADC | 0,125°/kód (±45°-os szenzor) a 4,096 V-os U6 referenciával (0,1%); ±10°-os szenzornál 0,028°/kód | ±45°-nál egy kód 1 m-en 2,2 mm, 4 m-en 8,7 mm; a túlmintavétel és a menetátlag csökkenti. A +5L ingadozása nem hat. A ±10°-os változat ajánlott. |

A gerenda dőlése a teljes 4 m-es hosszon összegződik: a dőlésmérő hibája ezért nagyobb lehet, mint a lézeré. A dőlésmérő nullponthibája egyenesen a keresztesés hibája (0,5° = 0,87%), ezért a nullpontot megfordításos méréssel kell meghatározni, a sín egyenetlenségét pedig egyszeri sínkorrekciós táblázat veszi figyelembe. Mindkét szenzor bemelegedést igényel (Leuze 10 perc, Kübler 30 perc), és a lézer csak ≤ 10 kLux idegenfényig, −20…+50 °C között specifikált. A mérőfolt környékét napfény ellen árnyékolni kell.

## Integrációs átvétel

| Próba | Rögzítendő eredmény |
| --- | --- |
| Mechanika és helyi leállítás | Ellenőrzendő a szíjtárcsa, a visszatérő szíjág és a lánc teljes mozgástere, a belső konzolok rögzítése és alsó szabad magassága. S2 és S3 külön próbáján mérendő a K1 elejtése utáni teljes kifutás és a mechanikus ütközőig megmaradó tartalék, vízszintes és a legnagyobb várható dőlésű gerendán is (tartónyomaték nélkül a kocsi lejtőn elgurulhat). Kézi nyugtázáskor a kocsi állva marad. |
| Referencia | Az S5 ismételt lassú megközelítésének szórása és az ismert távolságon mért lépés/mm mindkét irányban. Az indításkor már nyitott HOME vagy szakadt ér ne adjon téves nullpontot. A rámpa S5-öt nyitva tartó hossza kisebb legyen, mint a `HOME_RELEASE_MAX`. |
| Egyidejű UART1 vétel, maximális tervezett STEP-frekvencia és BLE feltöltés | Logikai analizátoron a STEP és DIR teljesíti a meghajtó idejét; UART túlcsordulásszámláló 0; érvényes pont csak friss X/Y és lézer mellett. |
| BLE bontása, elnémuló alkalmazás, elveszett nyugta és többször küldött SCAN | A motor a bemért határidőn belül megáll, nincs második indítás; helyreállítás után a telefonon minden lezárt rekord pontosan egyszer szerepel. |
| FRAM megtöltése, I²C-vonal beragadása, táp megszakítása írás és nyugtázás közben | Nincs nyugtázatlan felülírás. Az ép rekordok sorszám és CRC szerint exportálhatók, a menet megszakítottnak látszik, reset után nincs automatikus mozgás. |
| Lézer kihúzása, hibás bájt beszúrása, egy ADC-ág bontása, K1 bontása | Elavult minta nem kaphat érvényes jelzést. A hibaforrás és a sorszám látható; a motor visszatérése csak az előírt helyreállítással lehetséges. |
| Napfény és hőmérséklet | Árnyékolt és árnyékolatlan mérőfolttal, napos időben a lézer érvénytelen mintáinak aránya; a dőlésmérő nullpontja a menet elején és végén, a hőmérséklettel együtt. |
| Dőléskalibráció | Kübler X tengely iránya és előjele (jobb vég emelésére nő), megfordításos nullpont ugyanazon a szelvényen, mérőhasábos lézerkalibráció, sík felület fölött felvett sínkorrekciós táblázat; mind a kalibrációverzióval együtt. |
| Ismert sík és lépcsős profil oda-vissza | Dokumentált hely-, magasság- és ismétlési hiba. A végleges pontossági cél, a géphez tartozó lépés/mm, a megengedett időeltérés, életjelhatár és fékút a próbán rögzítendő. |

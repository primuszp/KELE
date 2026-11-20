# KELE C.1 · Rendszerterv és mérési ciklus

Az egypaneles vezérlő az ezüst platform dobozában van. A két szenzorkábel a közös platformnyíláson érkezik. A motor, a meghajtó, a fő tápelosztás és a helyi hardveres leállítás a rögzített vázon marad. A hajlékony köteg a szenzor- és szabályozott logikai tápokat, a hajtás jelvezetékeit, valamint a végállások és K1 visszajelzéseit viszi. A mérőföld és a motor nagyáramú visszavezetése a táp csillagpontján találkozik.

A Sanguino ATmega1284P a központi vezérlő. A telefon a mérés paramétereit adja meg és a kész szelvényt tárolja. A pozíció, a mintavétel ideje és a ponthoz tartozó szenzorértékek összerendelése a kocsit mozgató vezérlő feladata. Az alábbi számok prototípus-tervezési értékek. [Bekötés és jelszintek](bekotes.md)

```mermaid
flowchart LR
  L[Leuze] -->|RS-232| M[MAX3232]
  M -->|UART1| S[Sanguino]
  I[Kübler X és Y] -->|két sönt és ADC| S
  S -->|Timer1 STEP, DIR, ENA| D[Meghajtó és motor]
  H[HOME és END] --> S
  K[Helyi STOP és túlfutás] -->|K1| D
  K -->|visszajelzés| S
  S <-->|I²C, pontnapló| F[32 KiB FRAM]
  S <-->|UART0, szintillesztők| B[HM-10]
  B <-->|parancs, pont, mentési nyugta| T[Telefon]
```


## A mérés ciklusa

1. **Indítás.** Reset után tiltott léptetés, ismeretlen pozíció. A Sanguino ellenőrzi a védőkört, a naplót, a szenzorok frissességét és a kalibráció azonosítóját. HOME közben irányonkénti lépés- és időkorlát, majd lassú ismételt ráállás szükséges. Új SCAN csak ismert nullponttal, engedélyezett kezelővel és elegendő naplóhellyel indulhat.
2. **Mozgás.** Timer1 állítja elő az impulzusokat. A számláló az átadott STEP-éleket számolja; gyorsítás, lassítás és irányváltás közben is kötelező a meghajtó DIR-beállási ideje. A CPU mindkét UART-ot kiszolgálja. A pozíció nyílt hurkú: beragadás vagy elvesztett lépés külön útadó nélkül rejtve maradhat. Véghelyzeti eltérésnél a menet minősítése hibás.
3. **Megállás és mintavétel.** A célpozíció elérésekor rögzítsd az utolsó STEP idejét. A mechanikán bemért nyugalmi idő után fogadj új teljes lézer-bájtpárt, és ugyanabban a mérési ablakban olvasd az ADC0 és ADC1 csatornát. A lézer saját válaszideje legfeljebb 20 ms, az IS40 90%-os beállása 0,1 s. Első próbára 300 ms nyugalmi idő, majd legfeljebb 50 ms közös mintaablak javasolt; vibrációval és billentési próbával igazolandó. Korábbi szűrt értéket vagy állás előtti fél bájtpárt ne vegyél át. Tárold az adat korát, a minták közti időeltérést és a hibajelzőket.
4. **Mérési rekord.** Minden tervezett helyhez egy sorszám tartozik, az érvénytelen méréshez is. Mezők: menetazonosító, sorszám, monotonikus idő a menet elejétől, lépésszámláló, számított hely, nyers lézerkód, ADC X/Y, mm-ben mért lézertáv, X/Y dőlés, kalibrációverzió, állapot és CRC. A mm-ben megadott helyhez az orsó előtolása bemérendő. A magassági profilhoz a lézer irányát és eltolását a sínhez képest kalibrálni kell. A dőlés két komponenséből adódó geometriai korrekció ismert próbatesten ellenőrizhető.
5. **Mentés és továbbítás.** Először a helyi rekordot zárd le, utána küldd el a telefonra. Ha a telefon lassul, a már tárolt rekord várhat. A következő pozícióra csak lefoglalt szabad naplóhellyel induljon a kocsi. A szelvény akkor teljes, ha minden várt sorszámhoz ismert minőségű pont tartozik, a zárórekord beérkezett és a telefon a teljes tartományt tartósan elmentette. Az érvénytelen pontok számát a kezelő lássa.

## Villamos és időzítési ellenőrzés

| Határfelület | Megállapítás és tervezési döntés |
| --- | --- |
| Leuze → MAX3232 → UART1 | Külön 24 V-os szenzortáp és 5 V-os logika. A sárga M12/6 ér a J1/3-ra, a MAX3232 logikai vevőkimenete PD2/RXD1-re jut. 9600 baud, 8N1 mellett a vonali felső határ 960 bájt/s. A katalógus szerinti 200 mérés/s és két bájt/minta 400 bájt/s hasznos adat. A bejövő folyam mozgás közben is ürítendő. Hibás bájtsorrend, UART framing/overrun vagy időtúllépés után dobd el a fél párt; a következő szabályos pártól lehet újraszinkronizálni. |
| IS40 → ADC0/1 | X és Y külön 180 Ω-os eredő söntön, a C.1 panelen 1 kΩ után ADG7421F túl­feszültség-leválasztón és ADC-oldali szűrésen át az 5 V referenciájú ADC-re érkezik. Névleg 147–737 kód, nulla körül 442. A szakadás és tartományhiba kapjon külön hibajelzést; a küszöbökhöz a szenzor és a referencia tűrése szükséges. Az X és Y meredeksége és nullpontja külön tárolandó. Motorindításkor és tartóáramnál is mérni kell az AVCC és az analóg 0 V zaját. [Kalibrálás](szenzorok.md) · [Kapcsolási rajz](../elektronika/kicad/kele-c1.kicad_sch) |
| UART0 ↔ HM-10 | PD1 → 1 kΩ/2 kΩ osztó → 3,3 V RX. TX és PIO1 → két 5 V-os HCT125 csatorna → PD0 és PB3. Ellenőrizni kell a feszültségosztó legnagyobb kimenetét, valamint az eltérő tápbekapcsolási sorrend melletti visszatáplálást. A modul PIO1 állapota és egy alkalmazási életjel együtt figyelendő: a rádiókapcsolat aktív maradhat befagyott telefonnál is. ISP használható az UART0 felszabadítására; soros feltöltésnél a HCT125 → RXD0 ágat jumperrel le kell választani a programozó TX-ről. |
| STEP/DIR/ENA és hajtás | PD5/OC1A, PD6 és PD7 külön illesztőkön megy a meghajtóra. Az ENA polaritását, az optobemenetek áramát és időzítését igazolni kell. A meghajtó tartóárama és a nyugalmi várakozás befolyásolja az ADC zaját és a kocsi rezgését. Túláram vagy tiltás után a számolt pozíció elveszti érvényességét. |
| Táp és leállítás | F1 és K1 a hajtást, F2 a szenzorokat, F3 a logikát és a naplót táplálja. A K1 bontásakor a vezérlő működésben maradhat. A motoráram visszavezetése közvetlenül a táp csillagpontjára fusson; ne folyjék a söntök vagy a MAX3232 jelföldjén. A tényleges kábelhossz melletti földeltolást, túlfeszültséget és fékutat mérni kell. Az AVR brown-out és watchdog resetje mozgástiltott állapotba vezessen. |

**Ütemezés.** Az UART RX megszakítás csak adatot, időt és hibabitet tesz gyűrűpufferbe. Induló méret UART-onként 128 bájt. Lézervonalon 960 bájt/s mellett ez kb. 132 ms tartalék (127 használható bájt); a főciklus célja legfeljebb 10 ms-onkénti ürítés. Megszakításokat ennél sokkal rövidebb időre szabad tiltani: 9600 baud mellett egy bájt 1,04 ms. A timerkezelő, ADC és UART megszakítások futásidejét egyszerre aktív motorral kell mérni. I²C-tranzakció, BLE-küldés, várakozás és tároló-újrapróbálkozás csak határidős, megszakítható lépésekben történjen. AVR-en a többbájtos pozíció/idő pillanatképét rövid atomi másolással vedd át.

## A még nyugtázatlan pontok naplója

Tervezett alkatrész az **MB85RC256V**, 32 KiB nem felejtő I²C FRAM, 5 V-on közvetlenül illeszkedik a vezérlőhöz. PC0/SCL = DIP 22, PC1/SDA = DIP 23. A0–A2 és WP = 0 V (7 bites cím 0x50). A memória mellett 100 nF, a két buszvezetékre egy-egy 4,7 kΩ felhúzó +5L-re. Rövid, dobozon belüli buszon 100 kHz-ről induljon; szkóppal ellenőrizendő a felfutás. [Gyártói adatlap](../elektronika/adatlapok/mb85rc256v.pdf)

- 512 bájt két váltott, generációszámos és CRC-vel védett fejlécnek; a többi **504 × 64 bájtos** rekesz. Egy rekeszhez egy verziózott, ellenőrzőösszeges rekord tartozik. Legalább egy helyet tarts fenn lezáráshoz. Például 3000 mm hossz és 10 mm mintaköz mellett a két végponttal 301 mérési rekord keletkezik. Finomabb osztásnál a telefon menet közben felszabadíthatja a már elmentett pontokat.
- Új rekordhoz előbb érvénytelenítsd a szabad rekesz régi lezárójelét, írd a tartalmat és CRC-t, majd utolsó műveletként a lezárójelet. Indításkor a fejlécek és a rekeszek ellenőrzésével álljon helyre a sorrend. Félbemaradt írás kimaradásként jelölendő. Az utolsó teljes rekordig a mérés visszaolvasható; a reset pillanatában még készülő pont újramérendő. Érvénytelen fejlécek esetén diagnosztika és mentés következzen automatikus törlés helyett.
- A telefon menetazonosító és sorszám szerint egyszer menti a pontot, majd a legmagasabb **hézagmentesen, tartósan mentett** sorszámot nyugtázza. Csak az adott menethez tartozó, ténylegesen elküldött tartomány nyugtája szabadíthat fel rekeszt. Elveszett nyugtánál ugyanazt a rekordot újra kell küldeni. A telefon újracsatlakozáskor megadja a legutolsó mentett sorszámot. Menetazonosító reset után sem használható újra.
- BLE-kerethez hossz, típus, menet/sorszám és CRC szükséges. A vevő újraépíti a darabolva érkező kereteket. A tervezési plafon 5 pont/s és pontonként legfeljebb 80 vonali bájt, azaz 400 bájt/s a 960 bájt/s UART0 határból. A tényleges BLE-sebességet és késleltetést a céltelefonnal kell megmérni. Legyen elsőbbsége a STOP-nak és az állapotnak a napló újrajátszásával szemben.
- Rádióvesztés, életjel lejárta vagy szabad hely hiánya esetén szabályozott megállás és szünet következik. A kezelő explicit parancsára, érvényes pozícióval folytatható; reset vagy mechanikai tiltás után ismételt HOME és új menetszakasz kell. Helyi STOP/túlfutás a hardveres védőkörben közvetlenül tilt. Tárolóhibánál nincs új pont vagy újabb lépéscél; a régi rekordokat meg kell őrizni.

## Integrációs átvétel

| Próba | Rögzítendő eredmény |
| --- | --- |
| Egyidejű UART1 vétel, maximális tervezett STEP-frekvencia és BLE feltöltés | Logikai analizátoron a STEP és DIR teljesíti a meghajtó idejét; UART túlcsordulásszámláló 0; érvényes pont csak friss X/Y és lézer mellett. |
| BLE bontása, elnémuló alkalmazás, elveszett nyugta és többször küldött SCAN | A motor a bemért határidőn belül megáll, nincs második indítás; helyreállítás után a telefonon minden lezárt rekord pontosan egyszer szerepel. |
| FRAM megtöltése, I²C-vonal beragadása, táp megszakítása írás és nyugtázás közben | Nincs nyugtázatlan felülírás. Az ép rekordok sorszám és CRC szerint exportálhatók, a menet megszakítottnak látszik, reset után nincs automatikus mozgás. |
| Lézer kihúzása, hibás bájt beszúrása, egy ADC-ág bontása, K1 bontása | Elavult minta nem kaphat érvényes jelzést. A hibaforrás és a sorszám látható; a motor visszatérése csak az előírt helyreállítással lehetséges. |
| Ismert sík és lépcsős profil oda-vissza | Dokumentált hely-, magasság- és ismétlési hiba. A végleges pontossági cél, a géphez tartozó lépés/mm, a megengedett időeltérés, életjelhatár és fékút a próbán rögzítendő. |

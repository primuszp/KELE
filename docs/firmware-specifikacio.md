# KELE rev C · Firmware-specifikáció (1. változat)

Ez a leírás a [rendszerterv](rendszerterv.md) mérési ciklusát és naplóját bájtpontos, közvetlenül implementálható formára hozza. A kezdeti számértékek próbaértékek; a gépen mért értékekkel kell felülírni őket, és a kalibrációs verzióval együtt tárolni. [Kapcsolási rajz](../elektronika/rev-c/kele-c.pdf)

## Környezet és biztosítékbitek

ATmega1284P-PU, 16 MHz kerámiarezonátor (Murata CSTLS16M0X53), 5 V. Fordítás avr-gcc-vel (PlatformIO `ATmega1284P`, vagy Arduino + MightyCore), feltöltés a J9 ISP-n, bootloader nélkül. Első alkalommal lassú ISP-órajellel olvasd ki és mentsd el a gyári értékeket.

| Bájt | Érték | Jelentés (az adatlap 10-6. és 28-5…28-8. táblázata alapján) |
| --- | --- | --- |
| lfuse | `0xE6` | Full swing oszcillátor, kerámiarezonátor, BOD mellett 1K CK indulás (CKSEL = 0110, SUT = 10), nincs ÷8, nincs CLKO. Zajos környezetbe a full swing mód ajánlott. |
| hfuse | `0xD1` | JTAG tiltva (kötelező, mert a JTAG lábain a PC2 a dőlésmérő hibajele, a PC3 és a PC4 a két Hall-végállás), SPI-programozás engedve, EESAVE: a kalibráció chip erase után is megmarad, nincs bootreset. |
| efuse | `0xFC` | BOD 4,3 V (4,1–4,5 V). Az avrdude egyes változatai `0x04`-ként írják vissza. |

A watchdog a firmware-ből indul 250 ms-mal, rendszer-reset üzemmódban. Minden reset után, a forrástól (`MCUSR`: POR, BOR, WDT, külső) függetlenül a gép mozgástiltott állapotban és ismeretlen pozícióval indul. A reset oka eseményrekordba kerül.

## Lábkiosztás és perifériák

| Láb | Jel | Beállítás |
| --- | --- | --- |
| PD5 / OC1A (19) | STEP | Kimenet, alap 0. Timer1 CTC, OC1A toggle; f = 16 MHz / (2 · 8 · (OCR1A + 1)). A lépések számát a `TIMER1_COMPA` megszakítás számolja, élenként fél lépés. |
| PD6 (20) | DIR | Kimenet. Irányváltás csak álló STEP mellett, utána legalább 5 µs (meghajtón igazolandó) az első élig. |
| PD7 (21) | ENA | Kimenet. A polaritás `ENA_ACTIVE_LEVEL` fordítási állandó, a meghajtón mérendő. |
| PB4 (5) | HOME | Bemenet, belső felhúzó nélkül (a 2,2 kΩ külső felhúzó a 4,7 kΩ soros ellenállás előtt van). Magas = érintkező nyitva (HOME-on vagy szakadt ér). Hardveres RC (≈ 47 µs) mellett 3 ms szoftveres szűrés. |
| PB2 (3) | K1_OK | Bemenet, belső felhúzó nélkül. Alacsony = K1 behúzott. 3 ms szűrés. Magas szint mozgás közben: azonnali STEP-leállítás és hiba. |
| PB1 (2) | END | Tartalék bemenet (J8/3), belső felhúzó nélkül (R16 10 kΩ a panelen). |
| PB3 (4) | CONNECTED | A BLE-modul STATE jele az U3-on át, magas = kapcsolat. HM-10-nél `AT+PIO11` kell hozzá; a tényleges modulon mérendő. |
| PC2 (24) | TILT_FAULT_N | Bemenet, belső felhúzó nélkül (R29 10 kΩ a panelen). Alacsony = az U7 komparátor szerint legalább az egyik dőlésmérő-csatorna túlvezérelt (névlegesen 21,85 mA felett), a mintavételi ablak érvénytelen. Szakadást nem jelez. |
| PC3 (25) | HALL_L | Bemenet, belső felhúzó nélkül (R43 10 kΩ a panelen). Alacsony = a bal Hall a mágnes felett. Élre retesz, lásd lent. |
| PC4 (26) | HALL_R | Mint fent, R44, jobb oldal. |
| PB0 (1), PD4 (18), PC5–PC7 (27–29), PA2–PA7 (38–33) | — | Szabad. Kimenetként alacsony szintre állítandó. |
| PA0 / ADC0 (40) | ADC_X | ADC, `DIDR0` digitális bemenet tiltva. Referencia: **csak külső AREF (`REFS1:0 = 00`)**, mert az AREF-en az U6 4,096 V-os referencia van; AVCC vagy belső referencia választása rövidre zárná. Az `ADMUX` írása előtt ellenőrzött állandót használj. |
| PA1 / ADC1 (39) | ADC_Y | Mint fent. |
| PD2/PD3 | UART1 | Leuze, 9600 8N1, csak vétel szükséges. |
| PD0/PD1 | UART0 | BLE-modul (MOD3), 9600 8N1. RXD0 belső felhúzó. |
| PC0/PC1 | I²C | 100 kHz (TWBR = 72), FRAM 0x50. |
| — | Timer0 | 1 ms-os időalap (`millis`), 32 bites, atomi olvasással. |
| — | Timer2 | Gyorsítási profil frissítése 1 kHz-en (OCR1A újraszámítása). |

A megszakítások teendője: UART RX → bájt + 1 ms-os időbélyeg + FE/DOR bit a 128 bájtos gyűrűbe; Timer1 → lépésszámláló és céllépés-figyelés (célnál OC1A leválasztása); Timer0 → időalap. Minden más a főciklusban fut, legfeljebb 10 ms-os ciklusidővel; ennek legnagyobb értéke diagnosztikai számlálóba kerül.

## Állapotgép

| Állapot | Belépés | Megengedett kilépés |
| --- | --- | --- |
| `BOOT` | Reset | Napló helyreállítása, szenzorok frissessége (Leuze ≥ 300 ms indulás után), bemelegedési időzítők indítása (Leuze 10 perc, Kübler 30 perc, a szenzortáp felfutásától) → `SAFE` |
| `SAFE` | Nincs érvényes referencia | `HOME` parancs, ha K1_OK aktív és van életjel → `HOMING` |
| `HOMING` | Lásd lent | Siker → `READY`; idő- vagy lépéskorlát, szakadás → `FAULT` |
| `READY` | Ismert nullpont | `SETUP` + `START`, ha van ≥ 2 szabad rekesz → `MOVE` |
| `MOVE` | Lépéscél kiadva | Cél elérve → `SETTLE`; STOP, életjelvesztés → `PAUSE`; K1 bont → `FAULT` |
| `SETTLE` | Utolsó STEP ideje rögzítve | `T_SETTLE` letelt → `SAMPLE` |
| `SAMPLE` | Mintaablak | Rekord lezárva → következő pont `MOVE`, vagy zárórekord → `DONE` |
| `PAUSE` | Szabályozott megállás | `RESUME` érvényes pozícióval → `MOVE`; `ABORT` → `READY` |
| `DONE` | Zárórekord kész | Nyugta után → `READY` |
| `FAULT` | Bármely hiba | Csak `CLEAR` parancs, K1_OK helyreállása után → `SAFE` (pozíció érvénytelen, új HOME kell) |

A K1 bontása, a túlfutás és a vészleállító a hardveres védőkörben tilt; a firmware ezt csak észleli és naplózza.

### Hall-végállások

A két Hall-kapcsoló nem biztonsági funkció, csak lágy végállás: a gépet mindig az S2/S3 → SR1 → K1 lánc állítja le. A Hall a túlfutáskapcsoló előtt 13–14 mm-rel kapcsol. A kimenet csak addig alacsony, amíg az érzékelő a mágnes felett van, ezért a firmware a lefutó élt irány szerint reteszeli:

- Balra haladva a HALL_L lefutó éle, jobbra haladva a HALL_R lefutó éle beállítja az adott oldal reteszét, és azonnali lassítást, majd megállást kér. Megállás után csak az ellenkező irányú mozgás engedélyezett.
- A retesz akkor törlődik, amikor a kocsi ellenkező irányban áthalad a mágnesen (felfutó él), vagy új HOME után.
- Ha mozgás közben a K1_OK megszűnik, a retesztől függetlenül `FAULT` jön.
- Induláskor alacsony Hall-szint esetén az oldal reteszelt állapotban indul.

## Referenciafelvétel (HOME)

A HOME nyitóérintkező: nyitott érintkező és szakadt ér egyformán magas szintet ad. Balra haladva sorban az S5 (HOME), a bal Hall és az S2 kapcsol. Az S5 teljes benyomása és a Hall között csak 13 mm van, ezért a HOME-keresésben a bal Hall lefutó éle `FAULT: HOME_OVERRUN`: a gyors közelítés túl gyors. Az S5 és az S2 görgője 42 mm-re van egymástól, ezért a gyors közelítés sebessége csak akkora lehet, amelynél a teljes megállási út a kapcsolási úttal és tartalékkal együtt jóval 42 mm alatt marad.

1. Ha induláskor a HOME magas, a kocsi lassan jobbra indul, legfeljebb `HOME_RELEASE_MAX` = 60 mm-t. Ennek nagyobbnak kell lennie annál a hossznál, amelyen a kocsi rámpája az S5-öt nyitva tartja (a bal ütközőtől mérve), különben a bal szélen álló kocsi téves hibát kap; a gépen mérendő és szükség szerint növelendő. Ha a jel nem vált alacsonyra, `FAULT: HOME_OPEN` (szakadás vagy beragadt rámpa).
2. Gyors közelítés balra `V_HOME_FAST` sebességgel, lépéskorlát: gerendahossz + 100 mm. Magas élnél lassítás és megállás.
3. Elhagyás jobbra, amíg a jel alacsony nem lesz, plusz 3 mm.
4. Lassú közelítés `V_HOME_SLOW` sebességgel; az él pillanatában a lépésszámláló értéke lesz a nullpont.
5. A 3–4. lépés még kétszer. Ha a három él szórása nagyobb, mint `HOME_REPEAT_TOL` (kezdetben 0,2 mm), `FAULT: HOME_SPREAD`.
6. A kocsi `HOME_OFFSET` távolságra jobbra áll, a pozíció érvényes.

## Mintavétel egy ponton

1. A célnál rögzítsd az utolsó STEP idejét (`t_stop`). Várj `T_SETTLE` = 300 ms-ot.
2. Ürítsd az UART1 gyűrűt; ettől kezdve csak teljes, szabályos lézer-bájtpár számít: első bájt 0. bitje 0, másodiké 1, köztük legfeljebb 3 ms, FE/DOR nélkül. Nyers érték: `raw = (b0 >> 1) | ((b1 >> 1) << 7)`, egység 0,1 mm. Érvényes, ha 200 ≤ raw ≤ 4000. Ennél nagyobb (pl. 16383) „nincs jel”.
3. Ugyanabban az ablakban 2 × 128 ADC-konverzió felváltva X és Y csatornán (ADC-órajel 125 kHz, ≈ 9,6 kS/s, ≈ 27 ms), minden csatornaváltás után az első konverzió eldobva. Ezután 16 konverzió a belső 1,1 V-os sávrés-csatornán (`MUX = 11110`, a referencia továbbra is a külső AREF) az AREF hihetőségének ellenőrzésére.
4. Lézer: a 27 ms alatt beérkezett érvényes értékek mediánja (5 ms-onként frissül, kb. 5 érték). Legalább 3 érvényes érték kell.
5. A teljes ablak legfeljebb `T_WINDOW` = 50 ms; a lézer és az ADC középidejének eltérése a rekordba kerül.

**ADC-számítás.** `U = code · 4,096 V / 1024`, azaz `code = 250 · U` (U voltban). A dőlés tengelyenként `szög = k · (code − code_0)`, a névleges `k = 2 · TILT_RANGE_DEG / 720` °/kód és `code_0 = 540`; a beépített ±45°-os változatnál `k = 0,125°/kód`, a javasolt ±10°-osnál `k = 0,02778°/kód`. A kalibrált `k` és `code_0` tengelyenként az EEPROM-ban van. A sávrés-csatorna névleges kódja 1,1 V-nál kb. 275; ha a hosszabb idejű átlag ettől a gyári sávrés-tűrésen túl tér el, vagy hirtelen változik, az AREF hibás (`AREF_FAULT`).

**Érvényesség.** Áramtartomány 3,6–21 mA (≈ 162–945 kód), a PC2-n olvasott `TILT_FAULT_N` a teljes ablakban magas, és nincs `AREF_FAULT`. Ha bármelyik feltétel nem teljesül, a pont rekordot kap, de érvénytelen jelzéssel.

## Profilszámítás és dőléskorrekció

A kocsi pontonként nyers adatot és tengelyenként kalibrált szöget naplóz. A profilt a kiértékelő (telefon vagy utófeldolgozás) a teljes menet rekordjaiból számítja, mert a gerenda dőléséhez a menet összes pontja kell.

**Jelölések és előjelek.** `s` a kocsi helye a HOME-tól a gerenda mentén, jobbra pozitív (a rekord 20. bájtja). `d` a kalibrált lézertáv (`d = LASER_D0 + LASER_K · raw · 0,1 mm`), a sínre merőlegesen lefelé mérve. `α` az X tengely szöge: a gerenda hossztengelyének dőlése, pozitív, ha a jobb vég magasabb. `β` az Y tengely szöge: a kocsi billenése a gerenda tengelye körül. A Kübler X tengelyét a gerendával párhuzamosan kell rögzíteni; ha a beépítés ettől eltér, a firmware `TILT_AXIS_SWAP` és `TILT_X_SIGN`/`TILT_Y_SIGN` állandóval igazítja, és ezt a próba rögzíti (jobb vég emelésére X növekedjen).

**Merev gerenda modell.** A menet dőlése az érvényes pontok X szögének átlaga, `ᾱ = átlag(α_i)`; a β-t pontonként használjuk. Az i. pont vízszintes helye és magassága a HOME-pont sínmagasságához képest:

```
x_i = s_i · cos ᾱ + d_i · sin ᾱ
z_i = s_i · sin ᾱ − d_i · cos ᾱ · cos β_i + Δh_sín(s_i)
```

A `d · sin ᾱ` tag nem hanyagolható el: 2°-os dőlésnél és 200 mm-es lézertávnál a pont 7 mm-rel kerül oldalra. A helyenkénti lejtések összegzése (integrálás) helyett az átlag a szenzorzajt √N arányban csökkenti, és nem halmozza fel a gerenda hosszán. Az `α_i − ᾱ` szórása minőségjelző: ha meghaladja a `TILT_SPREAD_MAX` értéket, a gerenda csavarodott, rezgett vagy nem merev, és a menet gyanús.

**Sínkorrekciós táblázat (`Δh_sín`).** A sín egyenetlenségét és a gerenda belógását egyszer, a mérési alátámasztással azonos módon felfektetett gerendán kell felvenni, szintezőműszerrel ellenőrzött sík felület (padló, mérőlap) fölött, 10 mm-es lépésközzel. Az ott számított `z` profilra illesztett egyenes maradéka lesz a `Δh_sín(s)`; a felület síkfekvési hibáját le kell vonni. A táblázat a kalibrációverzióhoz tartozik, és a kiértékelőben tárolódik.

**Dőlésnullpont megfordítással.** A Kübler 0,5°-os abszolút hibája egyenesen a keresztesés hibája (0,5° = 0,87%). Ezért a nullpontot gerendahelyzetben kell meghatározni: ugyanazt a megjelölt szelvényt ugyanazon alátámasztási pontokon kétszer kell megmérni, másodszor a gerendát 180°-kal megfordítva. A valós dőlés előjelet vált, a nullponthiba nem, így a nullpont-korrekció `e = (ᾱ₁ + ᾱ₂) / 2`. Egyenértékű megoldás a gerendára tett, legalább 0,02 mm/m pontosságú precíziós vízmérték melletti vízszintes leolvasás. A meredekséget ismert dőlésű (pl. mérőhasábokkal emelt végű) gerendán kell ellenőrizni.

**Lézer-kalibráció.** A `LASER_D0` (a lézer nullpontja a sínhez képest) és a `LASER_K` (skálatényező) ismert magasságú mérőhasábokon, a használt üzemi távolság két végén mért értékekből számolható. Az üzemi távolság 200 mm alatt maradjon (a Leuze abszolút hibája ott ±1%).

**Ellenőrzés.** A teljes láncot ismert dőlésű síkon és lépcsős próbatesten, oda-vissza menettel kell igazolni. A keresztesés és a lépcsőmagasság eltérése a kalibrációs jegyzőkönyvbe kerül.

## FRAM-napló, bájtkiosztás

| Cím | Tartalom |
| --- | --- |
| 0x0000–0x00FF | A fejléc, 1. példány |
| 0x0100–0x01FF | A fejléc, 2. példány |
| 0x0200 + 64 · n | n. rekesz, n = 0…503 |

**Fejléc** (mindkét példányban, a nagyobb érvényes generáció a mérvadó): `magic` u32 = `"KELE"`, `layout` u16 = 1, `generation` u32, `next_run_id` u32 (minden új menetnél nő, resetkor sem csökken), `head`/`tail` u16 rekeszindex, `acked_run` u32, `acked_seq` u16, `cal_version` u16, tartalék, utolsó 4 bájt CRC-32. Írás mindig a régebbi példányba, növelt generációval.

**Rekord** (64 bájt, kis végű bájtsorrend):

| Eltolás | Típus | Mező |
| ---: | --- | --- |
| 0 | u8 | Lezárójel: `0xA5` érvényes, `0x00` írás alatt. Utolsóként írandó. |
| 1 | u8 | Rekordverzió (1) |
| 2 | u8 | Típus: 1 mérés, 2 menetnyitó, 3 zárórekord, 4 esemény |
| 3 | u8 | Állapotbitek: 0 lézer érvényes, 1 X érvényes, 2 Y érvényes, 3 pozíció érvényes, 4 ismételt mérés, 5 megszakított menet, 6 bemelegedés alatt (Leuze < 10 perc vagy Kübler < 30 perc), 7 dőlésmérő nullpont-ellenőrzés hiányzik |
| 4 | u32 | Menetazonosító |
| 8 | u16 | Sorszám a meneten belül |
| 10 | u16 | Tartalék |
| 12 | u32 | Idő a menet elejétől, ms |
| 16 | i32 | Lépésszámláló |
| 20 | i32 | Számított hely, µm |
| 24 | u16 | Nyers lézerkód (0,1 mm) |
| 26 | u16 | Lézerminta kora a rekord zárásakor, ms |
| 28 | u16 | ADC X átlag × 16 |
| 30 | u16 | ADC Y átlag × 16 |
| 32 | i16 | Lézer–ADC időeltérés, ms |
| 34 | u16 | Sávrés-kód átlaga × 16 (AREF-ellenőrzés) |
| 36 | i16 | X dőlés, 0,001° |
| 38 | i16 | Y dőlés, 0,001° |
| 40 | u16 | Lézertáv, 0,01 mm |
| 42 | u16 | Kalibrációverzió |
| 44 | u16 | Hibakód (eseményrekordnál az esemény kódja) |
| 46 | 14 B | Tartalék, 0 |
| 60 | u32 | CRC-32 (IEEE) az 1–59. bájtra |

Írás sorrendje: 0. bájt ← `0x00`, 1–63. bájt, visszaolvasás és CRC-ellenőrzés, majd 0. bájt ← `0xA5`. Indításkor a `head` utáni rekeszeket a lezárójel és a CRC alapján kell ellenőrizni; a `0x00` lezárójelű, nem üres rekesz félbemaradt írás, kimaradásként jelölendő.

## BLE-protokoll (HM-10 átlátszó UART)

Keret: `0xA5` | `len` (u8, a típus és a hasznos tartalom hossza) | `type` (u8) | hasznos tartalom | CRC-16/CCITT-FALSE a `len`-től a tartalom végéig. A vevő a `0xA5`-tól kezdve, CRC-hiba esetén egy bájttal továbblépve szinkronizál újra; a HM-10 a kereteket 20 bájtos darabokban továbbíthatja. Egy RECORD-keret 68 bájt (a rekord 1–63. bájtja), 9600 baudon ≈ 71 ms.

| Irány | Típus | Tartalom |
| --- | --- | --- |
| telefon → kocsi | `0x01 HELLO` | Protokollverzió, utolsó tartósan mentett (menet, sorszám) |
| | `0x02 HEARTBEAT` | u16 számláló, 250 ms-onként |
| | `0x03 SETUP` | Kezdőhely, véghely, lépésköz µm-ben (i32), sebesség mm/s (u16), környezeti hőmérséklet 0,1 °C-ban (i16, a kezelő vagy a telefon adja). A menetnyitó rekord tartalék mezőibe kerül. |
| | `0x04 HOME` · `0x05 START` · `0x07 RESUME` · `0x0B ABORT` · `0x0C CLEAR` | — |
| | `0x06 STOP` | — · mindig elsőbbségű, minden állapotban elfogadott |
| | `0x08 ACK` | Menet u32, legmagasabb hézagmentesen, tartósan mentett sorszám u16 |
| | `0x0A REPLAY` | Menet u32, sorszámtól u16 |
| kocsi → telefon | `0x81 STATUS` | Állapot, bitek, pozíció µm, szabad rekeszek, utolsó sorszám, hibakód · 2 Hz-en és változáskor |
| | `0x82 RECORD` | A rekord 1–63. bájtja |
| | `0x83 EVENT` | Eseménykód, idő |
| | `0x84 REJECT` | Elutasított parancs típusa, ok |

A küldési sorban `STATUS`, `EVENT` és `REJECT` megelőzi a `RECORD`-ot. Életjel-határ: 1,0 s (4 kimaradt `HEARTBEAT`), vagy a STATE alacsony szintje → `PAUSE`. Az `ACK` csak az adott menet már elküldött sorszámaira szabadíthat fel rekeszt. Ismételten küldött `START` vagy `SETUP` mozgó állapotban `REJECT`.

## Kezdeti paraméterek

| Név | Érték | Megjegyzés |
| --- | --- | --- |
| `T_SETTLE` | 300 ms | Rezgésméréssel csökkenthető |
| `T_WINDOW` | 50 ms | |
| `V_HOME_FAST`, `V_HOME_SLOW` | mérendő | A 42 mm-es S5–S2 távolságon belüli megállás feltétele |
| `HOME_REPEAT_TOL` | 0,2 mm | |
| `HOME_RELEASE_MAX` | 60 mm | Nagyobb legyen, mint a rámpa S5-öt nyitva tartó hossza |
| `TILT_RANGE_DEG` | 45 | A beépített 8.IS40.22121; ±10°-os szenzornál 10 |
| `TILT_AXIS_SWAP`, `TILT_X_SIGN`, `TILT_Y_SIGN` | 0, +1, +1 | Beépítési próbán rögzítendő |
| `TILT_SPREAD_MAX` | 0,3° | A pontonkénti X szög szórásának határa egy meneten belül |
| `LASER_D0`, `LASER_K` | 0 mm, 1,000 | Mérőhasábos kalibrációból |
| `STEPS_PER_MM` | mérendő | Végleges mikrolépés-beállítással, ismert hosszon |
| Életjel-határ | 1,0 s | |
| UART-gyűrű | 2 × 128 bájt | |

## Pontossági keret

A hibakeretet a [rendszerterv](rendszerterv.md#pontossági-keret) táblázata és a [szenzorleírás](szenzorok.md) adja. A firmwarét érintő következmények:

- Lézerkód csak 200–4000 között érvényes; a 10 perces bemelegedés előtti mérés a 6. állapotbitet kapja.
- A dőlésmérő gyári abszolút pontossága 0,5°, hődriftje 0,03°/K, ismétlési pontossága 30 perc után kb. 0,09°. Ezért tengelyenkénti nullpont és meredekség az EEPROM-ban, a kalibráció hőmérsékletével együtt; a menet elején és végén ugyanazon a referencián nullpont-ellenőrző mérés (eltérés a záró rekordba), hiánya esetén a 7. állapotbit.
- A szürke teach-ér véletlen 0 V-ra érése a szenzor nullpontját észrevétlenül átállítja; a menet eleji és végi nullpont-ellenőrzés ezt is felfedi.
- A ±45°-os dőlésmérőnél egy ADC-kód (0,125°) 1 m-en 2,2 mm, a 4 m-es gerenda végén 8,7 mm magasságot jelent. A 256 konverziós túlmintavétel és a menetátlag ezt csökkenti, de a szenzor saját felbontása (≤ 0,1°) határt szab. A ±10°-os változat (8.IS40.21121) 0,028°/kód lépéssel, 0,3° abszolút pontossággal és 0,01°/K hődrifttel ezt kb. négyszeresen javítja; a kapcsolás változatlan, csak a `TILT_RANGE_DEG` és a kalibráció változik.

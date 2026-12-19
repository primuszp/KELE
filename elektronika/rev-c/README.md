# KELE rev C.0 · Egypaneles mérőkocsi

[KiCad-projekt](kele-c.kicad_pro) · [Szerkeszthető kapcsolás](kele-c.kicad_sch) · [A2 rajz](kele-c.pdf) · [Alkatrészlista](alkatreszlista.md) ([CSV](alkatreszek.csv)) · [ERC](kele-c-erc.rpt)

[Huzalozott NYÁK](kele-c.kicad_pcb) · [Panel STEP](kele-c.step) · [Kocsi STEP](kele-kocsi-rev-c.step) · [Szerelési rajz 1:1](kele-rev-c-1-1.pdf) · [Beültetési koordináták](beultetes.csv) · [DRC](kele-c-drc.rpt) · [Adatlapok](../adatlapok/rev-c.md)

**A kétoldalas, 155 × 84 × 1,6 mm-es prototípust teljesen behuzaloztuk.** A 83 pozíció mindegyike felülről ültethető, alulról kézzel forrasztható. A fizikai illesztési próba és a villamos bemérés még hátravan. A rev B projekt az [archívumban](../../archiv/rev-b/) megmaradt. Az eredeti helypróbához képest felkerült az F5, F6, az R16 tartalékbemeneti felhúzó, az R30 visszacsatolás, valamint a J10 Hall-végállás csatlakozó az R43/R44 felhúzókkal. Az X és Y sönt jele a rajzon R1 és R3.

A 24 V-os W01 betápból védett szenzorág, 5 V-os vezérlőtáp és a rádióhoz illeszkedő tápellátás kell. A választott rádióhordozó is 5 V-ról működik. Megmarad a két UART, a két védett 4–20 mA-es csatorna, a nem felejtő napló, a hajtás és az érintkezők illesztése. A fedél levétele után J9 felülről elérhető. A referencia a rev B négy bakja és három kábelátvezetése.

![A beültetett panel a KiCad 3D nézetében](kele-c-3d.png)

## Kézi szerelés

1. Nyomtasd ki a [szerelési rajzot](kele-rev-c-1-1.pdf) 100%-on, laphoz igazítás nélkül. A PDF-et a [szerelesi_rajz.py](szerelesi_rajz.py) állítja elő a NYÁK-ból (`uv run szerelesi_rajz.py`), és ellenőrzi, hogy a panelkörvonal pontosan 155 × 84 mm. Mérd meg a 100 mm-es skálát. Az első oldal felülnézet, a második a függőleges tengely körül átfordított panel. A felső ábrákon a 262 alkatrészfurat látszik. Az alsó ábrákon a két rézréteg és az átvezetők is szerepelnek.
2. Próbáld be a foglalatot, a csatlakozókat és a modulokat. A forrasztást az alacsony elemekkel kezdd. Először a fekvő diódák, a ferrit, az F5/F6 és a foglalatok kerüljenek a helyükre. A hosszú sorok két átellenes lábát rögzítsd, ellenőrizd a felfekvést, utána forraszd végig a sort. Az U5 foglalat bevágása balra néz.
3. Következhetnek a kis kondenzátorok, IC-k, álló ellenállások, diódák és a terpesztett TO-92 tokok. D1–D4 csíkos vége az 1-es furathoz, a panel felé néz. Az Y1, D1 és D2 azonosítója a forrasztási oldalon van. A C20 és a C23 pozitív lába ellentétes irányba esik. Az R1 és R3 testét kb. 2,4 mm-rel emeld el a laptól, a lábtáv 30,48 mm. A hajlításnál fogd meg a lábat a test mellett.
4. A magas elemek, a tüskesorok és a modulok kerüljenek fel utoljára. MOD1 első lába jobbra (T1OUT), MOD2 első lába felül (VCC). A MOD3 helyére ZS-040 kerül: antenna balra, STATE (ST) alul az 1-es padon, EN felül szabadon. A 2–5. padon RXD, TXD, GND, VCC. A rádió fizikai sorrendjét a konkrét példányon ellenőrizd. A modell 3,2 mm magas szigetelő alátámasztással számol a MOD1 és MOD2 alatt, a MOD3-nál 3,1 mm-rel. A végleges támaszt a tényleges tüskesorhoz és foglalathoz igazítsd. A kocsi vibrációja miatt a modulok szabad végét külön rögzítsd. JP1 nyitott, JP2 átkötve.
5. **A panel alatt 3 mm a teljes névleges hely.** A forrasz és a láb együtt legfeljebb 2 mm-re nyúljon ki, így névleg 1 mm marad. Ellenőrizd a kilógást az U8 és az U5 foglalata alatt is. A modellben nyírás és forrasz nélkül 0,695 és 0,815 mm a rés. Ha az ép kötés megtartásával nem tartható a méret, módosítani kell a felfogatást. A négy eredeti bakra közvetlenül kerül a panel, M3-as csavarokkal és alátétekkel. A csavarhosszt a bak menetének mélysége alapján válaszd ki.

A csatlakozódugók, krimpérintkezők, tüskesorok, a JP2 átkötője, a szigetelő támaszok és a rögzítők külön szerelési tételek. Az [alkatrészjegyzék](alkatreszek.csv) a kapcsolási rajz pozícióit sorolja fel.

## Felépítés

Egy kétrétegű hordozón három előre szerelt modul (jelillesztő, memória és rádió), valamint a már ismert TRACO tápegység kap helyet. Az ATmega1284P-PU foglalatban marad. A furatszerelt alkatrészek és a modulok tüskesorai kézi pákával szerelhetők. A kis ellenállások és kapcsolódiódák többsége állítva fér el ebben a változatban. A visszahajlított lábakat rögzíteni, szükség szerint szigetelni kell. A mozgó kocsin a modulok szabad végéhez mechanikai megtámasztást tervezünk.

| Hely | Döntési javaslat | Névleges test, mm | Előzetesen becsült X × Y × Z, mm |
|---|---|---|---|
| MOD1 | [SparkFun BOB-11189](https://www.sparkfun.com/sparkfun-transceiver-breakout-max3232.html), MAX3232 a Leuze UART1-hez | 25,40 × 13,97 a [gyártói panelrajz](https://github.com/sparkfun/MAX3232_Breakout/blob/master/Hardware/SparkFun_MAX3232_Breakout.brd) alapján | 28 × 17 × 10 |
| MOD2 | [Adafruit 1895](https://www.adafruit.com/product/1895), I²C FRAM, 32 KiB, 5 V, 0x50 | 20,32 × 15,24 a [méretrajz](../adatlapok/adafruit-1895-fram.pdf#page=16) szerint, 90°-kal elfordítva | 18 × 22 × 11 |
| MOD3 | ZS-040 kék hordozó (HM-10 / BT05, BLE), a meglévő készletből, 5 V-os VCC, STATE kimenettel. Lábsorrend: STATE, RXD, TXD, GND, VCC, EN | tipikusan 37,3 × 15,5, antenna balra; a példányon mérendő | 46 × 19 × 15 |
| U8 | [TRACO TSR 1-2450](../adatlapok/traco-tsr1.pdf), 5 V / 1 A | 11,7 × 7,5 × 10,1 | 14 × 10 × 13 |
| U5 | ATmega1284P-PU és ASSMANN A 40-LC-TT | 2 × 20 tű, 2,54-es osztás, 15,24-es sortáv | 54 × 20 × 11 |
| R1, R3 | [Vishay ALSR05180R0FE12](../adatlapok/vishay-alsr.pdf#page=2) tengelyenként egy, fekvő | 22,23 × Ø7,92, mindkét méreten ±0,813 | darabonként 34 × 9,8 × 12 |

A méretkeretek a szerelési helyet becsülik, a Z a panel tetejétől értendő. A MOD1 és MOD2 alacsony, közvetlenül forrasztott tüskesorral számol. A MOD3 laposan fekszik a panel felett, derékszögű csatlakozással. A tűsor, rögzítők és az antenna környezete tényleges mintát igényel. A befoglaló méretekből nem következik az összes furat helye.

### Mi változik a rev B-hez képest?

- A külön P1, a két panelt összekötő W02 és W05, valamint a W06 rádiókábel elmarad. A J24 JST VH fogadja a W01-et. A W03, W04, W07 és W08 külső bekötése a [kábeljegyzék](../../docs/bekotes.md) szerint marad. A rev B elnevezéseiben a P1.J1 jelentette a betápot.
- A ZS-040 hordozó 5 V-os VCC-t kap (fedélzeti 3,3 V-os szabályzóval), így ezen a változaton nincs külön MCP1700 és +3V3 sín. Ez megszünteti a P1 problémás 1,27 mm-es TO-92 furatsorát. A rev B csupasz HM-10 rádiója erre az 5 V-ra közvetlenül nem köthető. R7/R8 és U3 helye megmaradt az UART-szintek illesztéséhez. Az RXD tényleges szintjét, az esetleges fedélzeti osztót és a ki- és bekapcsolási sorrendet ellenőrizni kell. Az R41 100 kΩ-on át a +5L-re húzza az U3 bemenetét. A rádió táp nélkül és kihúzva is ellenőrizendő.
- **A készletben kétféle ZS-040 van, csak a BLE-s (HM-10/BT05, CC2541 vagy klón) példány használható**, a zöld HC-05 klasszikus Bluetooth, iPhone-nal nem működik. BLE-kereséssel és AT-paranccsal azonosítsd. A STATE a HM-10 klónokon kapcsolatkor magas, bontva villoghat ([V303 kézikönyv](../adatlapok/jnhuamao-hm-10.pdf)). Beállítás és mérés kell a stabil alacsony és magas szinthez, valamint próba az alkalmazással. Maradjon az alkalmazási életjel. A klónpanelek hőmérséklet-tartománya nem dokumentált, a hideg indulást ki kell próbálni. Az antenna alatt mindkét réteg rézmentes. A hatótávot fémlap fölött, csukott dobozban is meg kell mérni.
- A régi MAX3232 [próbamodul](../../archiv/sanguino/lezer-rs232/README.md) újrahasználható, ha a soros szintek, a méretek és a tüskesor megfelelnek. A régi DE-9-es adapterhez külön lábnyom kellhet. A Leuze teach-vezetékénél a mai bekötés érvényes.

### Dőlésmérő és védelem

A [Kübler IS40](../adatlapok/kuebler-is40.pdf) két 4–20 mA-es csatornájához két 180 Ω-os, 1%-os, 5 W-os huzalellenállást javaslok a 18 darab 2512-es helyére. A névleges tartomány 0,72–3,60 V, a söntön üzemben legfeljebb 72 mW disszipálódik. A 4,096 V-os LM4040 referencia, az ADC0 és az ADC1 megmaradt. Mérés előtt csatornánként 4, 12 és 20 mA-es ellenőrzés kell.

**Söntvédelem.** A [Kübler adatlap](../adatlapok/kuebler-is40.pdf) szerint tengelyenként 200 Ω a legnagyobb terhelés. A [251-es F5/F6](../adatlapok/littelfuse-251.pdf) a söntök előtt van, ezért a biztosíték feszültségesése nem adódik hozzá az ADC jeléhez. Névlegesen 180 + 7 = 187 Ω terheli a kimenetet. A sönt +1%-os határán és 7 Ω-os hideg biztosítékkal 11,2 Ω marad a vezetékre, érintkezőkre és az ellenállás növekedésére. A 7 Ω tipikus érték. A teljes hurkot üzemi hőmérsékleten kell ellenőrizni.

Ha a jelvezetékre tévedésből 24 V kerül, a kezdeti becslés 24 / 187 ≈ 128 mA és 2,96 W a söntön. A 62 mA-es betét adatlapján 200%-nál legfeljebb 1 s a kioldási idő. A hidegáram alig haladja meg a 124 mA-t, és a betét melegedése csökkentheti az áramot. **Nincs garantált egy másodperces leoldás minden hibahelyzetben.** A két külön biztosíték csökkenti a tartós terhelés kockázatát. A részleges hiba, hőterhelés és az esetleges további áramkorlátozás vizsgálata szükséges. A jelág megszakadását a firmware a túl alacsony ADC-értékből érzékeli.

**Mérés és hibajel.** Az [LT1490AIN8](../adatlapok/adi-lt1490a.pdf) két követője 1 kΩ-on keresztül figyeli a söntöket. A normál jel a 4,096 V-os referencia alatt marad. A 44 V-os pozitív bemeneti tűrés az IC tulajdonsága. Az ADG7421F korábbi hardveres leválasztása ezzel megszűnik. Az R31/CA1 és R32/CA2 tagok időállandója 100 µs, a pólus kb. 1,59 kHz. A bemeneteken a tartományt, az ADC csatornaváltás utáni beállását, a zajt és a táp nélküli viselkedést külön kell mérni.

Az [LM2903P](../adatlapok/ti-lm2903.pdf) két negatív bemenetére a pufferelt jel fele kerül. Az R27/R28 osztó 11 kΩ és 10 kΩ, a közös pozitív visszacsatolás 1 MΩ, a PC2 felhúzása 10 kΩ. Bármely túlvezérelt csatorna alacsonyra húzza a közös TILT_FAULT_N jelet. A kapcsolási pont a puffer kimenetére vonatkoztatva:

| Eset | Névleges feszültség | Megfelelő áram | Osztók és táp részleges tűrésvizsgálata |
|---|---:|---:|---:|
| Hibára váltás, felhúzó 5 V-on | 3,932 V | 21,85 mA | 3,918–3,947 V |
| Visszatérés, kimenet 0,2 V-on | 3,883 V | 21,57 mA | 3,869–3,897 V |

A küszöb a LIMIT csomópont feszültségének kétszerese azonos osztóknál. Felső állapotban a visszacsatolási ág 1,01 MΩ a táp felől, alsóban 1 MΩ a lehúzott kimenetről. A táblázat a 0,1%-os referencia és osztók, az 1%-os R29 és R30, a 4,75–5,25 V-os feltételezett táp és a 0–0,4 V-os lehúzott kimenet szélsőértékeit használja. Az IC-k ofszetje, bemeneti áramai, szivárgása és hődriftje ezen felül értendő. A firmware 3,6–21 mA-es érvényességi vizsgálata mindkét tengelyen továbbra is szükséges.

**Referencia.** Az [LM4040AIZ-4.1](../adatlapok/ti-lm4040-n.pdf) TO-92 kivezetései eltérnek a korábbi SOT-23-tól. Az R38 értéke 680 Ω. Az 5 V-os előtétáram 1,33 mA, az osztó kb. 0,195 mA-t, az [AVR](../adatlapok/microchip-atmega1284p.pdf) tipikus 32 kΩ-os AREF bemenete kb. 0,128 mA-t vesz fel. Névleg kb. 1,01 mA marad a referencián. AREF külső, REFS1:0 = 00.

### Betáp, határértékek és próbafeltételek

- A [372 sorozat 2025-ös adatlapja](../adatlapok/littelfuse-372.pdf#page=2) tisztázta a korábbi DC-adathiányt. A 250 mA-es F2 és a 315 mA-es F3 lassú betéthez 50 A megszakítóképesség szerepel 125 V DC-nél. A konkrét telep várható zárlati árama, az F4-gyel való együttműködés és az indulóáram továbbra is mérnöki ellenőrzést kíván. Az F3 méretezése a KELE részterhelését feltételezi. A [TRACO adatlap](../adatlapok/traco-tsr1.pdf) 1,6 A-es ajánlása mellett ez különösen lényeges. Az F3 értékét önmagában nem szabad a tervezett 0,5 A-es F4 fölé emelni.
- A [P6KE33A](../adatlapok/littelfuse-p6ke.pdf#page=2) az 1N5819 után, a két ági biztosíték előtt van. A 28,2 V-os üzemi zárófeszültség és a megadott impulzusnál 45,7 V-os maximális szorítás nem biztosít önmagában 30 V-os szenzorvédelmet. A TRACO felső üzemi határa 36 V. Az A1 és az F4 a panelen kívüli rendszer részei. Közvetlen akkumulátoros próba előtt az [ágvédelmet](../../docs/akkumulator-es-kabelkoteg.md) igazolni kell. Az első táppróba áramkorlátozott 24 V-os labortápról, leválasztott hajtással és érzékelőkkel történjen.
- A panel bekötése szempontjából a [C.0 rajz](kele-c.kicad_sch) az irányadó, a panelen kívüli rész a [rendszer-kapocsrajzon](../rendszer/kele-rendszer.pdf) van, ugyanezekkel a csatlakozónevekkel. J24/1 VIN, J24/2 RET0 (a panelen GND). A szenzoroknak szánt ág a D20 és F2 utáni feszültséget kapja, külön szabályozás nélkül. A tényleges kapocsfeszültségnek a Leuze 18–30 V és a Kübler 10–30 V adatlap szerinti tartományán belül kell maradnia.
- A [firmware-specifikáció](../../docs/firmware-specifikacio.md) portkiosztása használható. A PC2 már komparátorjel, a PB3 a ZS-040 STATE kimenete. A JTAG tiltása kötelező a PC2-höz. J8/3 a tartalék PB1-re megy az R16 külső felhúzóval. A J8/3 és /4 csak a dugóban marad üresen. JP1 nyitott, JP2 zárt. Az ISP a J9-en érzékeli a +5L-t, a programozó tápkiadása legyen kikapcsolva.

## A beépítés ellenőrzése

A [beültetési lista](beultetes.csv) az 1. láb középpontját adja meg a felfogatólemez bal felső sarkától jobbra és lefelé, a KiCad szögével. Mindkét végleges STEP-ben lefelé −Y mutat, a panel alja Z = 0. Az alábbi táblázat magasságai a [kocsi eredeti mechanikai koordinátáiban](../../mechanika/kocsi-3d/README.md) értendők, vagyis a STEP-hez képest 15 mm-rel feljebb.

| Kiindulási méret a [C.1 körvonalából](../../archiv/rev-b/fopanel/kele-c1.kicad_pcb) | Rev C, mm |
|---|---|
| Panel / bakok | X 18…173, Y 8…92. Ø3,2-es furatok az X 23 és 168, Y 13 és 87 koordinátákon. A szerelési zóna Ø9. |
| W07 / W03 / W04 középpont | (103,7 · 32), 12 × 42 R3 / (122,5 · 65), 28 × 23 R6,5 / (155 · 51), Ø12 |
| J9 és ISP | (153,73 · 14,46), a rev B 12 × 14 mm-es próbadugójával. A dugó a panelszélen 0,54 mm-rel túlnyúlik, a dobozon belül marad. |
| Függőleges hely | A hordozó felső síkja 16,6. A legmagasabb panelalkatrészek a foglalatos F2 és F3, a tetejük 29,8. A fedél belseje 70. |
| J24 | Az 1. láb (163,52 · 41), a 2. láb (167,48 · 41). A W01 itt csatlakozik, a szerelt magasság 19 mm. |

### A kocsiba épített panel

![A rev C kocsi fedél nélkül, a vezetékekkel](kele-kocsi-rev-c.png)

A **kele-c.kicad_pcb** önálló panelként nyílik meg. A NYÁK-szerkesztőben keresd meg a zárolt **MECH1** elemet a bal felső sarokban. A tulajdonságai közt a 3D modellek láthatóságával külön bekapcsolhatók a kocsi részei. Nyitott nézethez a fedel.step maradjon kikapcsolva. A mentett [kocsi STEP](kele-kocsi-rev-c.step) fedeles, a [panel STEP](kele-c.step) önmagában is megnyitható. A MECH1 nem kerül az alkatrészjegyzékbe. A helyi és a közös modellkönyvtárakhoz tartsd meg a repó mappaszerkezetét.

A kocsi paraméteres forrása a [kocsi_rev_c.py](../../mechanika/kocsi-3d/kocsi_rev_c.py) (build123d), a KiCad-NYÁK és a mechanika egyezését, valamint a hézagokat a [kocsi_rev_c_ellenorzes.py](../../mechanika/kocsi-3d/kocsi_rev_c_ellenorzes.py) méri (`cad run …`). OpenCascade visszaolvasáskor a panelben 247, a szerelt kocsiban 396 érvényes szilárd test volt. A panel különböző elemei közül az AVR lábai érnek bele a foglalat egyszerűsített érintkezőibe. Más alkatrészpárnál nem találtunk közös térfogatot. A modulok, a dugók, a kábelvégek és a kötőelemek egyszerűsített modellek. A névleges hézagok nem tartalmaznak tűrésláncot, forraszt vagy rezgést. A kábelek saját dugójukhoz futó végeit a hézagvizsgálatból kihagytuk.

| Ellenőrzött test | Akadály | Névleges rés |
|---|---|---:|
| J9 függőleges útja, levett fedéllel | dobozfal / D20 / W08 | 2,46 / 3,24 / 4,82 mm |
| W03 → J1 | JP1 | 6,01 mm |
| W04 → J2 | F3 | 4,81 mm |
| W07 → J7 | R14 | 6,08 mm |
| W08 → J8 | C23 / J24 dugó | 1,71 / 2,55 mm |
| W04 és W07 | egymás között | 0,80 mm |
| W01 → J24, belső ív | W08 / fedél | 6,16 / 18,00 mm |

### W07 hajtásvezérlés érenként

A J7 → A3 lánc a kapcsolási rajz, a NYÁK, a [rendszerrajz](../rendszer/kele-rendszer.kicad_sch) és a `kapcsolasproba.py` szerint egyezik. Minden bemenet közös anódos: a + kapocs a +5D sínen van (RT1, 100 mA tartóáram), a − kapcsot a 2N7000 húzza 0 V-ra. Az AVR-láb magas szintje a meghajtó optocsatolóját bekapcsolja. A W07-ben nincs közös 0 V, a meghajtó galvanikusan leválasztva marad.

| J7 | Jel | AVR → fokozat | A3 kapocs | Szalagér (archív érlista) |
| --- | --- | --- | --- | --- |
| 1 | PUL+ | +5D | PUL+ | 2 · piros |
| 2 | PUL− | PD5/OC1A (19) → R9 → Q1 | PUL− | 1 · barna |
| 3 | DIR+ | +5D | DIR+ | 4 · sárga |
| 4 | DIR− | PD6 (20) → R11 → Q2 | DIR− | 3 · narancs |
| 5 | ENA+ | +5D | ENA+ | 6 · kék (feltételezés) |
| 6 | ENA− | PD7 (21) → R13 → Q3 | ENA− | 5 · zöld (feltételezés) |

- Az [archív érlista](../../archiv/prototipus/programozas/kele-source2/KELE/Szalagk%C3%A1bel.txt) egy 10 eres, szabványos színsorrendű szalag 1–4. és 7–10. erét adja meg. Az 5–6. ér (zöld, kék) szabad volt, az ENA számára ezek a természetes választás. A sorrendet a PUL- és DIR-pár mintájára vettük (− az alacsonyabb sorszámú éren), de mindkét végen ki kell mérni.
- A szalagon a régi építésben a 7. lila ér **+12 V-ot**, a 8–10. ér a dőlésmérő jeleit és 0 V-ját vitte. A rev C-ben ezek kihasználatlanok. Mindkét végen le kell választani és szigetelni őket, különösen a gerendavégi 12 V-os pontról, mert az ENA-pár mellett futnak.
- Bekapcsoláskor, reset és ISP alatt az AVR-lábak nagy impedanciásak. Ilyenkor az R10/R12/R14 (47 kΩ) zárva tartja a Q1–Q3-at, és nem folyik áram egyik optobemeneten sem. Nincs impulzus, a motor tehát nem mozdul. A legtöbb meghajtón azonban az áramtalan ENA azt jelenti, hogy a motor **engedélyezett és tart**. A firmware `ENA_ACTIVE_LEVEL` beállítása ehhez a méréshez igazodjon.
- Az 1,27 mm-es szalag ere 28 AWG (kb. 0,08 mm²). Az [MC 1,5/6-ST dugó](../adatlapok/phoenix-1803617.pdf) tömör vagy sodrott érre 0,14 mm²-től, AWG szerint 28-tól van megadva, érvéghüvellyel 0,25 mm²-től. A szalagér a határon van. A W07 végét feszültségmentesítve kösd be, például rövid 0,25 mm²-es, érvéghüvelyes toldással vagy visszahajtott csupaszolással. Ónozott érvég ne kerüljön a csavar alá.
- Áram: 5 V-on, a meghajtó belső előtétjével (az MSD-50-5.6 összehasonlító adata 270 Ω) bemenetenként kb. 14 mA folyik, a három együtt kb. 42 mA. Ez a PTC tartóárama alatt van. A STEP legrövidebb félperiódusa (OCR1A + 1) · 0,5 µs, a firmware így bármely gyakorlati sebességnél teljesíti az 1,4–2,5 µs-os minimumot.

A [Phoenix csatlakozó](../adatlapok/phoenix-1803442.pdf#page=4) szerelt magassága 18,7 mm. A [négyes](../adatlapok/phoenix-1803594.pdf#page=5) és a [hatos](../adatlapok/phoenix-1803617.pdf#page=5) dugó felső befoglalója 16,03 × 11,1 és 23,65 × 11,1 mm alapterületű. A csavarokhoz való hozzáférést és az erek kivezetését valódi dugóval is ki kell próbálni. A sorkapcsokat kihúzott állapotban célszerű bekötni.

A W01 Ø4,8 mm-es belső íve köbös Bézier-görbe. A négy vezérlőpont az eredeti mechanikai koordinátákban (192, −14, 46), (177, −14, 46), (165,5, −41,5, 59), (165,5, −41,5, 35,6). Az 1001 pontban mintázott legkisebb görbületi sugár kb. 9,93 mm. Ezt a kiválasztott vezeték megengedett hajlítási sugarával még össze kell vetni. A J24 szerelt befoglalóját és a két tömszelence helyét a valós dobozon ellenőrizd.

A [helyigeny.csv](helyigeny.csv) a pozíciók típusát és befoglalóját rögzíti, a `kapcsolasproba.py` ezzel veti össze a jegyzéket. A korábbi helypróba fájljai elavultak, törölve; a kocsi méretellenőrzését a [kocsi_rev_c_ellenorzes.py](../../mechanika/kocsi-3d/kocsi_rev_c_ellenorzes.py) végzi. Szereléshez a fenti 1:1 rajzot és a beultetes.csv-t használd.

### Hall-végállások (J10)

A kocsi két DRV5023AJQLPG Hall-kapcsolója a gerendavégeken álló mágnesekről jelez a processzornak. A J10 (Samtec TSW-104, 1 +5L, 2 HALL_L, 3 HALL_R, 4 GND) a rés jobb oldalán, az U8 mellett ül. Az R43/R44 10 kΩ-os felhúzók a +5L-re húzzák a nyitott nyelőelektródás kimeneteket, így 0,5 mA folyik, jóval a 30 mA-es határ alatt. A kocsin a W09 kábel köti be őket ([kábeljegyzék](../../docs/akkumulator-es-kabelkoteg.md)). Az érzékelők 100 nF-os hidegítője az érzékelő lábán, a kocsi tartójában forrasztandó. A HALL_L a nagy kivágás alatt kerülővel fut, mert a jobb panelfél csak a felső sávon és az alsó élen át éri el az MCU-t.

A Hall csak jelzés, nem biztonsági funkció. A vészleállítás változatlanul hardveres: S1 vészgomb → S2/S3 nyitóérintkezős túlfutáskapcsolók sorba → SR1 biztonsági relé → K1 mágneskapcsoló, amely a hajtás 24 V-ját bontja. A Hall a túlfutáskapcsoló előtt 13–14 mm-rel kapcsol, így a firmware lágyan megállhat, mielőtt a K1 kiold. A mechanikai méretek a [kocsi README-ben](../../mechanika/kocsi-3d/README.md#hall-végállások) vannak.

## Ellenőrzés és első beüzemelés

A [helyi szimbólumtár](KELE_C.kicad_sym), a [helyi lábnyomok](KELE_C.pretty/) és a KiCad 10 alapkönyvtárai tartoznak a projekthez. A MOD1–MOD3 lábnyomok a furatokat, a körvonalakat és a [helyi modelleket](modellek/) is tartalmazzák. A TO-92 lábnyomok 2,54 mm-es szétterpesztett lábakkal számolnak. A saját lábnyomok és az ellenpárok gyártási jóváhagyása még hátravan.

A projekt könyvtárában a `python3 kapcsolasproba.py` a KiCad parancssori eszközével futtatja az ERC-t és a DRC-t, majd ellenőrzi a hálózatokat, a jegyzékeket és a korábbi külső csatlakozásokat. A [mentett jelentés](kele-c-erc.rpt) 0 hibát és 0 figyelmeztetést tartalmaz. A 83 pozíción 270 láb van, 59 bekötött hálózattal és 18 szándékosan szabad lábbal. A C.1-ben szabad PC3 és PC4 kapta a HALL_L és HALL_R jelet; a szkript ezt a `REV_C_UJ` kivétellistán engedi. A szabad lábak közt tartalék portok, kihasználatlan modulcsatornák és a rádió BRK bemenete szerepelnek. Az ERC nem ellenőrzi az alkatrészek hőterhelését vagy a fizikai kábelezést.

1. Az 1:1 sablonnal ellenőrizendő a kocsi négy bakja, a kábelek hajlítása, a modulok iránya és a tényleges J9 dugó. Az F5 és F6 a W03 nyílás bal oldalán van.
2. Feszültségmentesen polaritás és zárlat ellenőrzése. Üres U5-foglalattal először a J24, VPROT, +24S, 24L, +5L, AVCC és 4,096 V-os AREF mérése. Csak kikapcsolva kerüljön a processzor a foglalatba. Ezután ISP-azonosító, órajel, reset, alacsony induló STEP és az UART-ok ellenőrzése következzen.
3. Ismert áramforrásról mindkét csatornán 4, 12 és 20 mA, majd szakadás és a hibaküszöb átlépése ellenőrizendő. A határokat fokozatosan kell kimérni, közvetlen 24 V-os jelági próbát kerülve. A FRAM-cím, BLE állapot és adatfolyam, HOME és K1 jel után következhet a hajtás optobemeneteinek árama, ENA polaritása és az impulzusok vizsgálata.
4. A mozgó kocsin ellenőrizni kell a kábelek rögzítését, a rádió hatótávját és a mérőcsatornák zaját működő hajtás mellett. Az 50 ezer Ft-os célárat még nem igazoltuk.

## NYÁK-rétegek

Kétrétegű FR-4, névleg 1,6 mm, oldalanként 35 µm célrézvastagsággal. A huzalozás 715 szakaszból és 113 átvezetőből áll. Az átvezetők közül 64 a GND hálózaton van. A két oldalon maszkolt átvezetők 0,70 / 0,35 mm-esek. A legkisebb réztávolság 0,20 mm, az éltől 0,50 mm. A betáp 0,55 mm, a helyi tápok és GND 0,40 mm, a mérőágak 0,28 mm, az egyéb jelek 0,225 mm szélesek. Az XTAL1 és XTAL2 végig a felső oldalon fut, rétegváltás nélkül. A BLE-antenna alatt mindkét rétegen tiltott a réz. A csavarok körül közel Ø8,5 mm-es rézmentes zóna van.

A kézi forrasztás érdekében a két GND-kitöltés 0,26 mm-re elmarad a furatszerelt forrszemektől. A földelt lábakat külön 0,40 mm-es vezetősávok kötik a földhöz. A DIP forrszemek 2,12 × 1,80 mm-esek, a furat 0,85 mm, az U5 foglalatnál 0,90 mm. A kis álló ellenállások forrszeme Ø1,80 / 0,80 mm, a 2,54 mm-es tüskesoroké 1,85 / 1,05 mm.

A [DRC-jelentés](kele-c-drc.rpt) a zónák újratöltésével, az összes vezetősáv és a kapcsolási rajz egyezésének ellenőrzésével készült. A projektben nincs egyedi DRC-kizárás. A mentett jelentésekben a KiCad által kihagyott vizsgálatok is szerepelnek.

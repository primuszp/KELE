# A KELE mérőkocsi beépítése · rev C

A kocsi paraméteres build123d-modellje a [kocsi_rev_c.py](kocsi_rev_c.py), a NYÁK és a mechanika méretellenőrzése a [kocsi_rev_c_ellenorzes.py](kocsi_rev_c_ellenorzes.py). Futtatás a repó gyökeréből:

```bash
cad run mechanika/kocsi-3d/kocsi_rev_c.py
```

```bash
cad run mechanika/kocsi-3d/kocsi_rev_c_ellenorzes.py
```

A zárt kocsi STEP-je: [kele-kocsi-rev-c.step](../../elektronika/rev-c/kele-kocsi-rev-c.step). A panel, a csatlakozók és a W07 érkiosztása: [rev C terv](../../elektronika/rev-c/README.md). A közös mechanikai STEP-ek (alváz, felső lemez, érzékelők, kábelvégek, végállások) a [modellek](modellek/) mappában vannak. A rev B kétpaneles beépítés leírása az [archívumban](../../archiv/rev-b/mechanika/README.md) maradt.

![Az alsó kocsi és az érzékelők](also-kocsi.png)

## A teljes gép

A [kele_gep.py](kele_gep.py) a kocsit a gerendával, a hajtással, a szíjjal, a két végkerettel, a telepekkel és az úttal együtt építi fel. A [kele_gep_ellenorzes.py](kele_gep_ellenorzes.py) a kocsit a bal ütközőtől a jobb ütközőig hat helyzetben a fix részekhez méri, a szíjat a fix részekhez és a kocsihoz, a kereket és a talpat az úthoz.

```bash
cad run mechanika/kocsi-3d/kele_gep.py
```

```bash
cad run mechanika/kocsi-3d/kele_gep_ellenorzes.py
```

![A teljes gép az úton, a kocsi mérés közben](kele-gep.png)

### Hogyan működik?

1. **Felállítás.** A gépet a hajtókarnál megemelve a két szállítókeréken tolják a helyére, keresztben az úton. A kerekes vég a kereken nyugszik, a hajtásvégen az M16-os szintezőorsó talpa ér le. Az orsóval a gerenda vízszintbe állítható; a kocsi dőlésmérője ezt méri.
2. **Referencia.** A kocsi balra indul, amíg a rámpája az S5 HOME kapcsolót nem nyitja. Ez a nullpont. Utána a bal Hall, majd az S2 túlfutáskapcsoló következne; a lánc végén a gumiütköző áll.
3. **Mérés.** A NEMA 23-as léptetőmotor tengelykapcsolón át a 30 fogas hajtótárcsát forgatja. A nyitott HTD 5M szíj két vége a kocsin van befogva, a másik végen a feszíthető terelőtárcsán fordul. A kocsi pontról pontra halad, megáll, és a Leuze lézer lefelé az útig mér, a Kübler dőlésmérő a gerenda dőlését adja.
4. **Védelem.** A jobb végen a Hall, majd az S3 jelez. Az S1 vészgomb a modellben a hajtásvég burkolatán van; a fotón a gerenda oldalán látszik, a pontos helye mérendő. Az S1, S2 és S3 az SR1-en át a K1-et ejti, ami a motor 24 V-ját bontja.
5. **Táp.** A kerekes végen, a kerekek mögötti dobozban két 12 V-os ólomakku sorba kötve adja a 24 V-ot. Rögzített főkábel viszi a gerenda mentén a hajtásvégi dobozba, onnan az energialánc a kocsira.

| Rész | Méret és hely | Forrás |
| --- | --- | --- |
| Sínpár | 4000 mm, X = −240 … 3760, két 4 × 39 mm-es vezetőfal, belső futóperemmel | sinpar.step |
| Szíj | Gates PowerGrip HTD 5M, 15 mm széles. Felső ág Z = −31,4, visszatérő ág Z = −79,2 | fotó (20170106_141708798) |
| Hajtó- és terelőtárcsa | 30 fog, osztókör Ø47,7, tengely Z = −55,3; hajtó X = 3800, terelő X = −300 | **becslés** a fotóról |
| Hajtásvég | Horganyzott lemezkeret X = 3740 … 3880, Ø12 tengely két karimás csapágyban, NEMA 23 motor a külső oldalon, burkolat, S1 | fotók (20170105, 20170126) |
| Szintezőláb | M16 orsó X = 3860, Ø70 talp, 150 mm-es hajtókar fogantyúval | fotó (20170123_161049651); hossz **becslés** |
| Telep | 2 × 12 V, 151 × 65 × 94 mm, lemezdoboz X = −660 … −500 a kerekek mögött, két laposvas karral a kerékkereten | fotó (20170123_135256974); a karok **becslés** |
| Kerekes vég | Lemezkeret X = −442 … −220, Ø20 tengely X = −360, két Ø260 × 85 kerék, M8 feszítőcsavarok | fotó (20170109_125821919); kerékméret **becslés** |
| Út | A sín alja 148 mm-rel az út felett (a kerék adja), 40 mm-es tetőszelvény középen | **feltételezés** |

**Javítás a végütközőkön.** A szíj útja három korábbi tervhibát mutatott meg a [vegutkozok.step](modellek/vegutkozok.step)-ben. A felső ág a végkereszttartók teteje alatt fut, ezért azokba 22 × 6 mm-es szíjkivágás került. A kapcsolópolc kocsi felőli merevítőperemét a visszatérő ág keresztezte, ezért a perem a polc külső szélére került. Ugyanez az ág a polctartó függőleges karimáján is átment, ezért abba 22 × 9 mm-es kivágás került. A javítást a `vegutkozok()` függvény végzi, és a STEP is ebből készül.

**Amit a modell nem tartalmaz.** A kábelvezető lánc kimaradt. A fotók szerint a gerendában fekszik a szíj mellett, a fix vége a hajtásvégen, a mozgó vége a kocsi rugós szíjvégénél van ([táp- és jelút](../../docs/akkumulator-es-kabelkoteg.md#mozgó-és-dobozon-belüli-kötegek)); a lánc mérete és a pontos sávja felmérésre vár. A motor és a meghajtó rögzítése, a burkolat pontos alakja, a fotón látható oldalsó kapcsoló és a csavarok közelítések. A tárcsa fogszáma, a kerékméret és az útmagasság mérésre vár. A kocsi lemeze a vezetőfalak között 0 mm-es hézaggal fut (a meglévő kocsimodell szerint); a valós oldaljátékot mérni kell.

![A hajtásvég: keret, motor, burkolat és szintezőláb](kele-gep-hajtasveg.png)

![A kerekes vég: szállítókerekek, terelőtárcsa és a telepdoboz a kerekek mögött, a kocsi a HOME-on](kele-gep-kerekes-veg.png)

![Mérés: a lézer az út felé mér](kele-gep-meres.png)

## A méretek értelmezése

A felülnézet origója a felső lemez bal felső sarka, az X jobbra, az Y lefelé nő. Z = 0 a felső lemez felső síkja. Az értékek a `kocsi_rev_c.py` állandói, mm-ben. [Felfogatólemez méretrajza](../felfogato.pdf)

| Elem | Hely és méret |
| --- | --- |
| Felső lemez | 200 × 100 × 4. A négy rögzítőcsap X = 50 és 150, Y = 10 és 90, Ø14 alátét, a modellben Ø6,4 próbafurat; a tényleges átmérő mérendő. |
| Doboz | Külméret 196 × 96, bal felső sarka (2, 2), fal 3. A fenék Z = 9–12, a fedél belső síkja Z = 70, a fedél 3 mm. Négy 7 × 7-es láb: X = 16 és 184, Y = 10 és 90. |
| Rev C panel | X = 18–173, Y = 8–92, alsó síkja Z = 15. A négy Ø6,4-es bak (Z = 12–15, Ø3,1 furat) X = 23 és 168, Y = 13 és 87. |
| W03, lézer | 25 × 20-as nyílás a lemezen és a dobozfenéken, közepe (122,5 · 65); a NYÁK-marás 28 × 23. |
| W04, dőlésmérő | Ø10 a lemezen és a fenéken, közepe (155 · 51); a NYÁK-on Ø12. |
| W07, hajtásvezérlő szalag | 10 × 40-es rés (X × Y), közepe (103,7 · 32); a NYÁK-marás 12 × 42. A szalag a szomszédos J7-en végződik. |
| W01, 24 V | Ø12 tömszelencefurat a jobb oldalfalon, Y = 14, Z = 46. A J24-hez fut. |
| W08, érintkezők | Ø12 tömszelencefurat a jobb oldalfalon, Y = 31, Z = 32. A J8-hoz fut. |

A tömszelencék, a furatok és a hajlítási sugarak a tényleges kábelekhez méretezendők. A mért hézagokat a `kocsi_rev_c_ellenorzes.py` írja ki.

## Az alsó váz forrása

A [kele-car.dwg](../kele-car.dwg) modellterének **Kontur** rétege 12 egyenesből álló, zárt körvonalat tartalmaz. A sárga lemez ezt a profilt kapta. Befoglalója 200 × 100 mm, közepén a teljes szélességű szakasz 116 mm hosszú. A két vég 42 mm hosszan 59 mm szélesre keskenyedik. A négy görgő helyén így 42 × 20,5 mm-es sarokkivágás adódik. A STEP-modellben a **Perem** réteg kilenc köre szerepel, nyolc Ø4 és egy Ø15 mm-es furatként. A síkrajzot a felső lemez befoglalójának közepéhez igazítottuk, a lézer kábelnyílását a meglévő felső ablak alá tájolva. Az archív alsó és a jelenlegi felső csaphelyek pontos regisztrációja a fizikai kocsin ellenőrizendő. [Alsó kocsi érzékelőkkel](also-kocsi.png)

A Leuze helyét a **Leuz ODSL** réteg 48 × 15 mm-es befoglalója adja. A ház a sárga lemez aljára simul, optikája lefelé néz, kábele az alsó Ø15 mm-es nyílástól a felső 25 × 20 mm-es átvezetéshez hajlik. A Kübler IS40 60 × 30 mm-es szerelési felületével a sárga lemez felső síkján fekszik. Az M12 csatlakozó a rugó felőli vég irányába néz. A két átlós rögzítőhely tengelyének eltérése 49 × 19 mm. Az érzékelő két Ø5,5 mm-es füle alá a modellben két új Ø4,5 mm-es M4 átmenőfurat került, az archivált furatokon felül. A dőlésmérő beállítása és a furathelyek helyszíni megerősítésre várnak. [Kübler méretrajz, 2. oldal](../../elektronika/adatlapok/kuebler-is40.pdf)

A csatlakozódugók, a görgők, a szíjleszorító, a rugó és a sínrészlet szerelési alakját az építési képek alapján közelítettük. Az alsó lemez 4 mm-es vastagsága és Z = −38 mm-es felső síkja szerelési feltételezés. A 32 mm széles próbaszalagnak a 40 mm-es nyílásban középhelyzetben oldalanként 4 mm jut az élvédő felszerelése előtt. A csapátmérők, a tényleges dugómagasság és a mozgó szalag hajlítása szerelési próbát igényel. [Építési fotó](../../archiv/prototipus/kepek/2017-epites/20170106-120543749-ios.jpg) · [A panel 1:1 szerelési rajza](../../elektronika/rev-c/kele-rev-c-1-1.pdf)

## Kapcsolók és működtetőrámpa

![Végálláskapcsolók, Hall-végállások és a kocsi rámpája](gerenda-vegallasok.png)

A sínpár 4000 mm-es modellhossza az archív [KELE vázrajz](../../archiv/prototipus/dokumentumok/kele-vazrajz.dwg) Gerenda rétegéből származik. A kocsi a bal referencia közelében áll, a hajtásdoboz helyét a jobb végre vettük fel. Az X irány a jobb vég felé mutat.

| Test a [modellek](modellek/) mappában | Hely és szerep |
| --- | --- |
| kocsi-rampa | A sárga kocsilemez aljára csavarozott, kétirányú rámpa. A görgő vonala Y = 38 mm, a rámpa szélessége 10 mm, a felső rögzítés két javasolt M3 csavarja X = 59 és 157 mm helyen van. |
| s2-bal-tulfutas | Bal túlfutás, a bal végkereszttartó konzolján. A görgő a sín bal végétől 105 mm-re áll. |
| s5-home | Bal HOME, az S2-vel közös konzolon. A görgő a bal végtől 147 mm-re áll, így balra haladva 42 mm-rel az S2 előtt éri el a rámpa. |
| s3-jobb-tulfutas | Jobb túlfutás a jobb végkereszttartó konzolján. A görgő a jobb végtől 78 mm-re áll. |
| vegutkozok | Két mechanikus ütköző és a két rövid belső kapcsolókonzol. A konzolok végkereszttartónként két M4 átmenőcsavarral foghatók fel. A kapcsolók helyét hosszlyukakban lehet finomítani. |
| rogzitett-kabelkoteg | A meglévő sínperem alatt bilincsekkel vezetett fix kábelköteg és a hajtásdoboz helyigénye. |

A bal oldali hajlított konzol mindkét kapcsolót alátámasztja, a jobb oldali csak az S3-at. A konzolok a kereszttartók kocsi felőli oldalára kerülnek. A gumibak külön sávban a sárga lemez merev végének támaszkodik. A három kapcsoló görgője ugyanazt a rámpát követi. A lézer optikai ablaka az ellenkező oldal felé esik (Y = 68–76 mm). A kapcsolóvezetékek a helyi konzolokról a sínperem alatti fix köteghez futnak.

**Szerelési próbaméretek.** A tervezett görgőút 6 mm. A 164 mm hosszú sík rámpaszakasz mindkét mechanikus végütközőnél benyomva tartja az adott túlfutáskapcsolót. A modellezett alsó lemez, kerekek, szíjfeszítő, érzékelők és kocsialji kábelek befoglalóinak teljes hosszirányú mozgástartományát ellenőriztük az új rögzített testekkel szemben. A konzol alsó síkja Z = −87 mm, 6,3 mm-rel az optikai ablak síkja alatt, a sugár útjától oldalra. A végkereszttartók és a kapcsolók befoglaló modellek. A végleges furatokhoz mérni kell a keresztkötések kialakítását, a szíj visszatérő ágának és a szíjtárcsának a helyét, a konzol alatti szabad magasságot, a kapcsoló megengedett és kényszernyitási útját, továbbá a gép tényleges kifutását mindkét irányban.

## Hall-végállások

A rev C két DRV5023AJQLPG Hall-kapcsolót visz a kocsin, a mágnesek a gerendavégeken állnak. Ez jelzés a processzornak, a vészleállítást továbbra is az S2/S3 → SR1 → K1 lánc végzi. A méreteket a `hall_vegallasok()` ellenőrzés számolja a rámpa, a kapcsológörgők és a végütközők STEP-modelljéből. A `hall_vegallas_bal` modell a kocsit a bal Hall kapcsolási helyzetében mutatja.

| Tétel | Érték |
| --- | --- |
| Érzékelő a kocsin | Két tartó a kocsilemez alatt, X = 10 és 194,5 mm, Y = 28,5 mm, a TO-92 jelölt oldala lefelé néz. A tartó hosszlyukas, X irányban állítható. |
| Mágnes | Ø8 × 3 mm NdFeB, N35, déli pólussal felfelé, 5 × 5 mm-es négyzetes oszlopon, amely teljes talpával a konzolpolcon áll. A sín koordinátájában X = −114 és 3664,6 mm. |
| Légrés | 4,0 mm. A mágnes sávja a legközelebbi kocsitesttől (rámpa) 1,12 mm-re halad el. |
| Bal sorrend, kocsielmozdulás a bal ütközőtől | S5 HOME 95,0–110,9 mm → bal Hall 124,0 → S2 érintkezés 137,0 → ütköző 171,0 mm. |
| Jobb sorrend, a sín bal végétől | jobb Hall 3470,1 → S3 érintkezés 3484,0 → ütköző 3520,0 mm. |
| Oszlop és kapcsoló távolsága | S2 és S5: 6,5 mm, S3: 2,9 mm. A jobb oszlop a polc belső szélén áll, beljebb nem tolható. |

A W09 kábel a kocsin a W07 nyílásán és a panel résén át éri el a J10-et (1 +5L, 2 HALL_L, 3 HALL_R, 4 GND). A 100 nF-os hidegítő az érzékelő lábán ül. A helyek befoglaló értékek; a helyszínen a mágnest a tényleges kapcsolási pontra kell állítani, és meg kell mérni, hogy a Hall mindkét irányban a túlfutáskapcsoló előtt kapcsol. Az S3 hosszlyukban állítható: beljebb tolva a 2,9 mm-es hézag fogy, ezért állítás után ellenőrizendő.

A mozgó kábelvezetés három önálló kábelt visz át a fix és mozgó rész között: W01 műszertáp, W07 hajtásjelek, W08 HOME és K1 állapot. A modell a kocsivégi belépéseket és a fix kapcsolóvezetékek helyét mutatja. A teljes kábelvezető lánc és a hajtásvégi szíjtárcsa méretezése helyszíni felmérést igényel.

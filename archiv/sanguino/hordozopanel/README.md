# KELE hordozópanel

**Archív terv, korai fázis, gyártásra nem való.** Utódja a [rev B](../../rev-b/README.md), az aktuális változat a [rev C](../../../elektronika/rev-c/README.md).

**A korábbi kétszintes változat a [B.1 KiCad-projekt](kele-kocsi-b1.kicad_pro).** A doboz és a két szerelési szint méreteit az oldal végén és a [beépítési rajzon](../mechanika/kocsi-panel-b1.svg) találod.

## Rev A.3

[Gyártási ZIP – Gerber és Excellon](gyartas/kele-a3-gerber-excellon.zip) · [Tokméretek és mechanikai ellenőrzés](gyartas/README.md) · [Sanguino 1:1 illesztési rajz](sanguino-illeszkedes.svg)

A kész, 5 V-os Sanguino a hordozóra szerelhető, és két rövid, bontható csatlakozón kapcsolódik hozzá. Így a vezérlőpanel cserélhető. A lézer kábele közvetlenül a hordozóra érkezik. A korábbi modulon lévő RS‑232 adó-vevő feladatát U1 végzi az UART1-en. A meghajtó teljesítményfokozata, a motoráram, a K1 és a vészleállító kör a doboz külön részében marad.

[KiCad-projekt megnyitása](kele-reva.kicad_pro) · [Kapcsolási rajz KiCadben](kele-reva.kicad_sch) · [Nyomtatható A2 rajz](kele-reva.pdf) · [Huzalozott KiCad-panel](kele-reva.kicad_pcb) · [Rendszerterv és mérési ciklus](../rendszerterv.md) · [Történeti kábel és színek](../lezer-rs232/README.md)

![Tervezett csatlakozók és alkatrészcsoportok felülnézetben](elrendezes.svg)

A panel 139 × 120 mm-es. A Sanguino számára 110 × 34 mm-es szerelési hely van a J6 mellett. A négy 3,2 mm-es furat 120 × 30 mm-es téglalapot alkot, a külön tartókerethez. A modul és a hordozó között J4 és J6 rövid kábelkötege viszi a jeleket. A BLE antennájának fenntartott terület mindkét rétegen rézmentes.

### A Sanguino készlet kábelkötege

A készletmappa **sanguino (eagle).zip → sanguino_nyaru.brd** állományában a Dimension réteg befoglaló mérete 101,689 × 29,708 mm. A táblázat ennek a változatnak a rézhálózataiból készült. A készletben a klasszikus 1.0 terv is szerepel, ezért a beépített panel változatát és a csatlakozók 1-es lábát szerelés előtt azonosítsd. A négy új furat a hordozóhoz tervezett keret rögzítése. Az illeszkedést a kiálló alkatrészekkel, a betápaljzattal és az ISP-kábellel együtt kell ellenőrizni.

| Hordozó | Sanguino készletcsatlakozó, a hordozó érintkezőinek sorrendjében |
| --- | --- |
| J4/1–8 | JP9/2 (GND), JP9/1 (+5L), JP4/5 (RXD1), JP4/4 (TXD1), JP1/1 (X), JP1/2 (Y), JP3/3 (SDA), JP3/2 (SCL) |
| J6/1–9 | JP4/7 (RXD0), JP4/6 (TXD0), JP2/4 (BLE státusz), JP4/2 (STEP), JP4/1 (DIR), JP3/1 (ENA), JP2/5 (HOME), JP2/2 (END), JP2/3 (K1) |

A készlet DEBUG LED-je R3-on át a PB0-ra kapcsolódik. A Rev A.2-ben ezért a HOME bemenet a szabad **PB4-re (DIP 5)** került. A firmware lábkiosztásának ezt kell követnie. A J4/2 közvetlenül a szabályozott +5 V-os sínre megy. A készlet saját 7805-ös tápja és az FT232 programozó 5 V-os tápkimenete maradjon leválasztva, amikor a hordozó táplálja a rendszert.

## Kábeloldal és vezérlőoldal

A felsorolások az új panel 1-es padjától indulnak. A nyákcsatlakozók és az M12 betétek külön számozásúak. A négyérintkezős Phoenix Contact csatlakozók mechanikai kódolását a kábelköteggel együtt kell kialakítani. A kiválasztott cikkszámokat a gyártási jegyzék tartalmazza.

| Csatlakozó | Érintkezők sorrendben |
| --- | --- |
| J1 Leuze | 1 +24S → M12/1 piros, 2 GND → M12/3 fekete, 3 LASER_TX ← M12/6 sárga, 4 LASER_RX → M12/2 fehér. A zöld teach ér külön szigetelendő. A fekete ér folytonosságát az M12/3-hoz ellenőrizni kell. |
| J2 Kübler | 1 +24S → M12/1 barna, 2 GND → M12/3 kék, 3 IX ← M12/4 fekete, 4 IY ← M12/2 fehér. A szürke M12/5 külön szigetelendő. |
| J3 táphám | 1 biztosított +24S, 2 közös 0 V, 3 szabályozott +5L, 4 szabályozott +3V3. A Rev A külső, dobozon belüli DC/DC és 3,3 V-os szabályozóval számol. A meghajtó külön biztosított motorágat kap. |
| J4 Sanguino mérési jelek és táp | 1 GND, 2 +5L a szabályozott 5 V-os sínre, 3 PD2, 4 PD3, 5 PA0, 6 PA1, 7 PC1/SDA, 8 PC0/SCL. Egyszerre egy forrás táplálja a vezérlőt, ISP használatakor is. |
| J5 BLE adapter | 1 +3V3, 2 GND, 3 modul TX, 4 modul RX, 5 PIO1. Ez a hordozó saját adapterkiosztása. A konkrét HM-10 változathoz illeszkedő adapter szükséges. |
| J6 Sanguino vezérlőjelek | 1 PD0/RXD0, 2 PD1/TXD0, 3 PB3 kapcsolatjel, 4 PD5/OC1A lépés, 5 PD6 irány, 6 PD7 engedélykérés, 7 PB4 HOME, 8 PB1 END, 9 PB2 K1 visszajelzés. |
| J7 meghajtó | 1 PUL+, 2 PUL−, 3 DIR+, 4 DIR−, 5 ENA+, 6 ENA−. A páratlan kapcsok +5L-en vannak. Beépítési feltétel az igazolt 5 V-os, közös anódos optobemenet megfelelő belső áramkorlátozással. |
| J8 érintkezők | 1 HOME, 2 GND, 3 END, 4 GND, 5 K1 segédérintkező, 6 GND. Csak potenciálmentes érintkezőkre méretezett bemenetek. |

## A panelre épített illesztők

**U1, MAX3232ESE+.** A lézer adata J1/3 → R1IN (13) → R1OUT (12) → J4/3. A parancsirány J4/4 → T1IN (11) → T1OUT (14) → JP1 → J1/4. A fogadóág állandó, JP1 alaphelyzetben nyitott. A külső RS‑232 vezeték és a vezérlő 5 V-os UART-ja közé egyetlen illesztő kerül. A kapcsolat közös jelföldet igényel. A panel nem nyújt galvanikus leválasztást.

| U1 láb | Helyi alkatrész és kötés |
| --- | --- |
| 16 VCC, 15 GND | +5L és GND, C5 100 nF közvetlenül a tápnál |
| 1–3, 4–5 | C1 100 nF, C2 1 µF repülőkondenzátor |
| 2 V+, 6 V− | C3 és C4 egyenként 1 µF a GND-re. Mind a négy töltőszivattyú-kondenzátor polaritásfüggetlen, 25 V-os X7R legyen. |
| 10 T2IN | GND. A használaton kívüli 7, 8 és 9 láb szabad. |

Az 5 V-os alkalmazásban az adatlap szerinti effektív minimum C1-re 47 nF, C2–C4-re 330 nF. A választott kondenzátorok DC-előfeszítés, hőmérséklet és tűrés mellett is teljesítsék ezt. A pumpa áramhurkai U1 mellett záródjanak. A J1-nél bipoláris RS‑232 jellel kompatibilis ESD-védelmet kell kiválasztani. [MAX3232 adatlap, 2. táblázat](https://www.analog.com/media/en/technical-documentation/data-sheets/max3222-max3241.pdf)

### A két dőlésmérő-bemenet 24 V-os félrekötés elleni védelme

A J2/3 és J2/4 külön, állandó terhelést kap. Tengelyenként három párhuzamos ág van, minden ágban három soros 180 Ω-os, 0,1%-os, legalább 1 W-os 2512 ellenállással. Az X hálózat R1 és R18–R25, az Y hálózat R3 és R26–R33. Az eredő 180 Ω ±0,1%. A legnagyobb söntértékkel számolva 19,82 Ω marad a kábelre és a csatlakozókra a 200 Ω-os terhelési határig. A visszavezetést a sönt alsó pontjától Kelvin-kötéssel vidd az analóg referenciaföldhöz. A kiválasztott 2512 ellenállás megengedett teljesítményét a konkrét rézfelületre és maximális dobozhőmérsékletre kell ellenőrizni. Alkalmas termékcsalád a Vishay PHP 2512, 180 Ω, 0,1%-os kivitelben. [Gyártói adatlap és szerelési feltételek](https://www.vishay.com/docs/60076/php.pdf)

| Bemeneti állapot | Egy tengely söntjének terhelése | Egy ellenállás névleges terhelése |
| --- | ---: | ---: |
| 4–20 mA üzemben | 2,88–72 mW | legfeljebb 8 mW |
| Tartós +24 V közvetlenül a jelkapcson | 133 mA és 3,20 W | 0,356 W |
| Tartós +30 V, felső méretezési eset | 167 mA és 5,00 W | 0,556 W |

Két egyidejű +24 V-os hiba 6,4 W-ot, két +30 V-os hiba 10 W-ot fűt a panelen. A két elosztott sönt a panel szélén kapott helyet. A hőút méretezésénél mindkét hibát egyszerre kell figyelembe venni. A védelem GND-hez képest az X vagy Y kapocsra adott pozitív egyenfeszültségre vonatkozik.

**Az ADC leválasztása.** J2/3 → R2 (1 kΩ) → U4/S1 → U4/D1 → J4/5 (PA0). J2/4 → R4 (1 kΩ) → U4/S2 → U4/D2 → J4/6 (PA1). Az ADG7421F tápja ugyanaz a +5L, mint a Sanguinóé. S1/S2 a védett oldal, egyenként ±60 V specifikációval táplált és táplálatlan állapotban is. A pozitív tápot meghaladó tartós bemeneti feszültségnél az érintett csatorna nyit. A 180 Ω-os sönt hiba közben is a terepi oldalon marad. R2/R4 korlátozza az átkapcsolási áramot, C12 (100 nF) és C13 (10 µF) közvetlenül U4 tápján fogadja a rövid töltésimpulzust. A mérőjel az 5 V-os kapcsoló normál átviteli tartományába esik. TP1 a közös, aktív alacsony hibajel, R36 az 1 kΩ-os felhúzó. A TP1 szervizmérőpont, a jelenlegi kábelkiosztásban a firmware az ADC-tartomány alapján ismeri fel a tartós hibát. [ADG7421F gyártói adatlap, 2., 10. és 11. táblázat, 26–27. oldal](https://www.analog.com/media/en/technical-documentation/data-sheets/adg7421f.pdf)

**Mérési hatás.** C6/C7 100 nF az ADC-oldalon. R34/R35 1 MΩ lehúzó kisüti ezeket leválasztáskor, névleges időállandójuk 100 ms. Nyitás után legalább öt időállandóval a korábbi töltés 1%-ánál kevesebb marad. Egy rövid hibát a mintavétel kihagyhat. Normál üzemben a névleges transzimpedancia 180 × 1 000 000 / (1 000 000 + 180 + 1 000 + 12) ≈ 179,79 Ω. 4/12/20 mA-nél az ADC-n kb. 0,719 / 2,157 / 3,596 V várható. A szerelt panelen külön felvett X/Y meredekség és nullpont tartalmazza ezt a kis eltérést. [Tengelyenkénti kalibrálás](../dolesmero/README.md)

**Adatmegőrzés.** U2 az 5 V-os I²C FRAM, címe 0x50. R5/R6 4,7 kΩ, C8 100 nF.

**Rádió és hajtás.** U3 SN74HCT125D két csatornája a HM-10 TX és PIO1 jelét illeszti. JP2 zárt üzemben, nyitott állásban leválasztja a BLE adóját a soros programozáshoz. R7/R8 1 kΩ / 2 kΩ osztó az ellenkező irányban. Az antenna a panel széléhez kerüljön a választott modul réz- és fémmentes területével. Q1–Q3 jelöltje 2N7002, kapunként 100 Ω soros és 47 kΩ lehúzó. Az alapállapotban nyitott drain hatását az ENA tényleges polaritása határozza meg. K1 motorági tiltása ettől független. R15–R17 10 kΩ felhúzó a három érintkezőn.

## Az első beültetés és a próbapad

1. A konkrét Sanguinón mérd fel a furatokat, a modul alatti alkatrészmagasságot és az elérhető portokat. Az 1:1 nyomaton ellenőrizd a rögzítést, kábelhajlítást és az ISP hozzáférését.
2. Motor és tényleges érzékelő nélkül, áramkorlátos tápról próbáld külön az X/Y bemenetet, majd mindkettőt egyszerre. Közös GND mellett kapjon a jelkapocs +24 V-ot, majd a felső méretezési próbán +30 V-ot. Az áramkorlát engedje elérni a vizsgálati feszültséget (30 V-nál két csatorna összesen kb. 334 mA). Mérd szkóppal az ADC-lábat és a +5L sínt rákapcsoláskor, a TP1 legyen alacsony, a hibás csatorna ADC-je 0,5 s után legyen 0,1 V alatt. Ismételd meg +5L kikapcsolásával és a fennálló hiba alatti újraindítással. Ellenőrizd az MCU adatlap szerinti lábhatárait és a kikapcsolt táp visszatáplálását. Tartós próbán, zárt dobozban hőegyensúlyig ellenőrizd a forrasztási pontok, a nyák és a szomszédos alkatrészek hőmérsékletét. A hiba eltávolítása után ismételd meg a hárompontos árampróbát.
3. Az optobemenetek áramát, polaritását, impulzusidejét és a megszakított motorági táp hatását külön próbán igazold. Aktív 24 V-os végállásjeladóhoz J8 elé új bemeneti fokozat szükséges.
4. A motorvezeték a panelen kívül fusson. Motorjáratás közben mérd meg az ADC zaját, a tápfeszültség ingadozását és a földeltérést a söntök és a Sanguino között. A kábelárnyékolás házoldali csatlakozását a doboz kialakításával együtt tervezd meg.
5. Motor nélkül ellenőrizd a tápokat, majd RS‑232 hurokpróbával a két adatirányt. A 4/12/20 mA-es próbajeleknél mérj 0,72/2,16/3,60 V-ot mindkét söntön. Motorral ismételd meg a próbát, mérd a zajt, a hibás lézerkereteket és a tápsínek minimumát BLE-adás és mozgás közben.

## Huzalozás és ellenőrzési eredmények

A két rézrétegen 610 vezetékszakasz és 28 galvanizált átvezetés készült. A jellemző vonalszélesség 0,20 mm. A +24S, +3V3, IX és IY vezetékek szélessége 0,35 mm. Az alsó oldalon kitöltött GND-rézfelület van az elektronika alatt. A rádió antennája alatt mindkét oldalon tiltott a réz. Az alsó rézrajz az alsó oldal felől látható. [Felső réz és feliratok](felso-rez.svg) · [Alsó réz](also-rez.svg)

| KiCad 7.0.11 ellenőrzés | Eredmény |
| --- | --- |
| Eeschema ERC, a végleges rajzon | 0 hiba, 0 figyelmeztetés. [ERC-jelentés](kele-reva-erc.rpt) |
| DRC, a mentett panel visszaolvasása és a zónák újratöltése után | 0 szabálysértés, 0 bekötetlen pad, 0 footprint-hiba. [DRC-jelentés](kele-reva-drc.rpt) |
| Rajz és panel egyezése | A natív KiCad XML-hálólista azonosító/láb/hálózat hármasai a panel 67 alkatrészének mind a 206 padjára egyeznek. |

A Rev A.3 méretellenőrzése és a furatszámok a [gyártási jegyzékben](gyartas/README.md) találhatók. A fizikai szerelési próba, a tartós 24 V-os félrekötés hőpróbája, valamint a motor és a Bluetooth melletti mérési zaj ellenőrzése még hátravan.

### A mozgó kocsira szerelés

A Leuze lézer az alváz aljára van szerelve. Kábele az alváz furatán át feljön a dőlésmérő szintjére. A Kübler dőlésmérő az alváz felső oldalán, az ezüst platform alatt helyezkedik el. A két kábel a platform közös nyílásán keresztül a dobozba jut, ahol külön tehermentesítés után J1-re (Leuze) és J2-re (Kübler) csatlakozik. A hordozón a MAX3232 az UART1-re illeszti a lézert, a védett X és Y mérőág pedig tengelyenként 180 Ω-os söntön át ad jelet a Sanguino analóg bemeneteire. [A kábelút oldalnézetben](../../../mechanika/kocsi-szenzorkabelek.svg)

A [méretarányos felülnézet](../mechanika/kocsi-panel.svg) a [kocsi AutoCAD-rajzát](../../../mechanika/kele-car.dwg) és a Rev A.3 panelt közös középponttal mutatja. A DWG mértékegysége milliméter. A `Kontur` réteg teljes befoglaló mérete 200 × 100 mm. A középső rész 116 × 100 mm, a két oldalnyúlvány egyenként 42 × 59 mm. A `Perem` rétegen külön 111,3 × 95 mm-es téglalap szerepel. A fényképen látható négyszögletes kábelablak és a négy anya egyértelmű megfeleltetése a DWG elemeinek még helyszíni mérést igényel.

#### B.1 dobozolt kocsipanel

[Huzalozott panel](kele-kocsi-b1.kicad_pcb) · [Kapcsolási rajz](kele-kocsi-b1.kicad_sch) · [Beépítési rajz](../mechanika/kocsi-panel-b1.svg) · [KiCad DRC](kele-kocsi-b1-drc.rpt)

A felső lemez teljes kerülete határolja a beépítést. Felfelé a szerelvény helyigénye szerint választható a dobozmagasság. A dőlésmérő a lemez alatt marad. A 200 × 100 mm-es lemezméret feltételezés. A következő névleges méretek egy központosított, egyenes falú dobozra vonatkoznak.

| Elem | Méret | Szerelési tartalék |
| --- | --- | --- |
| Doboz, fedéllel együtt | 196 × 96 mm kívül | A lemez szélétől körben 2 mm. A fedél, fülek és kábelbevezetések is ezen belül férjenek el. |
| Doboz belseje | 190 × 90 mm | 3 mm-es tervezett falvastagság. A sarokrádiuszok, bordák és fedélcsavarok helyigénye külön ellenőrizendő. |
| B.1 NYÁK | 155 × 84 mm | A végeken 17,5 mm, a hosszú oldalakon 3 mm belső hézag. |
| Panelrögzítés | 4 × Ø3,2 mm | A saroktól mindkét irányban 5 mm-re, 145 × 74 mm-es furatosztás. A rögzítőbakok a dobozhoz tartoznak. |
| Felső szint | 110 × 34 mm szerelési hely | A Sanguino külön kivehető tartón ül a hordozó fölött. J4 és J6 rövid kábelekkel csatlakozik. |

A B.1 a korábban a Sanguinónak fenntartott üres panelsáv helyett a modult felső szintre helyezi. A szenzorillesztők, J1–J8 és a huzalozás megmaradtak. A tartót az antennaterületen kívül kell rögzíteni. A szenzorkábelek a meglévő lemezablakon és a hozzá igazított dobozfenéken át érkeznek. A dobozon belül kapjanak húzásmentesítést. A rövid oldalaknál hagyott sáv és a felső szint használható a kábelívekhez. A külső motorhajtás és a tápegységek mérete nincs benne a panel helyigényében.

A fedél belmagasságát a kiválasztott alsó bakok, a beültetett panel, a csatlakoztatott vezetékek hajlítása, a felső tartó és a Sanguino legmagasabb alkatrésze együtt határozza meg. A lemez méretét, az anyák és az ablak helyét, valamint a csatlakozók hozzáférhetőségét a doboz gyártása előtt a tényleges kocsin kell ellenőrizni. A KiCad 7.0.11 ellenőrzése az újratöltött panelen 0 szabálysértést, 0 bekötetlen padot és 0 tokozási hibát talált. A fent hivatkozott A.3 gyártási ZIP a korábbi panelmérethez tartozik.

#### Alkatrészméretek szerinti elrendezés

Az [1:1 szerelési rajz](../mechanika/kocsi-b1-alkatreszek.svg) az alsó szintet a B.1 panel 67 villamos alkatrészének és négy rögzítőfuratának tényleges KiCad-pozíciójából ábrázolja. Ahol a lábnyomban nincs házkontúr, a rajz a forrasztási felületeket mutatja. A felső szint alkatrészkontúrjai a készlet Eagle-rajzából származnak. A helyi [méretjegyzék](gyartas/README.md) tartalmazza a kiválasztott csatlakozók és IC-k tokrajzait.

Az alábbi XY-koordináták a feltételezett 200 × 100 mm-es lemez bal felső sarkától jobbra és lefelé mérendők. A NYÁK kezdőpontja (22,5; 8) mm. A J1, J2 és J3 középpontja X = 43,5 / 71,5 / 95,5 mm, Y = 16 mm. Mindhárom 16,63 × 7,25 mm-es csatlakozó fölülről dugaszolható. A legkisebb szomszédos házköz 7,37 mm. J7 (96,5; 84) mm-nél, a szemközti sorban van, 24,25 × 7,25 mm-es házzal. Ezeket a csatlakozókat a felső tartó függőleges vetülete szabadon hagyja. J4 és J8 a tartó alatt vannak, kábeleiket a tartó behelyezése előtt kell csatlakoztatni. J6 a J7 felőli oldalon érhető el.

A közös rögzítésű 155 × 84 × 2 mm-es H alakú tartó furatai a hordozó négy furatával egytengelyűek. Lemezkoordinátában X = 27,5 és 172,5 mm, Y = 13 és 87 mm. A 34 mm széles középső sávot két 10 mm széles oldalsín tartja. [Tartó DXF](../mechanika/kocsi-sanguino-tarto.dxf). A Sanguino szerelési zónája a tartón (42,5; 39) mm-től 110 × 34 mm. A beültetett készlet 106,58 × 32,00 mm-es körvonala középre kerül, a tápaljzat a jobb oldali kábelezési sáv felé néz. A készletet szigetelő élmegfogással lehet rögzíteni. Az élmegfogók helyét a tényleges panelen kell ellenőrizni. Az antenna számára kijelölt terület és a tartó éle között felülnézetben 14,5 mm marad.

A javasolt 62 mm-es belmagasság 3 mm-es fenékkel és fedéllel 68 mm külső magasságot ad. A belső fenéktől mérve 6 mm-es alsó bakon a hordozó felső síkja +7,6 mm. A felső tartó alsó síkja +34 mm, a hordozó fölötti szabad köz 26,4 mm. A Sanguino 4 mm-es szigetelő távolsággal és feltételezett 1,6 mm-es panellel +41,6 mm felső NYÁK-síkra kerül. A fedél alatt innen 20,4 mm áll rendelkezésre. A fizikai próbán ellenőrizni kell a dugaszolt J4/J8 kábelmagasságát, az ISP-dugót, a kábelíveket, a fedél belső bordáit és a BLE adapter tényleges alakját. Ha a próbán nagyobb magasság szükséges, a tartó és a fedél függőleges pozíciója módosítható a megengedett alapterületen belül.

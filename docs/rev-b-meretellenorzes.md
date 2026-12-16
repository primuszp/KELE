# KELE rev B · KiCad és beépítési méretek

2026. december 16. · Az `1e47465` állapot felülvizsgálata és a javított rev B visszaellenőrzése. [C.1 NYÁK](../elektronika/kicad/kele-c1.kicad_pcb) · [P1 NYÁK](../elektronika/tap-radio/kele-p1.kicad_pcb) · [Rendszerrajz](../elektronika/rendszer/kele-rendszer.kicad_sch) · [Kocsi STEP](../mechanika/kocsi-3d/KELE-kocsi-rev-B.step) · [Adatlapok](../elektronika/adatlapok/README.md)

**A C.1 és a P1 közös furatkiosztása változatlan.** A P1.C1 és U2 gyári lábosztása átkerült a tervbe. A fedél levétele után a J9 felülről elérhető. A vizsgálat a KiCad-fájlokra és a belőlük exportált testekre terjedt ki. Helyszíni mérés és tényleges dugópróba még nem történt.

![Felülnézet a közös rögzítőfuratokkal és a J9 helyével, mellette a doboz és a két panel magasságai](rev-b-meretlanc.png)

## J9 és a javított panelgeometria

A J9 tüskesor maradt a C.1 eredeti helyén. A P1 külső élén X = 144–162, Y = 8–23 mm között 18 × 15 mm-es kivágás készült R2 belső sarkokkal. A híd a kivágás mögött Y = 23–33 mm között fut. A nyílás a fedél levétele után a P1 és a kábelek bontása nélkül használható.

Az ellenőrzéshez választott [MECH22 próbatest](../mechanika/kocsi-3d/modellek/J9-isp-probatest.step) keresztmetszete **12 × 14 mm**, a középpontja (153,73 · 14,46) mm. A hat Ø1,2 mm-es próbafurat a 2 × 3 tűnek felel meg. A [beépítési képen](../mechanika/kocsi-3d/j9-illesztes.png) a sötét pont az 1-es tűt mutatja. A próbatest feltételezett befoglaló. A tényleges ISP dugó típusa nincs megadva.

| A függőleges behelyezés teljes útja a nyitott dobozban | Legkisebb távolság |
| --- | ---: |
| P1 hordozó | 1,54 mm |
| Doboz belső oldalfala | 2,46 mm |
| W01 tápkábel | 3,14 mm |
| U5 foglalat | 3,27 mm |
| W08 kábel az új íven | 4,82 mm |
| Jobb felső rögzítő alátétje | 4,97 mm |

## Gyártás előtti ellenőrzések

| Hely | Ellenőrzött eltérés vagy kockázat | Következő lépés |
| --- | --- | --- |
| **P1.C1** | A [Panasonic FC, 8. PDF-oldal](../elektronika/adatlapok/panel/panasonic-fc.pdf) EEUFC1H220 sora szerint a ház Ø5 × 11 mm, a lábosztás 2,00 mm. Az új Ø0,8 mm furatok középpontja (51,5 · 42) és (49,5 · 42) mm. A STEP modellben a testmagasság 11 mm. | A Ø6,3 / 2,5 mm-es régi lábnyomot helyi P1 lábnyom váltotta. Ellenőrizni kell a valódi példány polaritását és magasságát. |
| **P1.U2** | A [Microchip MCP1700, 1. és 23–24. oldal](../elektronika/adatlapok/panel/microchip-mcp1700.pdf) TO-92 rajzán az osztás 0,050″ = 1,27 mm. A három furat X = 29,73 / 28,46 / 27,19, Y = 48 mm. A lábsorrend GND, IN, OUT. | A Ø0,85 mm-es furat és az 1,06 × 1,50 mm-es pad esetén a névleges minimális gyűrűszélesség 0,105 mm. A gyártási tűrést külön ellenőrizni kell. |
| **C.1 alatti hely** | A dobozfenék Z = 9–12 mm, a C.1 alsó síkja 15 mm. A 3 mm-es lábkinyúlás már eléri a feneket. A modellben Y1 alatt 1,495 mm, U5 foglalata alatt 0,815 mm marad. A 8 mm magas csapvégek és a dobozfenék között 1 mm a rés. | Mérni kell a legmagasabb kötést, a beültetett panel forrasztási oldalát és a fenék síklapúságát. A tényleges lábvégek, a forrasz és a tűrések együtt férjenek el. |
| **C.1.J9** | A függőleges út a modellben szabad. | Próbáld be a saját kábel dugóját a húzásmentesítővel együtt. |
| **P1.F2/F3** | A [372 adatlap 2. oldalán](../elektronika/adatlapok/panel/littelfuse-372.pdf) a 250 és 315 mA sorokhoz AC megszakítóképesség tartozik. A rendszerben megkövetelt legalább 32 V DC és a telep zárlati árama melletti megszakítás nincs igazolva. | Kell gyártói DC igazolás vagy megfelelő DC betét. Az F4-gyel való együttműködést és az F3 indulási terhelését külön ellenőrizni kell. |
| **P1.D2, F2, F3, U1** | A [SMBJ28A, 2. oldal](../elektronika/adatlapok/panel/littelfuse-smbj.pdf) üzemi zárófeszültsége 28 V, letörése 31,1–34,4 V, maximális szorítófeszültsége 45,4 V a 13,3 A-es adatlap szerinti impulzusnál. A [TSR 1-2450, 1–2. oldal](../elektronika/adatlapok/panel/traco-tsr1.pdf) bemeneti tartománya 6,5–36 V, a két szenzor üzemi felső határa 30 V. | A TVS adata önmagában nem igazolja a teljes ág védelmét. Ellenőrizni kell az A1 korlátozását, a tényleges tranziensalakot és az egyes fogyasztók megengedett csúcsértékeit. A 45,4 V adatlapérték, nem mért kocsifeszültség. |

Az F3 tervezett 315 mA értéke a KELE becsült részterheléséhez tartozik. A TRACO az 5 V-os modellhez 1,6 A lassú bemeneti biztosítót ajánl. Ez az adat nem indokolja az F3 önálló növelését a közös, 0,5 A-re tervezett F4 mellett. [Energiaellátás és kábelek](akkumulator-es-kabelkoteg.md)

## A kocsi méretlánca

Minden méret mm-ben értendő. A [felfogatórajz](../mechanika/felfogato.pdf) szerinti felső lemez bal felső sarka az origó, X jobbra, Y lefelé, Z felfelé nő. A C.1 KiCad-fájlban a kocsikoordináta (185 − X, 105 − Y), a P1-ben közvetlenül (X, Y). Az önálló STEP-ben a kocsikoordináta (X, −Y, Z + 15). Az alábbi hézagok statikus testtávolságok, gyártási tűrések nélkül.

| Ellenőrzés | Rajz és modell összevetése |
| --- | --- |
| Felfogató | 200 × 100 × 4. A négy csap középpontja X = 50 és 150, Y = 10 és 90. A rajzon Ø14 az alátét, a modellen Ø6,4 a feltételezett furat. A [nyomtatási sablon](../mechanika/kocsi-c1-illesztes-1-1.pdf) vektorgeometriájában az osztás 100 × 80. Nyomtatáskor 100% méret és 100 mm-es kontrollmérés szükséges. |
| Közös panelbakok | Mindkét panel 155 × 84, a négy Ø3,2-es furat X = 23 és 168, Y = 13 és 87. Az osztás 145 × 74. Mindkét panelen azonos helyen van H1–H4 a kocsikoordinátákban. A dobozfenék furatai Ø3,1-esek. A doboz négy talpa külön, X = 16 és 184, Y = 10 és 90 helyen áll. A felső lemezen ezeken a helyeken nincs rögzítőfurat. A doboz végleges rögzítése nyitott. |
| Magasság | C.1 alsó sík 15, felső névleges sík 16,6. Távtartó 25, P1 alsó sík 41,6, felső névleges sík 43,2. A fedél belseje 70. Az exportált hordozótestek vastagsága külön-külön 1,51, a KiCad névleges rétegrend 1,60. Ezért a két hordozótest között mért 25,09 helyett a távtartó vállai közötti 25,00 a szerelési méret. |
| Fedél és dugók | A P1 fölötti névleges tér 26,8. A [JST VH rajz, 1. oldal](../elektronika/adatlapok/panel/jst-vh.pdf) szerint az álló J1 bedugva kb. 16,5 magas, az új STEP is ezt a méretet adja. A J2 és J3 bedugva 9,8, a J4 8,0 magas. J1 fölött kb. 10,3 marad a vezetéknek a fedélig. A W02 felső kábelívénél a modellben 6,10 a hézag. |
| W03, Leuze | A felső ablak középpontja (122,5 · 65), mérete 25 × 20 R5. A C.1 marása 28 × 23 R6,5, koncentrikus. Az alsó Ø15 furat közepe (119,5 · 72,5), ezért a vezeték megtörés nélküli útját próbálni kell. A [Leuze 4.1 ábra](../elektronika/adatlapok/leuze-odsl8-muszaki-leiras.pdf) 48 × 15 × 38 házmérete és 24-es furatosztása egyezik a befoglalóval és az alváz furatpárjával. A modellben az érzékelő tömör test, az M4 menetek és a forgatható M12 teljes helyigénye nincs kidolgozva. |
| W04, Kübler | Középpont (155 · 51), Ø10 lemez és dobozfenék, Ø12 panel. Az [IS40 rajz, 2. PDF-oldal](../elektronika/adatlapok/kuebler-is40.pdf) és a STEP háza 60 × 30 × 20. A két Ø5,5 fül és az alsó lemez két Ø4,5 furata közös tengelyű, (80,5 · 30,5) és (129,5 · 11,5), eltérésük 49 × 19. A C.1 furatának jobb széle X = 161, éppen a P1 kivágásának vetületi határa. A kábel a két panel között fordul el. Csak a szabad kábelvég átfűzésével számoltunk. |
| W07, szalag | Középpont (103,7 · 32), X × Y irányban 10 × 40 a lemezben és a dobozfenékben, 12 × 42 a C.1-en. A szalagtest legkisebb távolsága a felső lemeztől 3,59, a dobozfenéktől 4,00, a C.1 hordozójától 5,00, a Kübler házától 2,30. A középhelyzetben számolt oldalankénti 4 mm helyi érték. Az íven ennél kisebb a rés. |
| U5 és W07 | A C.1 saját koordinátáiban a foglalat szerelési határa (F.CrtYd) X = 75,0, a marás széle X = 75,3. A 0,30 a szerelési határra vonatkozik. A rajzolt test (F.Fab) X = 74,65-ig ér, így 0,65 marad. A STEP foglalata és a marás széle között 111,47 − 109,70 = 1,77 van. A tényleges foglalathoz cikkszám és mérés kell. |
| W01 és W08 | A jobb oldalfal két Ø12 nyílásának Y helye 14 és 31, a modellezett kábelek tengelymagassága 46 és 32. A tömszelencék anyájának, az élvédelemnek és a hajlításnak a helyigénye még próbálandó. |

**A mozgó kocsi és a hajtás határa.** Az önálló STEP befoglalója 226 × 100 × 153,7 a kiálló részekkel együtt. Az [összeállítási KiCad-projekt](../mechanika/kocsi-3d/kele-kocsi.kicad_pcb) a sínpárt és a fix szerelvényeket is mutatja. A gerendavégi M1 motor, a tárcsa és a tartó részletes illesztése egyikből sem igazolható. A [motor rajzi méretei](../elektronika/adatlapok/README.md#m1-azonosítása) alapján külön kell felmérni a tengelyvonalat, rögzítést és a szíj síkját.

## Villamos összevetés

A KiCad 10.0.8 `sch erc` futása mindhárom rajzon 0 hibát és 0 figyelmeztetést adott. A `pcb drc --refill-zones --schematic-parity` a két panelen 0 szabálysértést, 0 bekötetlen padot és 0 kapcsolás–panel eltérést jelzett a projekt aktuális szabályaival. A C.1 273, a P1 47 számozott padot tartalmaz. A kapcsolási rajzok és a panelpozíciók cikkszámai egyeznek. A két panel és a kocsi 211 modellhivatkozása helyben feloldható a KiCad 10 könyvtárával. A kocsiprojektben a C.1 mind a 88 lábnyomának elhelyezése és tájolása megfelel a 180°-os átfordításnak, a padszámok, helyi padközéppontok, furatok és hálózatnevek is egyeznek. A 748 vezetősávszakasz és 88 átvezető furat azonos a koordináta-transzformáció után. A kiinduló és az új kapcsolási rajzok összehasonlítása mindhárom rajzon változatlan láb–hálózat hozzárendelést adott.

**A rendszerrajz egyszerűsítései** miatt a gyártási kábeljegyzéket a [bekötési táblázattal](bekotes.md) együtt kell olvasni.

- B1 és B2 szimbólumáról is hiányzik az M12/5. A Leuze 5-ös teach ér a 3-assal közös 0 V-ra kerül. A Kübler 5-ös ere külön szigetelendő, a 0 V nullázást vált ki. Ezeket a különbségeket az ERC nem érzékeli.
- A rendszerrajz V5 néven együtt mutatja az X2/3 és X3/3 logikai tápot és az X4/1, 3, 5 hajtásjeleinek pozitív ágát. A C.1-en J3/3 a +5L, a J7 páratlan érintkezői az RT1 utáni +5D hálózathoz tartoznak. A kábelezésben meg kell őrizni az RT1 leválasztását.
- W02 és W05 lábsorrendje megfelel a két panelnek. A rádió felé a J5/4 osztott jel a P1.J3/4-re, onnan az U3 pufferen keresztül a P1.J4/4-re jut. W08 esetén a J8/3 és /4 csak a dugóban marad üresen. A panelen /3 a PB1 tartalékbemenet, /4 GND.

### Alkatrészrajzok és lábnyomok

Az oldalszámok a [C.1](../elektronika/adatlapok/c1.md) és [P1](../elektronika/adatlapok/p1.md) helyi PDF-jeire vonatkoznak. A tokrajz összevetése nem helyettesíti a forrasztási technológia minősítését.

| Pozíció | Vizsgált adat és eredmény |
| --- | --- |
| C.1.U1 | MAX3232, 6. és 15. oldal, S16+1. A [21-0041](../elektronika/adatlapok/panel/maxim-21-0041.pdf) szerint 1,27 az osztás, 3,9 × 9,9 a névleges test. Egyezik. A [90-0097](../elektronika/adatlapok/panel/maxim-90-0097.pdf) 1,98 × 0,53 padot és 4,93 sorközt ajánl. A javított lábnyom ezeket a méreteket alkalmazza. A VP és LASER_TX nyomvonal, valamint a GND átvezetés helye is módosult. |
| C.1.U2, U3 | MB85RC256V 2., 16–17. oldal, 150 mil SOP-8, 3,90 × 4,90, 1,27 osztás. MC74VHCT125A 2. oldal, [751A rajz](../elektronika/adatlapok/panel/onsemi-751a.pdf), SOIC-14, 1,27 osztás. A két használt OE alacsony, a két tartalék magas. Az U3 új padja 1,18 × 0,58, a külső szélek távolsága 6,50. |
| C.1.U4 | ADG7421F, 13. és 30. oldal. S1/S2 a két védett bemenet, D2/D1 a 9/10-es kivezetés. A 10 pad és a 0,5 osztás egyezik. Az új CP-10-16 modell tíz külső érintkezőt tartalmaz, középső fémezés nélkül. A test 2 × 3, a teljes magasság 0,75. |
| C.1.U5, Y1 | ATmega 16–17., 44. és 456. oldal. DIP-40, osztás 2,54, sortáv 15,24. Y1 2–3. oldal, 2 × 2,5 osztás, középső láb GND. A Murata külső lábai felcserélhetők, ilyenkor a kezdeti tűrés ±0,55%. A névleges test 5,5 × 3,5 × 6,5. A 6,5 × 4,5 × 7 maximális befoglaló a korábbi helyen a C14-be ért. Az Y1 középpontja most (133,06 · 19,60) a kocsin. A legnagyobb test és a modellezett C14 között 0,95 marad. |
| C.1.U6, D1–D2, Q1–Q3 | LM4040-N 4. és 77–79. oldal, DBZ 1 = AREF, 2 = GND, 3 szabad. BAV99 2. és 6. oldal, 1 = GND, 2 = +5L, 3 = jel. 2N7002 1. és 8. oldal, 1 = G, 2 = S, 3 = D. A sorrendek egyeznek. |
| C.1 csatlakozók | Phoenix 1803442 és 1803468, 1–2. oldal, osztás 3,81, furat Ø1,20. Samtec TSW, 1–2. oldal, osztás 2,54. A tényleges ellenpárok és a kábelkivezetés hiányoznak a végleges méretvizsgálathoz. |
| P1.U1, U3 | TRACO TSR 1, 4. oldal, 2 × 2,54 osztás, 1 = bemenet, 2 = GND, 3 = kimenet. SN74LVC1G17, 3. és 40–42. PDF-oldal, DBV sorrendje NC, A, GND, Y, VCC. Mindkettő egyezik. |
| P1.J1–J4 és F2/F3 | A JST adatlapok 1. oldalán megadott osztás és furattartomány alapján a VH 3,96 / Ø1,70, az XH 2,50 / Ø0,95, a PH 2,00 / Ø0,75 megfelelő névleges érték. A Littelfuse 560 foglalat 5,08 osztású. A két foglalat második furatának 0,01 mm-es keresztirányú eltérését megszüntettük. |

## Ellenőrzési határok és helyszíni próba

Az Open CASCADE 8.0.1 segítségével a STEP szilárdtestek befoglalóit, furattengelyeit, kijelölt hézagait és metszéseit vizsgáltuk. A kábelek a csatlakozóknál belenyúlnak a jelképes dugótestekbe. Az U5 és a foglalat modellje szintén átfed, ezért az összeállításból nem következik teljes ütközésmentesség. A teszt nem tartalmazott új teljes pályás mozgásszimulációt, hőpróbát vagy fizikai szerelést.

1. A lemezen mérd vissza a csapokat, az ablakot, az alsó és felső furatok egymáshoz viszonyított helyét, valamint a doboz rögzíthetőségét. A W04 és W07 lemezkivágása továbbra is javaslat.
2. Próbáld be a P1.C1, U2 és a C.1.U5 tényleges példányát. Ellenőrizd a rövidre vágott lábvégek helyét a dobozfenéknél, a csatlakoztatott ISP kábelt és a lezárt fedelet.
3. Az élvédőkkel, dugókkal és húzásmentesítéssel együtt ellenőrizd a W01, W07 és W08 hajlását a teljes úton. Mérd fel a motor, a szíjtárcsa és a végálláskapcsolók rögzítését és útját. A hajtásos próbát a [rendszer átvételi feltételeihez](rendszerterv.md#integrációs-átvétel) kösd.

# A KELE mérőkocsi beépítése

**Archív: rev B (C.1 + P1) beépítés.** A jelenlegi rev C kocsi leírása: [mechanika/kocsi-3d](../../../mechanika/kocsi-3d/README.md).

[A két panel és a STEP-modell méretellenőrzése](../meretellenorzes.md) · [Alkatrész-adatlapok](../../../elektronika/adatlapok/README.md)

[A mozgó mérőkocsi önálló STEP-összeállítása, rev B](kele-kocsi-rev-b.step) tartalmazza az alvázat, a görgőket, az érzékelőket, a kábeleket és a fedeles elektronikadobozt a két panellel. A 4 m-es sínpár és a gerendára rögzített szerelvények a teljes KiCad-összeállításban tekinthetők meg. A rajzi és a próbabeépítési méretek eredetét alább részletezzük.

A [KiCad-összeállítás](kele-kocsi.kicad_pro) paneljét a NYÁK-szerkesztőben megnyitva a **Nézet → 3D megjelenítő** paranccsal forgatható a kocsi. A beépítési projekt a huzalozott C.1 rev B panelt, a P1 rev B alkatrészekkel, padokkal és feliratokkal exportált STEP-modelljét és a mozgó kocsi mechanikáját tartalmazza. A fedél alaphelyzetben rejtett. A MECH5 footprint 3D-modelljén a megjelenítést bekapcsolva zárható a doboz. A normál alkatrészmodelleket a KiCad 10 3D-könyvtára biztosítja.

- [Rev B panelszendvics a nyitott kocsin](kocsi-rev-b.png) · [Az alsó C.1 rev B önálló beültetése](c1-rev-b.png). A korábbi állóképek a rev A beépítését dokumentálják.
- [A teljes gerenda, a két túlfutáskapcsoló, a HOME és a kocsi rámpája](gerenda-vegallasok.png)
- [A nyitott kocsi KiCad-felülnézete a kábelcsatlakozásokkal és a MAX3232 helyével](csatlakozok-felulnezet.png)
- [Rev B beépítési PDF, a 4. oldalon a J9 ISP tüskesorral és az 1-es láb jelölésével](kocsi-es-beultetes.pdf)
- [Rev B alkatrésztérkép rétegenkénti réznézettel és közvetlen J9 / MISO kijelöléssel](aramkori-elrendezes.html)
- [C.1 villamos forrásprojekt](../fopanel/kele-c1.kicad_pro) és [P1 villamos forrásprojekt](../tap-radio/kele-p1.kicad_pro). A villamos módosítások és a gyártási export ezekből készülnek. A beépítési projekt a két panel jelen állapotának pillanatfelvétele.
- [Rendszer-kapocsrajz a rev B kocsival](rendszer-kapocsrajz-rev-b.pdf). A mai, rev C-s [kapocsrajz](../../../elektronika/rendszer/kele-rendszer.pdf) és [kábeljegyzék](../../../docs/akkumulator-es-kabelkoteg.md).

## A méretek értelmezése

A felülnézet origója a felső lemez bal felső sarka, az X jobbra, az Y lefelé nő. Z = 0 a felső lemez felső síkja. A felső lemez 200 × 100 × 4 mm, a négy alátét középpontja X = 50 és 150, Y = 10 és 90 mm. Az alátét külső átmérője Ø14 mm. A csap és a hozzá tartozó átmenőfurat tényleges átmérője mérendő. A modellben Ø6,4 mm-es próbafurat szerepel. [Felfogatólemez méretrajza](../../../mechanika/felfogato.pdf)

| Elem | Felülnézeti és magassági elhelyezés, mm |
| --- | --- |
| C.1 | X = 18–173, Y = 8–92. Alsó panelsík Z = 15, alkatrészek felfelé. |
| P1 | X = 18–173, Y = 8–92. A P1 alsó síkja Z = 41,6, alkatrészoldala Z ≈ 43,2. A négy M3 × 25 mm-es távtartó a C.1 H1–H4 furataival egy tengelyben áll, X = 23 és 168, Y = 13 és 87 mm. A fedél belső síkja Z = 70. |
| W01, táp | A jobb oldalfalon X = 198, Y = 14, Z = 46. A tömszelence helye és Ø12 mm-es falnyílása szerelési javaslat. A kábel a hátsó híd felől, a kivágás felett jut a felfelé néző P1.J1 csatlakozóhoz. |
| W03, lézer | A meglévő 25 × 20 mm-es nyílás közepe X = 122,5, Y = 65. Innen a C.1.J1 csatlakozóra fut. A lézer az alsó lemez alján van. |
| W04, dőlésmérő | A külön próbafurat közepe X = 155, Y = 51. A fémlemezen Ø10, a NYÁK-on Ø12. Csak a kábelvég jut át, majd a C.1.J2-be csatlakozik. |
| W07, hajtásvezérlő szalag | Alulról, a rugó és a lánc felől érkezik. X = 103,7, Y = 32 középpontú 40 × 10 mm-es próbarés a fémlemezen és a dobozfenéken, 42 × 12 mm-es marás a NYÁK-on. A szalag közvetlenül a szomszédos J7-en végződik. Próbaszélessége 32 mm. |
| W08, érintkezők | Külön, két érpáros lánctűrő körkábel a rögzített érintkezőkapcsoktól a C.1.J8-ig. Önálló tömszelence a jobb oldalfalon, X = 198, Y = 31, Z = 32 mm. A P1 alatt a hátsó peremnél kerüli meg a szalagot. A modellben a köpeny Ø5,4 mm, a fal próbafurata Ø12 mm. A tömszelence, a furat és a hajlítási sugár a tényleges kábelhez méretezendő. |
| Helyi kábelek | W02 a P1.J2 és C.1.J3 közötti tápelosztás, W05 a C.1.J5 és P1.J3 közötti UART-köteg, W06 a P1.J4 és a külön HM-10 hordozó közötti kapcsolat. |

## A J9 elérése

A doboz fedelét kell levenni. A P1 panel és a négy távtartó a helyén marad. A panel szélén a **J9 ISP >** felirat mellett van a 18 × 15 mm-es, R2 sarkú nyílás. A W08 elkerüli a dugó útját, a W01 a kivágás mögött halad. A J9 középpontja a felső lemezhez képest (153,73 · 14,46) mm, az 1-es tű (MISO) helye (155 · 17) mm.

![A J9 helyén sárga próbatest, a jobb felső csavar mellett](j9-illesztes.png)

A [12 × 14 mm keresztmetszetű próbatest](modellek/j9-isp-probatest.step) a KiCad beépítési projekt **MECH22** elemén kapcsolható be. Alaphelyzetben a fedéllel együtt rejtett. A sötét pont az 1-es tű helyét jelöli. A zárt kocsi önálló STEP-je a fedelet tartalmazza, a próbatestet kihagyja. A kivágás pereménél a központos próbatest mellett 1,54 mm a legkisebb névleges hézag. A valódi dugó és húzásmentesítő méretét a készleten ellenőrizni kell.

## Panelrögzítés

A négy közös csavartengely téglalapja 145 × 74 mm. Az alsó menetes bakba a távtartó alsó M3 csapja csavarodik, a hatszögletű váll a C.1-et fogja le. A P1 a távtartók felső vállán fekszik, felül M3 csavar és alátét szorítja hozzájuk. A P1 leszerelése után a C.1 a helyén marad. A 155 × 84 mm-es [P1 panel](p1-rev-b.png) fő kivágása alul 76 mm széles, belső sarkain R3 lekerekítéssel. A jobb felső részen a híd a J9 mögött halad. A J7, J1, J2 és J3 dugói a kivágás felől hozzáférhetők. Az alsó és a felső NYÁK egymás felé néző felülete között névlegesen 25 mm van. [Beépített panelek](panelszendvics.png) · [Felülnézet](felulnezet.png)

## Az alsó váz forrása

A [kele-car.dwg](../../../mechanika/kele-car.dwg) modellterének **Kontur** rétege 12 egyenesből álló, zárt körvonalat tartalmaz. A sárga lemez ezt a profilt kapta. Befoglalója 200 × 100 mm, közepén a teljes szélességű szakasz 116 mm hosszú. A két vég 42 mm hosszan 59 mm szélesre keskenyedik. A négy görgő helyén így 42 × 20,5 mm-es sarokkivágás adódik. A STEP-modellben a **Perem** réteg kilenc köre szerepel, nyolc Ø4 és egy Ø15 mm-es furatként. A síkrajzot a felső lemez befoglalójának közepéhez igazítottuk, a lézer kábelnyílását a meglévő felső ablak alá tájolva. Az archív alsó és a jelenlegi felső csaphelyek pontos regisztrációja a fizikai kocsin ellenőrizendő. [Alsó kocsi érzékelőkkel](../../../mechanika/kocsi-3d/also-kocsi.png)

A Leuze helyét a **Leuz ODSL** réteg 48 × 15 mm-es befoglalója adja. A ház a sárga lemez aljára simul, optikája lefelé néz, kábele az alsó Ø15 mm-es nyílástól a felső 25 × 20 mm-es átvezetéshez hajlik. A Kübler IS40 60 × 30 mm-es szerelési felületével a sárga lemez felső síkján fekszik. Az M12 csatlakozó a rugó felőli vég irányába néz. A két átlós rögzítőhely tengelyének eltérése 49 × 19 mm. Az érzékelő két Ø5,5 mm-es füle alá a modellben két új Ø4,5 mm-es M4 átmenőfurat került, az archivált furatokon felül. A dőlésmérő beállítása és a furathelyek helyszíni megerősítésre várnak. [Kübler méretrajz, 2. oldal](../../../elektronika/adatlapok/kuebler-is40.pdf)

A csatlakozódugók, a görgők, a szíjleszorító, a rugó és a sínrészlet szerelési alakját az építési képek alapján közelítettük. Az alsó lemez 4 mm-es vastagsága és Z = −38 mm-es felső síkja szerelési feltételezés. A 32 mm széles próbaszalagnak a 40 mm-es nyílásban középhelyzetben oldalanként 4 mm jut az élvédő felszerelése előtt. A statikus testvizsgálat szerint a P1 és a távtartók elkerülik a három feljövő kábelt, a Kübler háza és a szíjleszorító között marad hely. A csapátmérők, a tényleges dugómagasság és a mozgó szalag hajlítása szerelési próbát igényel. [Építési fotó](../../prototipus/kepek/2017-epites/20170106-120543749-ios.jpg) · [1:1 beépítési sablon](kocsi-c1-illesztes-1-1.pdf)

## Kapcsolók és működtetőrámpa

A sínpár 4000 mm-es modellhossza az archív [KELE vázrajz](../../prototipus/dokumentumok/kele-vazrajz.dwg) Gerenda rétegéből származik. A kocsi a bal referencia közelében áll, a hajtásdoboz helyét a jobb végre vettük fel. Az X irány a jobb vég felé mutat.

| Test a KiCad-modellben | Hely és szerep |
| --- | --- |
| MECH16 | A sárga kocsilemez aljára csavarozott, kétirányú rámpa. A görgő vonala Y = 38 mm, a rámpa szélessége 10 mm, a felső rögzítés két javasolt M3 csavarja X = 59 és 157 mm helyen van. |
| MECH17 · S2 | Bal túlfutás, a bal végkereszttartó konzolján. A görgő a sín bal végétől 105 mm-re áll. |
| MECH18 · S5 | Bal HOME, az S2-vel közös konzolon. A görgő a bal végtől 147 mm-re áll, így balra haladva 42 mm-rel az S2 előtt éri el a rámpa. |
| MECH19 · S3 | Jobb túlfutás a jobb végkereszttartó konzolján. A görgő a jobb végtől 78 mm-re áll. |
| MECH20 | Két mechanikus ütköző és a két rövid belső kapcsolókonzol. A konzolok végkereszttartónként két M4 átmenőcsavarral foghatók fel. A kapcsolók helyét hosszlyukakban lehet finomítani. |
| MECH21 | A meglévő sínperem alatt bilincsekkel vezetett fix kábelköteg és a hajtásdoboz helyigénye. |

A bal oldali hajlított konzol mindkét kapcsolót alátámasztja, a jobb oldali csak az S3-at. A konzolok a kereszttartók kocsi felőli oldalára kerülnek. A gumibak külön sávban a sárga lemez merev végének támaszkodik. A három kapcsoló görgője ugyanazt a rámpát követi. A lézer optikai ablaka az ellenkező oldal felé esik (Y = 68–76 mm). A kapcsolóvezetékek a helyi konzolokról a sínperem alatti fix köteghez futnak.

**Szerelési próbaméretek.** A tervezett görgőút 6 mm. A 164 mm hosszú sík rámpaszakasz mindkét mechanikus végütközőnél benyomva tartja az adott túlfutáskapcsolót. A modellezett alsó lemez, kerekek, szíjfeszítő, érzékelők és kocsialji kábelek befoglalóinak teljes hosszirányú mozgástartományát ellenőriztük az új rögzített testekkel szemben. A konzol alsó síkja Z = −87 mm, 6,3 mm-rel az optikai ablak síkja alatt, a sugár útjától oldalra. A végkereszttartók és a kapcsolók befoglaló modellek. A végleges furatokhoz mérni kell a keresztkötések kialakítását, a szíj visszatérő ágának és a szíjtárcsának a helyét, a konzol alatti szabad magasságot, a kapcsoló megengedett és kényszernyitási útját, továbbá a gép tényleges kifutását mindkét irányban.

A mozgó kábelvezetés három önálló kábelt visz át a fix és mozgó rész között: W01 műszertáp, W07 hajtásjelek, W08 HOME és K1 állapot. A modell a kocsivégi belépéseket és a fix kapcsolóvezetékek helyét mutatja. A teljes kábelvezető lánc és a hajtásvégi szíjtárcsa méretezése helyszíni felmérést igényel.

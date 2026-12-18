# C.1 · Bekötés és jelszintek

> **Rev C:** a leírás a rev B elnevezéseit (C.1 főpanel, P1 táppanel, W02/W05/W06) használja. A kocsi elektronikája ma az egypaneles [rev C](../elektronika/rev-c/DESIGN.md): a J1, J2, J7, J8, J9 és a W03, W04, W07, W08 változatlan, a P1 és a W02/W05/W06 elmaradt, a betáp a W01-en a J24-re érkezik.

A sorszámok a panel 1-es padjától indulnak. Az M12 betét számozását a szenzor csatlakozórajza adja meg. A Leuze színei a KELE eredeti kábelének kézzel feljegyzett erei. **A bekötés kizárólag az M12 lábszáma szerint történjen.** A gyári Leuze KB-448 kábel színei mások (1 fehér, 2 barna, 3 zöld, 4 sárga, 5 szürke, 6 rózsaszín, 7 kék, 8 piros): ilyen kábellel a „piros = +24 V” szabály a tápot az RS-485 Tx− érre kötné. A színeket csak folytonosságméréssel szabad a lábszámokhoz rendelni. [Kapcsolási rajz](../archiv/rev-b/kicad/kele-c1.pdf)

| Panel | Kábel és funkció érintkezősorrendben | Illesztés |
| --- | --- | --- |
| J1 Leuze | 1 +24S → M12/1 piros · 2 GND → M12/3 fekete és M12/5 zöld (teach) · 3 ← M12/6 sárga, szenzor Tx · 4 → M12/2 fehér, szenzor Rx | Bipoláris RS-232 ↔ U1 MAX3232 ↔ 5 V-os UART1. Szenzor Tx → PD2/DIP16, PD3/DIP17 → szenzor Rx (JP1 nyitva). A gyártó előírása szerint a teach-bemenet üzemben 0 V-on van: a zöld ér a feketével közös ikerérvéghüvelyben kerül a J1/2-be. M12/4 (PNP kapcsolókimenet), M12/7–8 (RS-485) szigetelve. |
| J2 Kübler | 1 +24S → M12/1 barna · 2 GND → M12/3 kék · 3 ← M12/4 fekete, X · 4 ← M12/2 fehér, Y | Tengelyenként 4–20 mA → 180 Ω eredő → védett analóg bemenet. X → PA0/DIP40, Y → PA1/DIP39. Szürke M12/5 teach ér külön szigetelve: 0 V-ra érve a szenzor a kimenetét 0°-ra állítja (nullpont-állítás). |
| J3 táp | 1 biztosított +24S · 2 közös 0 V · 3 szabályozott +5L · 4 szabályozott +3V3 | A rövid táphám a kocsi P1.J2 csatlakozójáról érkezik. A 24 V a szenzorokhoz, az 5 V a logikához, a 3,3 V a rádióhoz kerül. A motor tápja külön ágon fut. |
| J5 BLE | 1 +3V3 · 2 GND · 3 modul TX · 4 modul RX · 5 PIO1 | TX és PIO1 → 5 V-os VHCT125A → PD0 és PB3. PD1 → 1 kΩ/2 kΩ osztó → P1 U3, 3,3 V-os LVC puffer → modul RX. A kiosztás a KELE-adapteré. |
| J7 meghajtó | 1 PUL+ · 2 PUL− · 3 DIR+ · 4 DIR− · 5 ENA+ · 6 ENA− | A páratlan kapcsok a +5D sínen vannak, amelyet az RT1 PTC (100 mA tartóáram) választ el a +5L logikai tápról. PD5, PD6, PD7 MOSFET-en át húzza le a megfelelő negatív kapcsot. Az 5 V-os közös anódos üzem, a bemeneti áram és az ENA polaritása a konkrét meghajtón igazolandó. |
| J8 üzemi visszajelzések | 1 HOME · 2 GND · 3–4 üres a dugóban · 5 K1 visszajelzés · 6 GND | Potenciálmentes érintkezők, csatlakozóoldalon 2,2 kΩ felhúzással (kb. 2,3 mA érintkezőáram) és BAV99 bilincsdiódával. 4,7 kΩ soros ellenállás és 10 nF szűrés után HOME a PB4/DIP5, K1 a PB2/DIP3 bemeneten. A panel PB1/DIP2 bemenete tartalék; a J8/3 közvetlenül, bilincsdióda és RC-szűrő nélkül jut rá, ezért külső vezeték csak a HOME-éval azonos védelem beépítése után köthető rá. A helyi STOP külön hardveres ágon tiltja a hajtást. |
| J10 Hall-végállások (rev C) | 1 +5L · 2 HALL_L · 3 HALL_R · 4 GND | A W09 a kocsi alatti két DRV5023-hoz megy (érzékelőnként VCC, GND, OUT). Nyitott nyelő, R43/R44 10 kΩ felhúzás a panelen, HALL_L → PC3, HALL_R → PC4. Alacsony = mágnes alatt. Csak jelzés, a leállítás a S2/S3 → SR1 → K1 lánc. |
| J9 ISP | 1 MISO · 2 +5L · 3 SCK · 4 MOSI · 5 RESET · 6 GND | A programozó a célpanel 5 V-os szintjéhez igazodik. Egyszerre egy forrás táplálja az 5 V-os sínt. |

A J8-ra kizárólag potenciálmentes érintkező csatlakozhat. Az üzembe helyezéskor a leválasztott W08 dugón ellenőrizni kell, hogy az 1–2 és 5–6 pár külső feszültségtől mentes. A D1/D2 felső diódája a +5L sínre vezet, így a külső 24 V a teljes logikai tápra visszajuthat.

J1, J2 és J3 azonos pólusszámú Phoenix Contact csatlakozók. A végleges kábelkötegekhez felirat és egymást kizáró mechanikai kódolás szükséges. A 2 × 3 pólusú ISP-tüskesoron az 1-es érintkezőt kell a programozókábellel egyeztetni. A motor nyolc erének soros vagy párhuzamos kötését a választott fázisáram és a [motoradatlap](../elektronika/adatlapok/klavio-23lc064-025-8w-f10.pdf) határozza meg.

A fix tápszekrény, az új P1, a rádiómodul és a két végükön azonosított kábelek a [rendszer bekötési lapján](akkumulator-es-kabelkoteg.md) találhatók.

## Hol csatlakozik a táp?

A W01 az oldalsó kábelbevezetésen át a **felső P1 panel kétpólusú JST VH csatlakozójára** érkezik. Az ábra tájolásában a jobb oldali 1-es kapocs a biztosított +24 V, a bal oldali 2-es a 0 V. Az alsó C.1 panel J1 jelű csatlakozója a lézeré. A dugó krimpelésénél a számozás az irányadó, mert a vezetékezés felől nézve a sorrend megfordul.

![A felső panel tápcsatlakozója és a gerendavégi hajtás két tápága](../elektronika/rendszer/tap-es-hajtas-bekotese.png)

A P1.J2 → C.1.J3 négypólusú kábel 3-as ere viszi az 5 V-ot a főpanelre. Egy léptetőimpulzusnál az áram útja innen **C.1.J7/1 → W07 → A3 PUL+ → a meghajtó bemeneti ellenállása és optocsatolója → A3 PUL− → W07 → C.1.J7/2 → Q1 → 0 V**. A DIR és ENA ugyanígy működik a 3–4 és az 5–6 páron. Az A3 teljesítményfokozata a gerenda végén, az F1 és K1 utáni 24 V-ról üzemel. A három negatív jelér külön kapcsolt kimenet. [Rendszer-kapocsrajz](../elektronika/rendszer/kele-rendszer.pdf)

## Mérőjelek a mikrovezérlőnél

Mindkét Kübler-kimenet saját 180 Ω-os söntöt kap. A gyári 200 Ω-os terhelési határig így névleg 20 Ω marad a kábelezésre. Az 1 kΩ-os R2 és R4 már a söntön keletkező **feszültséget** vezeti az ADG7421F védőkapcsolóba. A kapcsoló közös hibajele (FF#) a PC2/DIP24 bemenetre is eljut. Az ADC-oldalon C6 és C7 egyenként 100 nF, R34 és R35 egyenként 1 MΩ a 0 V felé. A két bemenet azonos felépítésű. A névleges analóg töréspont közel 1,34 kHz a 180 Ω sönttel és a kapcsoló tipikus 12 Ω ellenállásával számolva. A lassabb mechanikai rezgés és a motor miatti mérési szórás külön, járó kocsin vizsgálandó. 4, 12 és 20 mA próbajelnél a névleges söntfeszültség 0,72, 2,16 és 3,60 V. Az ADC referenciája az U6 4,096 V-os sönt-referenciája; ezt az AREF-en (C16) mérd meg, és az ADC-kódokat ehhez viszonyítsd. A védőkapcsoló közös hibajele a TP1 mérőponton és a PC2 bemeneten érhető el. [IS40 adatlap](../elektronika/adatlapok/kuebler-is40.pdf) · [ADG7421F adatlap](https://www.analog.com/media/en/technical-documentation/data-sheets/adg7421f.pdf)

A HM-10 kommunikációja az USART0-t használja, normál üzemben zárt JP2-vel. Kihúzott rádiókábelnél R41 a TX-ágat magasan, R42 a PIO1-et alacsonyan tartja. A PIO1 külön vezeték a PB3 bemenetre. A V303 kézikönyv szerinti `AT+PIO11` beállításnál a PIO1 bontott kapcsolatban alacsony és csatlakozáskor magas. Az `AT+PIO10` módban bontott kapcsolatnál villog. A tényleges modulon olvasd vissza a beállítást (`AT+PIO1?`), és ellenőrizd csatlakoztatással és bontással. A lézer USART1 vevője nyitott JP1 mellett is aktív. [HM-10 V303 kézikönyv](../elektronika/adatlapok/jnhuamao-hm-10.pdf) · [Leuze kézikönyv, 4.3. ábra](../elektronika/adatlapok/leuze-odsl8.pdf#page=24)

## A mozgó kábelköteg

A képeken a lánc vége a szíjfeszítő rugó melletti konzolhoz van rögzítve. A felülnézeti rajz tájolásában a lánc jobbról érkezik, a szalag beljebb, a hátsó sín felé fordul. Ez alapján választottuk a felső lemez próbarésének helyét. A J7 közvetlenül a rés mellett áll, 1-es kapcsa a felülnézet felső vége felé esik. [Felülnézet a három kábelúttal](../archiv/rev-b/mechanika/kocsi-c1-kabelutak-felulnezet.png)

A léptetőmotor a gerenda végén van. A meghajtó felirata a PUL±, DIR± és ENA± vezérlőbemeneteket, valamint a külön A± és B± motorkapcsokat is azonosítja. A C.1 tervében a J7 hat jelerét a szalagkábelen kell felvezetni. A tekercsvezetékek a gerendavégi meghajtó és a motor között futnak. A W07 megszakítás nélkül a J7-en végződik. A fix S5 HOME és a K1 visszajelzés két érpárja önálló W08 körkábelen érkezik a jobb oldali külön tömszelencén át a J8-ra. [A két kábel útja felülnézetben](../archiv/rev-b/mechanika/felulnezet.png). A J7 sorszámait a fenti táblázat adja meg. A meglévő szalag egyes ereihez tartozó funkciókat a két vég között folytonosságméréssel lehet hozzárendelni. [A lánc kocsivégi kilépése](../archiv/prototipus/Képek/Építés%20(2017)/20170123_135332647_iOS.jpg) · [A motor a gerenda végén](../archiv/prototipus/Képek/Építés%20(2017)/20170126_133055206_iOS.jpg) · [A meghajtó kapocsfeliratai](../archiv/prototipus/Képek/Építés%20(2017)/20170210_144325249_iOS.jpg)

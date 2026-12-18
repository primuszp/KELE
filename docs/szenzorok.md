# Szenzorok és kalibrálás

> **Rev C:** a leírás a rev B elnevezéseit (C.1 főpanel, P1 táppanel, W02/W05/W06) használja. A kocsi elektronikája ma az egypaneles [rev C](../elektronika/rev-c/DESIGN.md): a J1, J2, J7, J8, J9 és a W03, W04, W07, W08 változatlan, a P1 és a W02/W05/W06 elmaradt, a betáp a W01-en a J24-re érkezik.

A két szenzor adatait a gyártói dokumentációból vettük át, és mellé írtuk, mit jelentenek a C.1 rev B tervre és a mérésre. [Leuze műszaki leírás](../elektronika/adatlapok/leuze-odsl8.pdf) · [Kübler IS40 adatlap](../elektronika/adatlapok/kuebler-is40.pdf) · [Vezetékszínek és kiosztás](bekotes.md)

## Leuze ODSL 8/D4-400-S12

Az 50039615 cikkszámú, 2008-as gyártású lézer az alváz aljáról méri a felület távolságát. A nyolcpólusú M12 kábel az alsó lemezen át a felső lemez meglévő 25 × 20 mm-es nyílásához, onnan J1-re vezet. A C.1-en az U1 MAX3232 fogadja az RS-232 adatot az UART1 számára. [Típustábla](../elektronika/adatlapok/leuze-odsl8-tipustabla.jpg) · [Archív kábelszerelési fotók](../archiv/tervelozmenyek/hardware/sanguino/lezer-rs232/README.md)

| Adat | Gyártói érték | Következmény a rev B tervben |
| --- | --- | --- |
| Tápfeszültség, áram | Típustábla: 18–30 V DC, 30 mA. A kézikönyv a /D… változatra 10–30 V-ot, legfeljebb 15% hullámosságot és ≤ 50 mA áramot ad. | A szűkebb, típustáblán szereplő 18–30 V a kötelező. A P1 árammérlegében 50 mA-rel számolunk. |
| Mérési tartomány, felbontás | 20–400 mm, ≤ 0,1 mm | Nyers kód 200–4000 (0,1 mm). Ezen kívül eső kód érvénytelen. |
| Abszolút hiba | ±1% 200 mm-ig, ±2% 200–400 mm között; 6–90% reflexió, ≥ 50 × 50 mm-es tárgy, teljes hőmérséklet-tartomány | 150 mm-en ±1,5 mm, 300 mm-en ±6 mm. Üzemi távolság 200 mm alatt. |
| Ismételhetőség | ±0,25% 200 mm-ig, ±1% felette | 150 mm-en ±0,4 mm. |
| Időzítés | 200 Hz mérési frekvencia (5 ms), válaszidő ≤ 20 ms, indulási késleltetés ≤ 300 ms | 300 ms-os nyugalmi idő után friss minta; bekapcsolás után 300 ms-ig nincs érvényes érték. |
| Bemelegedés | A megadott hibahatár 10 perc üzemidő után érvényes | Mérés csak 10 perc bekapcsolt állapot után minősülhet pontosnak (firmware-jelző). |
| Fényfolt | Széttartó, kb. 1 × 6 mm, 650 nm, látható piros lézer | A fénycsík iránya átlagol a felület textúráján; a beépítési irányt rögzíteni kell (keresztirány vagy menetirány). |
| Környezet | Üzemi −20…+50 °C, idegenfény ≤ 10 kLux, IP67 | **Közvetlen napfényben (30–100 kLux) a lézer nem specifikált.** A mérőfolt környékét árnyékolni kell. A rendszer üzemi hőmérséklete −20…+50 °C. |
| Kimenet | RS-232, 9600 baud, 8N1, 2 bájtos folyamatos adatfolyam, keret nélkül; 1 PNP kapcsolókimenet | Az ODSL 8 parancsot nem fogad, a PD3/TXD1 → JP1 irány tartalék, JP1 nyitott. |
| Teach-bemenet | Betanításkor ≥ 2 s +UB-re, majd 0 V-ra; „nem üzemi módban a teach-bemenet a 0 V-on van” | **A teach-ér (M12/5) üzemben a 0 V-ra kötendő**, nem szabad lebegnie. A KELE-kábelen ez a zöld ér, a J1/2 kapocsba a fekete GND-érrel közös ikerérvéghüvelyben kerül. |

**Bekötés (M12, 8 pólus, a /D… változat ábrája szerint).** 1 +UB, 2 RxD RS-232, 3 GND, 4 PNP kapcsolókimenet, 5 teach, 6 TxD RS-232, 7 Tx+ RS-485, 8 Tx− RS-485. A C.1 J1 kiosztása: J1/1 ← M12/1, J1/2 ← M12/3 és M12/5, J1/3 ← M12/6, J1/4 → M12/2. Az M12/4, 7 és 8 ér külön szigetelve, a kapcsolókimenetet nem szabad 0 V-ra kötni. A gyári KB-448 kábel színei (1 fehér, 2 barna, 3 zöld, 4 sárga, 5 szürke, 6 rózsaszín, 7 kék, 8 piros) eltérnek a KELE-kábel kézzel feljegyzett színeitől (1 piros, 2 fehér, 3 fekete, 5 zöld, 6 sárga); csatlakoztatás előtt érintkezőről érintkezőre ellenőrizd.

**Adatformátum.** A két bájt jelölőbitje a 0. bit, sorrendben 0 és 1. A nyers érték `(b0 >> 1) | ((b1 >> 1) << 7)`, 14 bites, egysége 0,1 mm. Az átszámítást ismert céltávolságokon, a felszerelt kocsin kell ellenőrizni; az aszfalt tipikus reflexiója a megadott 6%-os alsó határ közelében lehet, ezért a jelvesztést (tartományon kívüli kód) próbafelületen is vizsgálni kell.

## Kübler 8.IS40.22121

Az alváz tetején, az ezüst platform alatt rögzített 60 × 30 × 20 mm-es MEMS-érzékelő két tengelyen ±45°-ot mér, 4–20 mA-es kimenettel, 10–30 V táplálással, M12 csatlakozóval (rendelési kulcs: 2 = x/y, 2 = ±45°, 1 = 4…20 mA, 2 = 10…30 V, 1 = M12). Csak a kábele jut fel a felső lemez tervezett külön furatán át J2-höz. [Típustábla és eredeti mérési bizonyíték](../archiv/tervelozmenyek/hardware/sanguino/dolesmero/README.md)

| Adat | Gyártói érték | Következmény a rev B tervben |
| --- | --- | --- |
| Táp | 10–30 V DC, ≤ 20 mA üresjárásban, fordítottpolaritás-védelem | A +24S szenzorágról, F2 után. Árammérleg: 20 mA + 2 × 20 mA. |
| Kimenet | 4–20 mA, terhelés ≤ 200 Ω tengelyenként | 180 Ω sönt, 20 Ω marad a kábelre. 20 mA-nél 3,60 V, 4,096 V-os AREF mellett 900 kód. |
| Felbontás | ≤ 0,1° (±45°-os változat), ≤ 0,05° (±10°-os változat) | Az ADC lépése ±45°-nál 0,125°/kód: 1 m-en 2,2 mm, a 4 m-es gerenda végén 8,7 mm magasság. A túlmintavétel és a menetátlag csökkenti, de a mérés legnagyobb hibaforrása marad. |
| Abszolút pontosság | 0,5° | Gyári állandókkal 1 m-en ±8,7 mm. **Saját nullpont- és meredekségkalibráció kötelező.** |
| Ismétlési pontosság | ≤ 0,2% a méréstartományra, ≤ 0,1% 30 perc bemelegedés után | A 90°-os tartományra kb. 0,18°, illetve 0,09° (1 m-en kb. 1,6 mm). Mérés csak 30 perc bemelegedés után. |
| Hőmérsékleti drift | 0,03°/K | 10 K változás 0,3°, 1 m-en 5,2 mm. A menet elején és végén nullpont-ellenőrzés, a menetnyitó rekordban a környezeti hőmérséklet. |
| Kereszt-érzékenység | 3% | A másik tengely dőlése 3%-ban áthat; a kalibrációt a beépítési helyzet közelében kell végezni. |
| Beállási idő | 0,1 s a végérték 90%-áig −60°→+60° ugrásnál | A 300 ms-os nyugalmi idő elegendő. |
| Nullpont-állítás | ±15° a szürke teach-érrel: 0 V-ra kötve a kimenet 0°-ra áll | **A teach-ér (M12/5, szürke) üzemben szigetelve marad.** Véletlen 0 V-ra érése észrevétlenül átállítja a nullpontot. |
| Környezet | −30…+70 °C, IP68, 30 g ütés | A rendszerhatárt a Leuze adja (−20…+50 °C). |
| Hibaállapot | Az adatlap hibaáramot nem ad meg | A 3,6 mA alatti és 21 mA feletti határ (NAMUR NE 43) saját tűréshatár, nem gyári hibajel. |

**Bekötés (M12, 5 pólus).** 1 barna +, 2 fehér Y-kimenet, 3 kék −, 4 fekete X-kimenet, 5 szürke teach. A C.1 J2 kiosztása: J2/1 ← M12/1, J2/2 ← M12/3, J2/3 ← M12/4 (X), J2/4 ← M12/2 (Y).

| Szög | Áram | Feszültség | Névleges 10 bites ADC-kód, 4,096 V-os AREF (C.1 rev B) |
| ---: | ---: | ---: | ---: |
| −45° | 4 mA | 0,72 V | 180 |
| 0° | 12 mA | 2,16 V | 540 |
| +45° | 20 mA | 3,60 V | 900 |

A névleges képlet mindkét tengelyre fokban **0,125 × ADC − 67,5** (rev A, 5 V-os AVCC-referencia mellett 0,15258789 × ADC − 67,5 volt). 3,6 mA alatti (≈ 162 kód) vagy 21 mA feletti (≈ 945 kód) jel hibás. A végleges kalibrációhoz 30 perc bemelegedés után, vízszintes állásban rögzítsd az X és Y nyers nullpontját. Ismert pozitív és negatív szögnél számold külön a két meredekséget az ismert szögkülönbség és a mért kódkülönbség hányadosaként. Tengelyenként a korrigált szög a saját meredekség és a nullponttól vett kódeltérés szorzata. Köztes szöggel, mindkét irányból ellenőrizd a pontosságot, és jegyezd fel a kalibráció hőmérsékletét. A rekord tartalmazza a kalibráció verzióját. A régi 220 Ω-os próbához illesztett állandók kizárólag az archív mérésre érvényesek.

**Javasolt csere: ±10°-os változat (8.IS40.21121).** Útfelületen a gerenda dőlése ±10°-on belül marad, a ±45°-os tartomány nagy része kihasználatlan. A ±10°-os változat ugyanazon a 4–20 mA-es illesztésen 0,028°/kód lépést, ≤ 0,05° felbontást, 0,3° abszolút pontosságot és tipikusan 0,01°/K hődriftet ad. A C.1 kapcsolása változatlan; a firmware-ben `TILT_RANGE_DEG = 10`, a névleges képlet **0,02778 × ADC − 15**, a 3,6 mA-es és 21 mA-es NAMUR-határ −10,5°, illetve +11,25°. A ±10° feletti dőlés túlvezérlés, ilyenkor a pont érvénytelen.

**Tengelyirány és korrekció.** A Kübler X tengelye a gerenda hossztengelyével párhuzamos legyen; jobb vég emelésére az X szög nőjön. A geometriai korrekció képlete, a sínkorrekciós táblázat és a megfordításos nullpont-kalibráció a [firmware-specifikációban](firmware-specifikacio.md#profilszámítás-és-dőléskorrekció) található.

[A két szenzor kábelútja](../mechanika/kocsi-szenzorkabelek.svg)

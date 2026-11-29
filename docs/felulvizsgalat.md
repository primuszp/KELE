# KELE · A C.1/P1 rendszerterv felülvizsgálata (2026. november)

A felülvizsgálat a `docs` leírásait, a C.1 és a P1 panel `.kicad_pcb` fájljaiból kiolvasott tényleges hálózatlistát, a Leuze ODSL 8 kézikönyvét, az ADG7421F és az ATmega1284P adatlapját vetette össze. A lábkiosztások (U1 MAX3232, U2 FRAM, U3 VHCT125A, U4 ADG7421F, U5 DIP-40, ISP, J1–J9, P1 J1–J4, D1, U1–U3) a hálózatlistában egyeznek a leírással. A söntök 3 × 3-as soros-párhuzamos kötése 180 Ω-ot ad; a FRAM-kiosztás (512 + 504 × 64 = 32 768 bájt), az ADC-kódok, az UART-időzítés, a W01 feszültségesése és a P1 árammérlege számolással ellenőrizve helyes. Az alábbi pontok hibák vagy hiányosságok. [Firmware-specifikáció](firmware-specifikacio.md) · [Rendszerterv](rendszerterv.md)

## Rev B · elvégzett javítások

A H1–H7 pontokat a KiCad-tervekben átvezettük: a C.1 és a P1 kapcsolási rajza és panelje rev B jelölést kapott, a meglévő huzalozás változatlan maradt, az új kötések a szabad helyeken futnak. KiCad 10.0.8 alatt mindkét panelen az ERC és a DRC nulla hibát, a kapcsolási rajz–NYÁK összevetés nulla eltérést mutat, bekötetlen pad nincs. [C.1 kapcsolás](../elektronika/kicad/kele-c1.pdf) · [P1 kapcsolás](../elektronika/tap-radio/kele-p1.pdf)

| # | Megvalósítás |
| --- | --- |
| H1 | `TILT_FAULT_N` → **PC2 (DIP 24)**. A PB0 a panel bal alsó sarkában, a szalagrés mögött lenne elérhetetlen; a PC2 a lézerablak és a szalagrés közötti átjárónál van. A JTAG-ot biztosítékbittel tiltani kell (`hfuse 0xD1`). |
| H2 | U6 LM4040AIM3-4.1 (4,096 V, 0,1%) + R38 1 kΩ az AREF-en; FB1 BLM18PG221SN1 ferrit a +5L és az AVCC között, C15 az AVCC oldalán. Az ADC csak külső referenciával használható. |
| H3 | R15/R17 2,2 kΩ felhúzó és D1/D2 BAV99 a csatlakozó felőli `HOME_IN`/`K1_IN` hálózaton; R39/R40 4,7 kΩ soros ellenállás és C17/C18 10 nF a processzor felőli oldalon. |
| H4 | RT1 Littelfuse 0805L010YR PTC (100 mA tartóáram) a J7 páratlan kapcsait tápláló új `+5D` sínben. |
| H5 | R41 100 kΩ (BT_TX → +3V3) és R42 100 kΩ (PIO1 → GND) a C.1-en. |
| H6 | P1 D2 SMBJ28A TVS a D1 után, a VPROT és a 0V között. |
| H7 | P1-en a rádió tápja (korábban VRAD) közvetlenül az U2 3,3 V-os kimenetére csatlakozik; a C.1 J5/1 párhuzamos ér maradt. |

A [mechanikai KiCad-összeállítás](../mechanika/kocsi-3d/README.md) mindkét panel rev B beültetését tartalmazza. A `docs/rendszerterv.pdf` még a rev A állapotot mutatja; az új alkatrészek adatlapjait be kell gyűjteni.

## Szenzoradatlapok összevetése a rev B tervvel

A Leuze ODSL 8 műszaki leírását (4.1, 4.3, 4.4 és 9.3 fejezet, 4.3. ábra) és a Kübler IS40 adatlapját (350–351. oldal, kapocskiosztás) a J1/J2 bekötéssel, a tápellátással és a hibakerettel vetettük össze. A lábkiosztás mindkét szenzornál egyezik a C.1 J1/J2 bekötésével (Leuze: 1 +UB, 2 RxD, 3 GND, 6 TxD; Kübler: 1 +, 2 Y, 3 −, 4 X). A részletek a [szenzorleírásban](szenzorok.md) vannak.

| # | Súly | Megállapítás | Átvezetés |
| --- | --- | --- | --- |
| S1 | Fontos | A Leuze teach-bemenete (M12/5) a gyártó szerint üzemben 0 V-on van; a korábbi terv szabadon hagyta. | W03-ban a teach-ér a GND-érrel közös ikerérvéghüvelyben a J1/2-be; bekötés, kábeljegyzék, kapcsolási rajz megjegyzése frissítve. |
| S2 | Fontos | A Leuze idegenfény-határa ≤ 10 kLux, üzemi hőmérséklete −20…+50 °C. Közvetlen napfényben (30–100 kLux) a mérés nem specifikált. | Árnyékolási követelmény és napfényes átvételi próba a rendszertervben. |
| S3 | Fontos | A Kübler abszolút pontossága 0,5°, hődriftje 0,03°/K, ismétlési pontossága 30 perc bemelegedés után 0,1%. A dőlés a 4 m-es gerendán a lézernél nagyobb hibát okozhat. | Új hibakeret-táblázat; kötelező saját kalibráció, menet eleji és végi nullpont-ellenőrzés, hőmérséklet a menetnyitó rekordban, bemelegedési jelzés a firmware-ben. |
| S4 | Közepes | A Kübler szürke teach-ere 0 V-ra érve a kimenetet 0°-ra állítja. | A szigetelés oka dokumentálva; a nullpont-ellenőrzés a véletlen átállítást is felfedi. |
| S5 | Közepes | A Leuze árama a kézikönyv szerint ≤ 50 mA (típustábla: 30 mA); tápja a /D… változatnál 10–30 V, a beépített példány típustáblája 18–30 V. | P1 árammérleg 50 mA-rel (szenzorág kb. 110 mA, összesen kb. 0,18 A); a szűkebb 18–30 V marad kötelező. |
| S6 | Kicsi | A KELE-kábel kézzel feljegyzett színei eltérnek a gyári M12 kábelekétől. | Mindkét színkód a szenzorleírásban; érintkezőnkénti ellenőrzés előírva. |
| S7 | Kicsi | Az IS40 nem ad meg hibaáramot. | A 3,6/21 mA határ saját tűréshatárként jelölve. |
| S8 | Rendben | Időzítés: Leuze 200 Hz, válaszidő ≤ 20 ms, indulás ≤ 300 ms; IS40 0,1 s a 90%-ig. A 300 ms-os nyugalmi idő és az 1,34 kHz-es ADC-szűrő megfelel. | — |

Javaslat rev C-re: hőmérséklet-érzékelő a kocsin (a dőlésmérő hődriftjének korrekciójához), és ötpólusú J1, hogy a Leuze teach-ér a panelen kapjon 0 V-ot.

## Hardver · eredeti megállapítások és javaslatok

| # | Súly | Megállapítás | Javaslat |
| --- | --- | --- | --- |
| H1 | Fontos | Az U4 ADG7421F `FF#` hibajele (`TILT_FAULT_N`) csak az R36 felhúzóra és a TP1 mérőpontra fut. A firmware nem látja, ha a dőlésmérő bemenete túlfeszültség miatt leválasztott. Ilyenkor az ADC-bemenet a C6/C7 kondenzátoron át az 1 MΩ-on lassan (τ ≈ 0,1 s) sül ki a 0 V felé, és közben érvényesnek tűnő kódot adhat. | `TILT_FAULT_N` → szabad processzorláb (rev B: PC2). Átmenetileg a firmware a NAMUR NE 43 határait használja: 3,6 mA (≈ 133 kód) alatt szakadás, 21 mA (≈ 774 kód) fölött túláram vagy szenzorhiba. |
| H2 | Fontos | Az ADC referenciája az AVCC, ami közvetlenül a DC/DC-ből jövő +5L. Áramhurkos jelnél nincs arányos (ratiometrikus) kompenzáció: a +5L minden eltérése és terhelésfüggő ingadozása (BLE adás, hőmérséklet) egy az egyben szögmeredekség-hibát okoz. ±45°-nál 1% eltérés kb. 0,45°. Az AVCC-n sincs a gyártó ajánlotta LC szűrés. | Az AREF-re (C16 már ott van) 4,096 V-os precíziós referencia (pl. LM4040-4.1, 0,1%), ADC-referencia: külső. 20 mA → 900 kód, 22 mA → 990 kód, a felbontás 22%-kal javul. AVCC: 10 µH vagy ferrit + 100 nF. Addig a firmware minden mintaablakban méri a belső 1,1 V-os sávréses referenciát (lásd firmware-specifikáció). |
| H3 | Fontos | A HOME (PB4) és a K1 (PB2) bemenet a hosszú, a motorkábellel közös láncban futó W08-ról **soros ellenállás és szűrés nélkül** jut a lábra, csak 10 kΩ-os felhúzóval. ESD, indukált zavar, téves HOME-él a következmény. A 10 kΩ 0,5 mA-es kontaktáramot ad, ez ezüstérintkezős végálláskapcsoló minimális nedvesítőáramánál kevesebb lehet. | Láb előtt 4,7 kΩ soros + 10 nF a 0 V-ra (τ ≈ 47 µs), csatlakozónál TVS vagy kettős dióda a sínekre. Felhúzó 2,2 kΩ (≈ 2,3 mA), vagy aranyérintkezős kapcsoló. Firmware: 2–5 ms-os szoftveres szűrés. |
| H4 | Közepes | A J7 páratlan kapcsai a logikai +5L-t vezetik ki a több méteres W07 szalagra. Ha a lánc sérülésénél ez a vezeték zárlatos lesz, a processzor, a FRAM és a rádió tápja is leesik, akár egy rekord írása közben. | Soros PTC (≈ 50 mA tartóáram) vagy 2 × 3 független 10–22 Ω + biztosító a J7 tápkimenetére, a C.1 tápjától elválasztva. |
| H5 | Kicsi | Az U3 1A (rádió TX) és 2A (PIO1) bemenete a W05 kihúzásakor lebeg; a CMOS-bemenet áramot vehet fel, az RXD0-n zajbájtok jelennek meg. | A C.1 oldalán 100 kΩ felhúzó az 1A-ra, 100 kΩ lehúzó a 2A-ra. Firmware: RXD0 belső felhúzó. |
| H6 | Közepes | A P1 bemenetén (VIN/VPROT) nincs tranziensvédelem, pedig a hajtás és a K1 ugyanarról a telepről, ugyanazon az RET0-n működik. | TVS a D1 után (SMBJ típus, a töltési végfeszültséghez választva). Megjegyzés: a Leuze 30 V-os felső határa szűkebb, mint egy TVS letörési feszültsége, ezért a telep töltési végfeszültségét a gépen tartsd 30 V alatt. |
| H7 | Kicsi | A rádió 3,3 V-ja P1 → W02 → C.1 → W05 → P1 kerülőúton jut a modulhoz (P1-en a `VRAD` nincs a `3V3`-ra kötve). Működik, de két csatlakozó további hibahely. | Rev B-ben a P1-en `VRAD` = `3V3`, a C.1.J3/4 és J5/1 tartaléknak marad. |
| H8 | Tudnivaló | Resetnél PD7 nagyimpedanciás, a 47 kΩ lehúzza Q3-at, az ENA optó nem kap áramot. A legtöbb hajtásnál ez **engedélyezett** (tartóáramú) állapot. Mozgás nem indul, mert a STEP is tiltott, de a tartóáram zajt ad az ADC-re. | A meghajtón mérendő. Ha zavar, a firmware mintavétel előtt kapcsolja ki a hajtást (ha a meghajtó ezt pozícióvesztés nélkül tűri). |
| H9 | Tudnivaló | PB4 a SPI SS lába. Amíg az SPI nem fut master módban, nincs hatása. | Ha később SPI-t használsz, a HOME-ot másik lábra kell tenni. |

## Dokumentáció · javított és pontosított állítások

| # | Hol | Probléma | Állapot |
| --- | --- | --- | --- |
| D1 | rendszerterv.md | „HCT125 → RXD0”: a beültetett alkatrész MC74VHCT125A. Az `adatlapok/sn74hct125.pdf` nem a beültetett típus adatlapja (a README helyesen az onsemi MC74VHCT125A-ra mutat). | Szöveg javítva. A [TI adatlap](../archiv/tervelozmenyek/hardware/sanguino/adatlapok/sn74hct125.pdf) a Sanguino archívumába került. |
| D2 | rendszerterv.md, szenzorok.md | Az ODSL 8 soros kimenete a kézikönyv 3.3.2 pontja szerint **folyamatos adatfolyam, parancsfogadás nélkül** (parancsinterfésze csak az ODSL 30-nak van). A „parancsirány” ezért csak tartalék. A jelölőbit a bájtok **0. bitje**, az érték 14 bites, egysége 0,1 mm. | Pontosítva. JP1 alaphelyzete nyitott. |
| D3 | rendszerterv.md, mérési ciklus | A Leuze bekapcsolás utáni késleltetése legfeljebb 300 ms, a mért érték csak 10 perc üzemidő után éri el a megadott pontosságot. Az indulási lépésből ez hiányzott. | Kiegészítve. |
| D4 | rendszerterv.md, átvétel | A pontossági cél hiányzik, pedig a lézer határozza meg: abszolút hiba ±1% 200 mm-ig, ±2% 200–400 mm között; ismételhetőség ±0,25%, illetve ±1%. 300 mm-en ez ±6 mm abszolút és ±3 mm ismétlési hiba. | Hibakeret-bekezdés hozzáadva: a lézer–felület távolság lehetőleg 200 mm alatt legyen, és az eszközt ismert lépcsőn kalibrálni kell. |
| D5 | szenzorok.md | Az ADC kvantálási lépése 0,153°/kód; egyszeri mintával ez durva. | A firmware-specifikáció túlmintavételt ír elő (2 × 128 konverzió, ×16 átlag tárolva). |

## Rendszerszintű jelút-ellenőrzés (2026. november 27.)

A C.1 és a P1 netlistáját lábról lábra vetettük össze a Leuze 4.3. ábrájával, a Kübler csatlakozókiosztásával, az ATmega1284P lábfunkcióival és a rendszer-kapocsrajzzal. A villamos lánc helyes; az alábbi pontok a dokumentációba és a firmware-specifikációba kerültek.

| Jel | Súly | Megállapítás | Rendezés |
| --- | --- | --- | --- |
| R1 | Rendben | Leuze: M12/1 +UB → J1/1 (+24S, F2 után), M12/3 GND és M12/5 teach → J1/2 (a kézikönyv szerint a „teach in on GND” az üzemi állapot), M12/6 TxD → MAX3232 R1IN → R1OUT → PD2/RXD1 (DIP16), PD3/TXD1 → T1IN → T1OUT → JP1 → M12/2 RxD. A MAX3232 kondenzátorai a gyártói minimum felettiek, a T2IN földelve. | – |
| R2 | Fontos | A gyári Leuze KB-448 kábel színkódja (1 fehér … 8 piros) eltér a KELE-kábel feljegyzett színeitől; gyári kábelnél a „piros = +24 V” szabály a tápot az RS-485 Tx− érre kötné. | `bekotes.md`, `akkumulator-es-kabelkoteg.md` és a kapcsolási rajz megjegyzése: bekötés kizárólag lábszám szerint. |
| R3 | Rendben | Kübler: 1 BN +, 2 WH Y, 3 BU −, 4 BK X, 5 GY teach – egyezik a J2-vel. Tengelyenként 3 × 3 × 180 Ω = 180 Ω sönt (≤ 200 Ω terhelés), 22 mA-nél 3,96 V < 4,096 V AREF. ADG7421F → PA0/PA1 (DIP40/39), FF# → PC2. A föld-eltolás az áramhurkot nem érinti. | – |
| R4 | Fontos | A ±45°-os IS40 mellett egy ADC-kód 0,125°, ami 1 m-en 2,2 mm, a 4 m-es gerenda végén 8,7 mm magasság; a szenzor abszolút pontossága 0,5°. | A ±10°-os változat (8.IS40.21121) javasolt; `TILT_RANGE_DEG` paraméter, új névleges képlet a `szenzorok.md`-ben. A kapcsolás változatlan. |
| R5 | Fontos | A dőléskorrekció képlete és kalibrációja nem volt specifikálva; a dőlésmérő nullponthibája egyenesen a keresztesés hibája (0,5° = 0,87%), a `d · sin α` oldaleltolás 2°-nál 200 mm-en 7 mm. | Új fejezet a firmware-specifikációban: merev gerenda modell menetátlagolt α-val, sínkorrekciós táblázat, megfordításos nullpont, mérőhasábos lézerkalibráció, tengely- és előjelállandók. |
| R6 | Rendben | Hajtás: PD5/OC1A, PD6, PD7 → 100 Ω → 2N7002 (47 kΩ lehúzás, resetkor nincs lépés) → J7 negatív kapcsok; pozitív kapcsok a +5D-n, RT1 0805L010 (Rmax 6 Ω, 60 °C-on kb. 70 mA tartóáram). 270 Ω-os bemenetet feltételezve kb. 13 mA/bemenet, összesen kb. 40 mA. A szalagon nincs föld, a kocsi és a hajtás földje nem kötődik össze. | Az ENA polaritása, a bemeneti áram és az aktív él a meghajtón mérendő (változatlan). |
| R7 | Közepes | A meghajtó 20 V alatt leállhat; lemerült ólomakkunál, motorterhelés alatt a buszfeszültség ide eshet, ilyenkor lépésvesztés és érvénytelen pozíció lehet. | Az A1 alsó küszöbe a hajtás 20 V-os határához és a kábelesésekhez igazítandó (az akkumulátoros leírás feszültséghatárai szerint). |
| R8 | Rendben | Védőkör: S1, S2, S3 kényszernyitású NC → SR1 két csatorna → K1 bontja a hajtás betápját; kézi nyugtázás, tükörérintkezős visszaellenőrzés. HOME (S5, NC) és K1 segédérintkező (NO) szakadásnál a biztonságos irányba dől. Lefagyott processzornál az OC1A tovább léptethet, a 250 ms-os watchdog és a túlfutáskapcsolók ezt lefedik. | – |
| R9 | Közepes | A `HOME_RELEASE_MAX` (60 mm) csak akkor működik, ha nagyobb, mint az a hossz, amelyen a rámpa az S5-öt nyitva tartja; különben a bal szélen álló kocsi indításkor `HOME_OPEN` hibát kap. A K1 bontása után a lejtős gerendán a kocsi tartónyomaték nélkül elgurulhat. | Paraméter-megjegyzés a firmware-specifikációban; a fékutat dőlt gerendával is mérni kell (rendszerterv, integrációs átvétel). |
| R10 | Kicsi | A PB1 (END) bemenetre a J8/3 bilincsdióda és RC-szűrő nélkül jut. Most nincs bekötve. | `bekotes.md`: külső vezeték csak a HOME-éval azonos védelemmel köthető rá. |

## Ellenőrzött és rendben lévő pontok

- MAX3232 5 V-on: C1 = 100 nF, C2–C4 = 1 µF (a gyári 0,047/0,33 µF minimumnál nagyobb), T2IN a 0 V-on, a fel nem használt kimenetek nyitva.
- VHCT125A: a 3. és 4. csatorna bemenete 0 V-on, OE-je +5L-en; 3,3 V-os bemenetre TTL-küszöbbel biztosan billen.
- ADG7421F: 5 V egytápos üzem VSS = 0 V-tal engedett, a 3,6 V-os, sőt a 22 mA-es 3,96 V-os jel is az 0,1 … 4,45 V-os analóg tartományon belül marad; a túlfeszültség-zárás 60 V-ig véd.
- Q1–Q3: 100 Ω kapuellenállás és 47 kΩ lehúzó, resetkor nincs STEP.
- FRAM: A0–A2, WP a 0 V-on, 4,7 kΩ felhúzók, cím 0x50.
- P1: D1 katódja a biztosítók felé, TSR és MCP1700 lábkiosztása, LVC1G17 Ioff védelme, R1/R2 nyugalmi szintek.

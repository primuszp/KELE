# KELE hordozópanel · A.3 gyártási adatok

**Archív terv, korai fázis, gyártásra nem való.** Utódja a [rev B](../../../rev-b/README.md), az aktuális változat a [rev C](../../../../elektronika/rev-c/README.md).

[Gerber és Excellon egy ZIP-ben](kele-a3-gerber-excellon.zip) · [Fájlok külön](a3) · [1:1 szerelési rajz](../sanguino-illeszkedes.svg)

A hordozó 139 × 120 mm, kétrétegű, a KiCad-terv névleges vastagsága 1,6 mm. A csomag mm-es abszolút koordinátákat használ. A kilenc Gerber X2 réteg tartalmazza a két réz-, maszk-, felirat- és pasztaréteget, valamint a zárt külső kontúrt. Az alsó paszta és az alsó felirat üres. A ZIP tartalmazza a rétegeket azonosító job-fájlt is.

| Excellon-fájl | Névleges kész furat és darabszám |
| --- | --- |
| PTH, galvanizált | 28 × Ø0,30 mm átvezetés, 32 × Ø1,02 mm tüskesor, 18 × Ø1,20 mm Phoenix Contact |
| NPTH, galvanizálás nélkül | 4 × Ø3,20 mm keretfurat, 120 × 30 mm tengelytáv |

A KiCad exportját a Gerbonara CAM-olvasóval is ellenőriztük. Mind a 82 furat középpontja, átmérője és galvanizálási besorolása egyezik a panellel a fájl 0,001 mm-es koordinátafelbontásán belül. A kontúr négy összefüggő szakasza a terv négy sarkára esik. A CAM-olvasó a KiCad által a fejléc után kiírt G90 abszolútpozíció-parancs helyére jelzett formátumfigyelmeztetést. A koordináták visszaolvasását külön ellenőriztük. [ERC](../kele-reva-erc.rpt) · [DRC](../kele-reva-drc.rpt)

## Beültethető csatlakozók

Az alábbi típusok a gyártási csomaghoz választott alkatrészek. A Phoenix Contact aljzatok függőlegesen fogadják a dugót. A J1, J2 és J3 egymásba illő négyérintkezős típusok. A három kábel külön mechanikai kódolását a szereléskor kell kialakítani, a kábelkötegen pedig a csatlakozójelet is jelölni kell.

| Pozíció | Választott típus | Ellenőrzött geometria |
| --- | --- | --- |
| J1, J2, J3 | Phoenix Contact MCV 1,5/4-G-3,81, 1803442 | 16,63 × 7,25 mm ház, beültetve 9,2 mm magas. 3,81 mm osztás, 0,8 mm-es négyzetes láb, Ø1,20 mm furat. [Gyártói méretrajz](https://www.phoenixcontact.com/en-us/products/pcb-header-mcv-15-4-g-381-1803442?type=pdf) |
| J7 | Phoenix Contact MCV 1,5/6-G-3,81, 1803468 | 24,25 × 7,25 × 9,2 mm beültetve. Az Ø1,20 mm-re javított furatok osztása 3,81 mm. [Gyártói méretrajz](https://www.phoenixcontact.com/en-de/products/pcb-header-mcv-15-6-g-381-1803468?type=pdf) |
| J4, J5, J6, J8 | Samtec TSW-108/105/109/106-07-G-S, rendre 8, 5, 9 és 6 érintkező | Egyenes, egysoros 2,54 mm osztás, 0,64 mm négyzetes tüske. Szigetelőtest 2,54 × (N × 2,54) mm. Ø1,02 mm névleges kész furat. A bontható kábelköteg tehermentesítését a doboz adja. [Samtec TSW](https://suddendocs.samtec.com/catalog_english/tsw_th.pdf) |
| JP1, JP2 | Samtec TSW-102-07-G-S, 2 pólus | 5,08 × 2,54 mm szigetelőtest, Ø1,02 mm furat, 2,54 mm-es rövidzárdugó. [Samtec TSW](https://suddendocs.samtec.com/catalog_english/tsw_th.pdf) |

## IC-tokok és beültetési irány

| Pozíció | Beültethető kivitel | Egyezés a hordozóval |
| --- | --- | --- |
| U1 | MAX3232ESE+, keskeny SOIC-16 | Névleges test 3,9 × 9,9 mm, 1,27 mm lábosztás. A padok sorai 5,4 mm-re vannak egymástól. [ADI SOIC tokrajzok, S16+1](https://www.analog.com/en/resources/packaging-quality-symbols-footprints/package-index.html) |
| U2 | MB85RC256VPNF-G-JNERE1, SOP-8 150 mil | 3,90 × 4,90 mm test, 1,27 mm osztás, 6,00 mm névleges lábterpesz. A pontos rendelési utótag lényeges. [RAMXEED típusválaszték](https://www.ramxeed.com/products/feram/i3.html) · [Helyi adatlap](../../../../elektronika/adatlapok/fujitsu-mb85rc256v.pdf) |
| U3 | SN74HCT125D, TI D0014A | 3,9 × 8,65 mm névleges test. A TI mintarajza szerint a pad 1,55 × 0,60 mm, a sorok távolsága 5,4 mm, az osztás 1,27 mm. A megnövelt felület miatt a környező vezetékek nyomvonala is módosult. [TI adatlap, D0014A Example Board Layout](https://www.ti.com/lit/ds/symlink/sn74hct125.pdf) |
| U4 | ADG7421FBCPZ-RL7, CP-10-16 | 3 × 2 mm-es, tízlábú LFCSP, 0,50 mm osztás, két ötös sor, középső forrasztópad nélkül. A panelen a 3 mm-es oldal a lábsorokkal párhuzamos. [ADI adatlap, 2. és 58. ábra](https://www.analog.com/media/en/technical-documentation/data-sheets/adg7421f.pdf) |
| Q1–Q3 | Nexperia 2N7002, SOT23 | 1,9 mm távolság az azonos oldali lábak között. A padok sorrendje G, S, D. [Nexperia tok- és forrasztási rajz](https://assets.nexperia.com/documents/data-sheet/2N7002.pdf) |

A felső feliratrétegen pont jelzi az IC-k és a tranzisztorok 1-es lábát. A csatlakozóknál a négyzetes pad az 1-es. A helyi KiCad-lábnyomokban a házkontúr és a beültetési helyigény is szerepel.

## Sanguino – rajz szerinti illeszkedés

A készlet saját **sanguino (eagle).zip → sanguino_nyaru.brd** rajzában a 20-as réteg szerinti NYÁK 101,689 × 29,708 mm. A tápaljzat a jobb szélen 4,891 mm-rel, a 7805 rajzolt kontúrja az alsó szélen 2,291 mm-rel túlnyúlik. A NYÁK és a rajzolt alkatrészkontúrok együttes névleges befoglalója így 106,580 × 31,999 mm. A 110 × 34 mm-es kerethelyen a **beültetett körvonalat** középre igazítva oldalanként 1,710 mm, illetve körülbelül 1,000 mm hézag marad. Az 1:1 rajz ezt az elhelyezést mutatja.

A készletben lévő másik változat, a **nycresistor-sanguino-1.0.zip** szitakontúrja körülbelül 101,52 × 29,71 mm. A hozzá tartozó Excellon-fájl T08 szerszámának három Ø3,20 mm-es furata az aljzatnál csoportosul. A hordozó négypontos csavarozása a **külön tartókeretet** fogadja. A modult a keret tartja, a villamos kapcsolatot a J4/J6 kábelköteg adja.

A síkbeli ellenőrzés a készlet rajzain szereplő testekre érvényes. A konkrét doboz, a tartókeret füleinek geometriája, az alsó tüskesor kiállása, valamint a felhelyezett ISP-dugó és a kábel hajlítási helye együtt határozza meg a szükséges szerelési magasságot. Ezekhez fizikai illesztési próba szükséges.

# KELE · Adatlapok

**Minden aktív adatlap ebben az egy mappában van, egységes `gyártó-típus.pdf` névvel** (kisbetű, ékezet nélkül, kötőjellel; például `ti-sn74ahct125.pdf`, `littelfuse-372.pdf`). Ha egy adatlap több típust is lefed, a sorozat neve áll benne (`ti-lm2903.pdf` az LM393/LM2903 közös lapja).

| Jegyzék | Tartalom |
| --- | --- |
| [Rev C alkatrészlista](../rev-c/alkatreszlista.md) | A 83 beültetési hely 44 tétele és a kocsira kerülő kiegészítők darabszámmal, gyártóval, cikkszámmal, adatlappal és készletállapottal. |
| [Rev C alkatrészválasztás](rev-c.md) | Tételenként a lábkiosztás, az ellenőrzési pontok és a források. |
| [Rev B (archív)](../../archiv/rev-b/adatlapok/) | A C.1 és a P1 jegyzéke és a csak rev B-ben használt alkatrészek adatlapjai. |

[Rendszerrajz](../rendszer/kele-rendszer.kicad_sch) · [Kábeljegyzék](../../docs/akkumulator-es-kabelkoteg.md) · [Kocsi és rögzítések](../../mechanika/kocsi-3d/README.md)

## A kocsi érzékelői és a gerendavégi hajtás

| Jel | Egység | Helyi forrás |
| --- | --- | --- |
| B1 | Leuze ODSL 8/D4-400-S12 | [Kézikönyv](leuze-odsl8.pdf), 4.1 és 4.3 ábra · [A példány típustáblája](leuze-odsl8-tipustabla.jpg) |
| B2 | Kübler 8.IS40.22121 | [IS40](kuebler-is40.pdf), a 2. PDF-oldalon méretek és bekötés |
| MOD3 | ZS-040 BLE-hordozó (HM-10 / BT05) | [HM-10 V303 modulleírás](jnhuamao-hm-10.pdf). A hordozó méretét és a tényleges modulváltozatot a példányon kell ellenőrizni. |
| M1 | Klavio NEMA 23, 23LC064-025-8W-F10 | [Kereshető adatlap](klavio-23lc064-025-8w-f10.pdf) · [Eredeti szkennelt példány](klavio-nema23-szkennelt.pdf) |
| A3 | T2CNC meghajtó | [Meglévő készülék fényképe](../../archiv/prototipus/Képek/Építés%20(2017)/20170210_144325249_iOS.jpg). A pontos típus és a hozzá tartozó adatlap hiányzik. |

### M1 azonosítása

Mindkét Klavio dokumentum a négyoldalas 1.0 változat. Az 1. oldalon a **23LC064-025-8W-F10-1.5** sor tartozik a [korábban azonosított motorhoz](../../archiv/tervelozmenyek/hardware/sanguino/alkatreszjegyzek.md). A szkennelt példány több típust sorol fel, önmagában nem azonosítja a felszerelt motort.

- **1. oldal** — 1,8°/lépés, 1,5 Nm, 0,89 kg, 64 mm házhossz, F10 tengely. Tekercsenként 1,25 A, 1,2 Ω, 1,5 V és 2,1 mH.
- **2. oldal** — 56,2 ± 0,5 mm homlokméret, Ø5 mm furatok, a vízszintesen méretezett osztás 47,1 ± 0,2 mm, központosító Ø38,1 ± 0,1 mm, tengelykinyúlás 20,6 ± 1 mm, lapolás hossza 15 mm. A másik irány osztását, a tengelyátmérőt és a tárcsa helyzetét a gépen is mérni kell.
- **3–4. oldal** — tekercspárok és kötésváltozatok. A [tervezett soros kötés](../../docs/akkumulator-es-kabelkoteg.md) színei egyeznek a 4. oldallal. Az árambeállításhoz még kell az A3 típusa és az áramérték értelmezése.

## Még azonosítandó vagy kiválasztandó tételek

| Csoport | Mi hiányzik a véglegesítéshez? |
| --- | --- |
| BT1, A1, A2, F0, F1, F4, K1, SR1, S0–S5 | Pontos típusok és adatlapok. A rendszerrajz funkciókat ad meg. A kapcsolók működtetési útja, rögzítése és a terhelések DC adatai különösen fontosak. |
| Kocsiszerelés | DIP-40 foglalat, rövidzárdugó, Phoenix ellendarabok, tüskesorok kábeloldali párjai, krimpérintkezők, tényleges M12 dugók. A panelhez tartozó dugók és házak az [alkatrészlista](../rev-c/alkatreszlista.md) kiegészítői között szerepelnek. |
| Mechanika és W01–W08 | Görgők, szíj és tárcsa, lánc, kábelek, tömszelencék, élvédők, doboz és távtartók. Kereskedelmi alkatrésznél cikkszám és méretlap, egyedi darabnál ellenőrzött méretrajz szükséges. |

## Az adatlapok eredete

A letöltési helyeket a [rev C alkatrészválasztás](rev-c.md) **forrás** hivatkozásai rögzítik, köztük gyártói dokumentumok forgalmazói másolatait is. A `sparkfun-bob-11189.pdf` a SparkFun termékoldala, a `maxim-max3232.pdf` a rajta lévő IC adatlapja. A `klavio-23lc064-025-8w-f10.pdf` a motor adatlapja; a fájlnév a motor típusjele, nem memória-IC.

A rev B automatikus letöltési naplói és az eredeti nevű letöltések a [C.1](../../archiv/rev-b/kicad/datasheets/manifest.json) és a [P1](../../archiv/rev-b/tap-radio/datasheets/manifest.json) archív projektjében maradtak. A régi, TSR 1-2450 néven letöltött [YLPTEC katalóguslap](../../archiv/rev-b/tap-radio/datasheets/ylptec-tsr-1-24xx-nem-traco.pdf) más gyártóhoz tartozik; az U8 forrása a [TRACO Power TSR 1 adatlapja](traco-tsr1.pdf).

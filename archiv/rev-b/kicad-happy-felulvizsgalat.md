# KELE C.1 és P1 rev B · kicad-happy tervellenőrzés

**Projekt:** C.1 főpanel és P1 táp- és rádiópanel, KiCad 10.0.8, egylapos kapcsolási rajzok, kétrétegű panelek (155 × 84 mm)
**Dátum:** 2026. november 27.
**Eszköz:** [kicad-happy](https://github.com/aklofas/kicad-happy) 3.0.2 (6b9767e), Python 3.15
**Lefuttatott elemzők:** `analyze_schematic.py`, `analyze_pcb.py --full --schematic`, `cross_analysis.py`, `analyze_emc.py`, `analyze_thermal.py`, `analyze_gerbers.py` (ideiglenesen generált CAM-kimeneten), `diff_analysis.py`, `lifecycle_audit.py`, `sync_datasheets_lcsc.py`, BOM-visszaírás: `edit_properties.py`
**Utolsó futás:** C.1 `2026-11-27_0847`, P1 `2026-11-27_0849`
**Elemzési adatok:** `archiv/rev-b/fopanel/analysis/` és `archiv/rev-b/tap-radio/analysis/` (a JSON-fájlokat a git nem követi, a `manifest.json`-t igen)

## Áttekintés

A C.1 foglalatos ATmega1284P-vel méri a Leuze ODSL 8 lézer RS-232 adatát (MAX3232), a Kübler IS40 két 4–20 mA-es jelét (180 Ω sönt, ADG7421F védelem, 4,096 V-os LM4040 referencia), naplóz I²C FRAM-ba, BLE-n kommunikál (HM-10), és opto-bemenetes léptetőmeghajtót vezérel. A P1 a 24 V-os láncból védett szenzortápot, 5 V-ot (TRACO TSR 1-2450) és 3,3 V-ot (MCP1700) állít elő. Mindkét panel kis sebességű: a leggyorsabb jel a 16 MHz-es rezonátor, az UART-ok 9600 baudon, az I²C 100 kHz-en jár.

## A futás közben elvégzett javítások

| Panel | Lelet | Javítás | Ellenőrzés |
| --- | --- | --- | --- |
| C.1 | VP-001: via a forrasztási padban, nyitott maszkkal (Q2:3, Q3:3, R9:1, R34:1, R35:1, R40:2, U2:7, U3:6) | A via-k 0,9–1,3 mm-rel a pad mellé kerültek, rövid F.Cu- és B.Cu-csonkkal. Az R40 a rev B új alkatrésze, a többi rev A örökség. | `diff_analysis`: 8 VP-001 megszűnt; DRC 0, kapcsolási rajz–NYÁK összevetés 0 eltérés |
| C.1 | RS-001: a `+5D` sínnek nincs bejelentett forrása | PWR_FLAG (#FLG02) a `+5D`-n; a sínt az RT1 PTC táplálja | ERC 0, RS-001 a `+5D`-re megszűnt |
| P1 | GP-002: nincs földsík; VS-001 | 0V-os kitöltés a B.Cu rétegen a teljes panelen, a HM-10 antennája alatt (x 28–61, y 74–92 mm) kitöltést tiltó zónával | GP-002 és VS-001 megszűnt; DRC 0 |
| P1 | ES-002: a D2 TVS közelében nincs földvia | Két 0V-os via a D2 anódpadja mellett, 0,6 mm-es csonkkal | ES-002 megszűnt |
| C.1, P1 | SS-001 / DS-001: nincs MPN (0/76, 0/15) | Ellenőrzött gyártói szám és gyártó rejtett `MPN` / `Manufacturer` mezőként mind a 83 C.1- és 17 P1-pozíción, a kapcsolási rajzon és a NYÁK-lábnyomon is (az F2/F3-on `Holder` mező a TR5-foglalattal). A TP1 csupasz pad, `in_bom no`. A 180 Ω-os söntök értéke „180R 1% 1W” lett, mert 0,1%-os 2512-es tok nem kapható; a Q1–Q3 értéke „2N7002”. | SS-001, DS-001 és DS-002 megszűnt; XV-004 minden párt összevet (csak a BOM-on kívüli TP1 marad ki); ERC 0, DRC 0, összevetés 0 |

A P1 földsíkja után az EMC-pontszám előbb 56,5-ről 52-re esett, a földviákkal 58 lett. Az esés oka, hogy a sík miatt a referenciasík-ellenőrzés (GP-001) először futott le jelvezetékekre; korábban a „nincs sík” miatt ki volt hagyva. Nem romlásról van szó.

## Kritikus és figyelmeztető leletek (szűrés után)

| Súly | Lelet | Teendő |
| --- | --- | --- |
| WARNING | PM-002: az U5 DIP-40 foglalatának kontúrja 0,3 mm-re van a szalagrés szélétől (x = 75,0 ↔ 75,28 mm). Rev A geometria. | A foglalat valós testhossza és a résbe kerülő élvédő bepróbálása a gépen. Ha ütközik, rövidebb testű foglalat vagy a rés 1 mm-rel jobbra tolása. |
| WARNING | FD-001: nincs illesztőjel (fiducial). | Kézi beültetésnél nem szükséges; gépi beültetéshez 3 db 1 mm-es illesztőjel kell az F.Cu rétegre. |
| SUGGESTION | P1 DC-001: az U1 TSR 1-2450 5 V-os kimenetéhez legközelebbi kondenzátor (C2) 8,9 mm-re van. | A TSR 1 külső kimeneti kondenzátor nélkül is stabil, de rev C-ben egy 10 µF-os kerámia közvetlenül a 3-as lábnál javasolt. |
| SUGGESTION | P1 DC-001: az U3 hidegítése 5,9 mm-re van. | Rev C-ben a C4 a 3,3 V-os lábhoz közelebb. |
| SUGGESTION | TE-001: 85 hálózatból 1-en van mérőpont (C.1), 12-ből 0-n (P1). | Élesztéshez mérőpont legalább a +24S, +5L, +3V3, AREF, AVCC, ADC_X, ADC_Y, STEP hálózaton. |

Kritikus (CRITICAL) hiba nem maradt.

## Áramellátási fa

```
24 V telep → F0 → A1 → S0 → F4 → W01 → P1.J1
  P1: D1 1N5819 → VPROT ─┬─ D2 SMBJ28A → 0V (új földviákkal)
                          ├─ F2 T250 mA → 24S → C.1.J3/1 → Leuze (≤ 50 mA), Kübler (≤ 60 mA)
                          └─ F3 T315 mA → 24L → U1 TSR 1-2450 → 5L
                                 5L → C.1.J3/3 → +5L → ATmega VCC, MAX3232, FRAM, VHCT125, ADG7421F
                                     +5L → RT1 PTC → +5D → J7 optobemenetek
                                     +5L → FB1 → AVCC (C15)
                                     +5L → R38 1 kΩ → AREF = U6 LM4040 4,096 V
                                 5L → U2 MCP1700 → 3V3 → HM-10, U3 LVC1G17, C.1 +3V3
```

Az elemző az U6-ot 4,1 V-os feszültségreferenciaként (AD-DET), az U2-t LDO-ként (PR-DET) ismerte fel.

## Ellenőrzési alap

| Kategória | Mire vonatkozik |
| --- | --- |
| Adatlappal ellenőrizve | Leuze ODSL 8 (bekötés, táp, időzítés, teach), Kübler IS40 (bekötés, kimenet, pontosság), ADG7421F (lábkiosztás, tápfeszültség-tartomány), LM4040 (SOT-23 lábkiosztás, minimális áram), ATmega1284P (biztosítékbitek, BOD); lásd [felülvizsgálat](felulvizsgalat.md) és [szenzorok](../../docs/szenzorok.md) |
| Nyers fájl alapján ellenőrizve | Kapcsolási rajz–NYÁK egyezés (KiCad DRC parity 0), 84 alkatrész, 88 lábnyom a C.1-en (4 szerelőfurattal), panelkontúr 155 × 84 mm |
| Elemzőből átvéve | Feszültségosztók, RC-szűrők, hidegítés, a Gerber-rétegek teljessége |
| Csak következtetés | A GP-001/RP-001 leletek kis sebességű jelekre gyakorolt hatása (lásd lent) |

Adatlapra hivatkozó „ellenőrizve” jelzést továbbra is csak a fent felsorolt, kézzel átnézett alkatrészekre használunk; a letöltött adatlapokból az eszköz még nem készített kivonatot.

## Téves riasztások és szakmai felülbírálatok

| Lelet | Indoklás |
| --- | --- |
| GP-001 (C.1: 25 error, 10 warning; P1: 7 error), RP-001 | Kétrétegű panel, a B.Cu kitöltés a földsík, a jelek egy része ezen a rétegen fut. A jelek lassúak (≤ 9600 baud, 100 kHz, kHz-es STEP, DC-analóg), így a visszatérő áram kerülője nem okoz jelintegritási gondot. A STEP/DIR/ENA a J7-ig optobemenetre fut; a szalagon a közös 5 V adja a visszavezetést. |
| RP-002 XTAL1/XTAL2 | A rezonátor két vezetéke 5 és 6 mm hosszú a B.Cu rétegen; ez kis maradék kockázat, gyakorlati hatása nincs. |
| CK-003 SCK a J9 mellett | Az SCK a J9 ISP-csatlakozó saját órajele. |
| CG-AUD J7-en nincs földér | Szándékos: közös anódos optobemenetek. |
| RS-001 VM | A MAX3232 töltéspumpájának V− kimenete, nem tápsín. |
| P1 RS-001 VIN | A J1 bemeneti csatlakozó táplálja. |
| VD-DET (7 db) | Az R18/R19 stb. „osztók” a 3 × 3-as söntláncok soros tagjai; valódi osztó csak az R7/R8. |
| RC-DET R38/C16 1,59 kHz | Az R38 a sönt-referencia előtét-ellenállása, nem szűrő. |
| PM-002 Q1 0,88 mm | A rézpad 1,1 mm-re van a szalagréstől, a 0,5 mm-es él-távolsági szabály teljesül. |
| GR-004 P1 paszta | A P1 padjainak többsége furatszerelt, azokra nem kerül paszta. |
| VS-002 P1 ritka varratvia | Kis frekvencia, a kitöltés a furatszerelt padokon át kapcsolódik. |

## PCB és gyártás

- A Gerber-elemzés a mindkét panelből ideiglenesen generált CAM-kimenet alapján: 2 réz réteg, a kontúr 155,05 × 84,05 mm, hiányzó réteg nincs. A gyártáshoz a végleges CAM-csomagot a KiCad-projektekből kell előállítani.
- DFM-001: a 155 × 84 mm-es méret a 100 × 100 mm-es kedvezményes kategória fölött van; ez a beépítésből adódik.
- A C.1 B.Cu GND-kitöltése 49 varratvia-val kapcsolódik (TS-DET).

## Nem végzett elemzések és korlátok

- **SPICE-szimuláció:** nem futott. A gépen nincs parancssori ngspice, LTspice vagy Xyce; a KiCad csak `ngspice.dll`-t hoz. Telepítés után az R7/R8 UART-osztó és az RC-szűrők (R2/C6, R4/C7) szimulálhatók.
- **Hőelemzés:** az elemző az MPN-ekkel is lefutott, de 0 alkatrészt értékelt, mert ehhez adatlap-kivonat (`datasheets/extracted/`) kellene. Kézi becslés: MCP1700 kb. 85 mW (TO-92), sönt 20 mA-nél 72 mW, TSR 1-2450 veszteség kb. 0,3 W; egyik sem kritikus.
- **Életciklus-audit:** lefutott (C.1: 33, P1: 13 egyedi MPN), de mind „unknown”, mert a gépen nincs DigiKey-, Mouser- vagy element14-API-kulcs (LC-004). Kulccsal (`DIGIKEY_CLIENT_ID` stb.) ugyanez a parancs ad állapotot. Kézi megjegyzés: az ATmega1284P-PU és a MAX3232ESE+ aktív, a DIP-40 tok hosszú távú elérhetőségét a Microchip nem garantálja.
- **Adatlap-szinkron:** az LCSC-szinkron (`sync_datasheets_lcsc.py`) 12 adatlapot töltött le: C.1-re a 0805L010YR, 2N7002,215, ADG7421FBCPZ-RL7, ATMEGA1284P-PU, BLM18PG221SN1D, RC0805FR-071ML (`archiv/rev-b/fopanel/datasheets/`), P1-re a négy JST-csatlakozó, a GRM31MR71H104KA01L és a TSR 1-2450 (`archiv/rev-b/tap-radio/datasheets/`). A többi MPN-re az LCSC kereső nem adott találatot, vagy a szkript hibára futott (`AttributeError`). A kulcsfontosságú IC-k adatlapjai kézzel az `elektronika/adatlapok` mappában vannak. Adatlap-kivonat nem készült.
- **Deep Review JSON** (`deep_review.json`) nem készült; az alkatrészszintű összevetést a korábbi felülvizsgálatok végezték.

## Értékelés

Elektromosan mindkét panel konzisztens: az ERC és a DRC 0 hibát ad, a kapcsolási rajz és a NYÁK között 0 eltérés van. A kicad-happy szűrés után nem talált kritikus hibát. Az MPN-ek felvitele óta a beszerzési és adatlap-leletek (SS-001, DS-001, DS-002) megszűntek. A gyártási megrendelés előtt még két dolog hiányzik: az U5 foglalat és a szalagrés mechanikai bepróbálása, valamint a végleges CAM-csomag. Rendelés előtt a TR5-betétek DC-minősítését és az LCSC-n nem talált tételek elérhetőségét a választott forgalmazónál ellenőrizni kell.

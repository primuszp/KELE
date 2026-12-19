# A KELE lézerkábelének bekötése a Sanguinóba

**Archív terv, korai fázis, gyártásra nem való.** Utódja a [rev B](../../rev-b/README.md), az aktuális változat a [rev C](../../../elektronika/rev-c/README.md).

A Leuze ODSL 8/D4-400-S12 távolságadatát a lézer M12/6 érintkezője adja ki RS-232 jelszinten. A KELE-kábel **sárga** ere ezt viszi a panel **J1/3** pontjára. A MAX3232 alakítja át a jelet a Sanguino UART1 bemenetéhez. A lézer és az illesztő külön tápágat kap.

## A kész kábel a panelen

![A fehér ér a J1/2, a sárga a J1/3, a fekete a J1/5 forrasztási ponton](kepek/04-kabel.jpg)

A számozás a **J1 DE-9 csatlakozóhely** érintkezőit jelenti. Az eredeti fotó az RS232 mappában a `20180728_163205448_iOS.jpg`. Az M12 oldali megfeleltetés a kézzel feliratozott [KELE-kábeljegyzetből](../../prototipus/dokumentumok/kabel-bekotes-leutz.jpg) származik. Az azonos számú érintkezők a két csatlakozón külön áramkörhöz tartozhatnak.

| KELE-kábel ere | Lézer M12/8 | Célpont | Szerep az új mérőn |
| --- | --- | --- | --- |
| **Sárga** | 6 · TxD | **J1/3** | Folyamatos távolságadat az illesztő felé. |
| **Fekete** | 3 · GND | **J1/5** és a szenzortáp 0 V pontja | Közös jelreferencia és lézertáp-visszavezetés. A régi jegyzet „árnyék” megjegyzése miatt az M12/3 folytonosságát mérd ki. |
| **Fehér** | 2 · RxD | **J1/2** a lefényképezett szerelésen | Visszirányú adat a lézerhez. Az új, csak vételre használt kábelen szabadon hagyható és külön szigetelendő. |
| **Piros** | 1 · táp+ | Biztosított **+24S** szenzortáp | A fotón szabad véggel látszik. A lézer címkéje 18–30 V DC-t ad meg. |
| **Zöld** | 5 · Teach | Külön szigetelt szabad vég | Külső betanítás. Normál méréskor szabadon marad. |

Az M12/4 kapcsolókimenet és az M12/7–8 RS-485 pár szintén szabadon marad. A színek a lefényképezett KELE-kábelre érvényesek. Például a gyári kábeljegyzék ugyanazt az M12/6 érintkezőt rózsaszínnel jelöli.

## Mit mutat a három szerelési videó?

![MAX3232, az üres J1 csatlakozóhely és a kétsoros fejléc feliratai](kepek/01-max3232.jpg)

**00000.MTS · 00:16 / 00:21.** Az alkatrészoldalon a négyszögletes forrszem jelöli a J1/1-et. Az öt érintkezőből álló sor innen számozható 1-től 5-ig. A panel másik oldalán két, egymás melletti feliratsor látszik. A külső sor feliratai Vcc, Rx, Tx, Gnd.

![Ugyanaz a panel két példányban, üres és beültetett DE-9 csatlakozóhellyel](kepek/02-ket-panel.jpg)

**00001.MTS · 01:20 / 01:24.** Balra az üres J1 furatok, jobbra a DE-9 aljzattal szerelt példány. Aljzatos panelhez illeszkedő dugóra, üres panelhez a megfelelő számozott furatra kerülnek a vezetékek. A dugó forrasztási oldalán az érintkezők elrendezése tükrözött.

![Derékszögű tüskesor a J1 csatlakozóhelyen](kepek/03-j1-tuskesor.jpg)

**00002.MTS · 00:53 / 01:02.** A derékszögű tüskesor a J1 ötös sorának 2–5. helyét foglalja el, az 1-es négyszögletes forrszem szabadon látszik. A szerelési képsor a tüskesor elhelyezését mutatja. A színes erek tényleges helyét a fenti közeli fotó rögzíti.

## A Sanguino tényleges bekötése a próbapadon

![A Sanguino és a MAX3232 közötti próbavezetékek, jobb oldalon a lézerkábel csatlakozója](kepek/05-sanguino-osszekotes.jpg)

**Videos2/00015.MTS · 02:01.** Balra a Sanguino, jobbra a MAX3232. Az illesztő bal oldali csatlakozójában a négy logikai vezeték látszik, a jobb oldaliba a lézerkábel érkezik. A lézerkábel sárga ere a J1 oldalon és a logikai oldali sárgászöld próbavezeték az illesztő két külön oldalán van.

![A sárgászöld és narancssárga próbavezeték az RX és TX kivezetésnél](kepek/06-sanguino-uart.jpg)

**Videos2/00015.MTS · 00:50, 01:21 és 02:01.** Az első időpontban a Sanguino RX és TX felirata szabadon látszik. A fenti közeli kép a jelvezetékek behelyezése utáni állapot. A 10 és 11 jelű kivezetés a bekötött pártól jobbra látható. A felvételen használt RX/TX pár az első UART-é; az új KELE-tervben ezt a Bluetooth-modul foglalja el.

| Próbavezeték a logikai oldalon | MAX3232 külső tüskesor | Sanguino a videón | Új KELE-terv (ATmega1284P, DIP-40) |
| --- | --- | --- | --- |
| Sárgászöld | Tx | RX | **PD2/RXD1, 16-os láb** – a lézeradat vétele |
| Narancssárga | Rx | TX | Csak kétirányú kapcsolathoz: PD3/TXD1, 17-es láb |
| Piros | Vcc | 5 V tápág | Szabályozott +5L |
| Fekete | Gnd | Közös próbapadi 0 V | Logikai 0 V, közös a szenzortáp visszavezetésével |

## Az illesztőtől a Sanguino UART1 bemenetéig

```mermaid
flowchart LR
    L["Leuze M12/6 · sárga"] --> J["J1/3 · RS-232 bemenet"]
    J --> R["MAX3232 vevő → külső Tx · sárgászöld"]
    R --> MCU["Sanguino PD2 / RXD1 · DIP-40/16"]
    P["+24S"] --> LP["Lézer M12/1 · piros"]
    V["+5L"] --> VP["Illesztő Vcc"]
    G["Közös 0 V"] --- LG["Lézer M12/3 · fekete / J1/5"]
    G --- PG["Illesztő Gnd és Sanguino GND"]
```

| Bekötés | A videóban szereplő MAX3232 panel | Archív alternatíva: Waveshare RS232 Board |
| --- | --- | --- |
| Logikai táp | Külső tüskesor **Vcc** → +5L, **Gnd** → 0 V | **VCC** → +5L, **GND** → 0 V |
| Mérési adat az MCU felé | Külső sor **Tx** (a videón sárgászöld) → **PD2/RXD1**, fizikai **16-os láb** | **RxOUT** → **PD2/RXD1**, fizikai **16-os láb** |
| Lézeroldal | **J1/3** adat, **J1/5** jelföld | **DE-9/3** adat, **DE-9/5** jelföld |

**A régi panel vevőkimenetének azonosítása.** A 00015.MTS megmutatja a próbavezetékek bekötését. Másik panelpéldányon a jelutat az IC lábain is ellenőrizheted. Áramtalanítva azonosítsd, melyik MAX3232 bemenetre vezet a J1/3. Az IC 13-as lábához (R1IN) a 12-es kimenet (R1OUT), a 8-as lábához (R2IN) a 9-es kimenet (R2OUT) tartozik. Kövesd az így azonosított kimenetet a tüskesorig. A panelen a belső sor külön T2I/R2O/R2I/T2O pontokat is kivezet. A teljes sor megnevezése helyett mindig a kimért érintkezőt használd.

**Első vételi próba.** Áramtalanítva ellenőrizd a sárga ér M12/6 → J1/3 és a fekete ér M12/3 → J1/5 útját, valamint a két tápág elkülönítését. Bekapcsolás után, az MCU csatlakoztatása előtt a logikai kimeneten 0–5 V közötti, nyugalomban magas UART-jelet keress. Ezután kösd a kimenetet a PD2-re, és olvasd a `Serial1` portot **9600 baud, 8N1** beállítással. Érvényes adatfolyamban a két egymást követő mérési bájt legalsó bitje rendre 0 és 1. Ismert távolságú cél elmozdításakor a dekódolt értéknek követnie kell az elmozdulást.

[A teljes Sanguino-bekötés](../bekotes.svg) · [Waveshare panel és jelszintek](https://www.waveshare.com/wiki/RS232_Board) · [A Waveshare kapcsolási rajza](https://files.waveshare.com/upload/d/d3/RS232-Board-Schematic.pdf)

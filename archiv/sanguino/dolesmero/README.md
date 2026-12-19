# A Kübler dőlésmérő azonosítása és a próbapadi bekötés

**Archív terv, korai fázis, gyártásra nem való.** Utódja a [rev B](../../rev-b/README.md), az aktuális változat a [rev C](../../../elektronika/rev-c/README.md).

A címkén **8.IS40.22121**, **10–30 V DC** és **4–20 mA** szerepel. A gyári rendelési kulcs szerint a kód két tengelyt, **±45°** tartományt, áramkimenetet, 10–30 V táplálást és M12 csatlakozót jelöl. A házon lévő nyilak adják meg az X és Y pozitív irányát. [Adatlap, 350–351. oldal](../../../elektronika/adatlapok/kuebler-is40.pdf)

![A konkrét érzékelő típustáblája a csatlakozókiosztással és tengelyirányokkal](tipustabla.jpg)

Forrás: `photos2/20180217_092016214_iOS.jpg`. A szenzor kézben és a csatlakozókábel a `videos2/00021.MTS` 00:50 és 01:19 képkockáin is látszik.

## Kábel a próbapadon

![A sorkapocs öt ere balról jobbra barna, fekete, fehér, kék és szürke](sorkapocs.jpg)

A `videos2/00023.MTS` **00:48** képkockáján a sorkapocs balról jobbra az alábbi sorrendben látható. A funkciók a típustábla és a gyári kábelrajz alapján azonosíthatók.

| Érszín | M12 | Funkció | Új Sanguino-bekötés |
| --- | --- | --- | --- |
| Barna | 1 | Táp+ | Biztosított +24S |
| Fekete | 4 | X áramkimenet | Saját 180 Ω sönt → szűrő → PA0/ADC0, DIP 40 |
| Fehér | 2 | Y áramkimenet | Saját 180 Ω sönt → szűrő → PA1/ADC1, DIP 39 |
| Kék | 3 | GND | Szenzortáp és analóg mérés közös 0 V pontja |
| Szürke | 5 | 0° teach | Üzemben külön szigetelve; 0 V-ra kötés nullázást indít |

Ezek a **szenzorkábel** színei. A régi belső szalagkábel külön színkiosztását a [teljes rajz](../bekotes.svg) mutatja.

## Mit mértek a régi próbán?

A `videos2/00026.MTS` 03:28-nál a két ellenállásos mérőágat, a `00028.MTS` 00:49-nél az Arduino Uno bekötését, a `00034.MTS` 06:51-nél a szenzorra helyezett vízmértéket mutatja. A megelőző klipben a szerelő kézben tartja a kiválasztott ellenállásszalagot: a felirat **220 Ω** (`videos2/00025.MTS`, **00:15**). A régi vezérlési jegyzet is 220 Ω-ot nevez meg. Ez a történeti kapcsolás névleges söntértéke. [Eredeti vezérlési jegyzet](../../prototipus/dokumentumok/kele-vezerles.txt)

![A kiválasztott 220 Ω-os ellenállásszalag a próbapadi videóban](sont-220-ohm.jpg)

![Az Arduino Uno soros monitorán a két szögérték és mögötte az átszámító képlet](uno-meres.jpg)

A `screen/Rec 02-17-18_3.trec` **05:36** képkockáján a soros monitor −1,13 és −5,21 értékeket ír ki. A háttérben látható mindkét tengely korábbi képlete: `fok = 0,1275 × ADC − 68,582`. Ugyanez szerepel az [archív sketch-ben](../../prototipus/arduino-probak/kubler_inclinometer/kubler_inclinometer.ino).

## Névleges átszámítás 180 Ω-os sönttel

A beépített ±45°-os típusnál az egyenes átviteli karakterisztika névleges pontjai a gyári pozitív tengelyirányra vonatkoznak. Az IS40 kimeneténként legfeljebb 200 Ω terhelést enged meg. Az új 180 Ω-os sönt mellett a vezetékellenállásra is marad tartalék. A régi sketch mindkét tengelyhez közvetlenül az ADC-kódot szorozza; a 220 Ω nincs külön paraméterként a programban. A régi együtthatók ezért csak az archív próba reprodukálásához használhatók.

| Szög | Kimeneti áram | Feszültség a 180 Ω-os söntön | Ideális ADC-kód, közelítőleg |
| ---: | ---: | ---: | ---: |
| −45° | 4 mA | 0,72 V | 147 |
| 0° | 12 mA | 2,16 V | 442 |
| +45° | 20 mA | 3,60 V | 737 |

Legyen `N` a 10 bites ADC nyers kódja (0–1023), `Vref` a mért referencia voltban, `R` az adott tengely söntje ohmban. Az ATmega ADC névleges lépésköze `Vref / 1024`. [ATmega1284P adatlap](../../../elektronika/adatlapok/microchip-atmega1284p.pdf)

```text
U_V    ≈ N × Vref / 1024
I_mA   ≈ 1000 × U_V / R
szög_° ≈ (I_mA − 12) × 45 / 8
```

**180 Ω és 5,00 V referencia mellett** mindkét tengely induló képlete `szög_° ≈ 0,15258789 × N − 67,5`. X-hez az ADC0 (PA0), Y-hoz az ADC1 (PA1) kódját helyettesítsd be. A táblázat kerekített kódjai és a képlet között egy ADC-lépésen belüli eltérés várható.

## Tengelyenkénti kalibrálás a felszerelt kocsin

1. Rögzítsd a szenzort a végleges helyzetében, és jelöld a kocsin a kívánt +X és +Y irányt. Használj ismert szögű befogót vagy ellenőrzött referencia-dőlésmérőt. Hagyd a bekapcsolt érzékelőt 30 percig bemelegedni. Jegyezd fel a mért referenciát és a két sönt értékét. A teach bemenet maradjon szabadon.
2. Vízszintes helyzetben várd meg a mechanika és a szűrt értékek beállását. Rögzíts például 100 egymást követő nyers mintát tengelyenként és számíts átlagot. Ezek a nullpontok: `NX0` és `NY0`.
3. Döntsd a kocsit ismert negatív és pozitív **X** szögre, például −20° és +20° közé, az Y dőlést tartsd nullán. Mindkét helyzetben átlagolj azonos módon. Jegyezd fel a tényleges referenciaszögeket és az X-kódokat. Ismételd meg **Y** irányban, vízszintes X tengellyel. Mindkét nyers csatornát naplózd, hogy a felcserélt vagy elfordított tengely felismerhető legyen.
4. Az egyes tengelyekre külön számold a meredekséget az ismert szögek különbségéből. Az előjelet az adatok határozzák meg. Azonos vagy alig eltérő végpontkódokkal ellenőrizd a bekötést és ismételd meg a próbát.

```text
kX = (αX_plusz − αX_mínusz) / (NX_plusz − NX_mínusz)
kY = (αY_plusz − αY_mínusz) / (NY_plusz − NY_mínusz)

X_fok = kX × (NX − NX0)
Y_fok = kY × (NY − NY0)
```

5. Ellenőrizd a számított szöget független pontokon (például ±10°), majd térj vissza vízszintesre. Naplózd a referencia és a számított érték eltérését fokban, valamint a másik tengely elmozdulását. A kalibrációhoz mentsd a dátumot, a nyers átlagokat, a referenciaszögeket és a négy paramétert (`kX, NX0, kY, NY0`). Az üzemi képlet a nyers kódra alkalmazandó. Mért kalibrációs együtthatókat az új elektronikáról még nem vettünk fel.

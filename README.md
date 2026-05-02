# KELE

**English summary:** KELE is an archived hardware and software project for a road or track cross-section scanning device. The repository contains Arduino sketches for sensors and motion-control experiments, a C# Windows Forms desktop application for serial communication and measurement handling, plus mechanical, wiring, PCB, photo and video documentation.

**Demo video:** [KELE prototype in operation](https://www.youtube.com/watch?v=7qt-DjLZIYU)

## Áttekintés

A KELE projekt egy keresztmetszeti egyenetlenség letapogató eszköz dokumentációja és forráskód-gyűjteménye. A rendszer egy mérőgerendára épített mozgó kocsival dolgozik: a kocsi lézeres távolságmérővel és dőlésmérővel mér, a mozgást léptetőmotoros hajtás végzi, az adatok pedig soros/Bluetooth kapcsolaton keresztül jutnak a vezérlő vagy kiértékelő szoftverhez.

A prototípust a Soproni Egyetem Erdőmérnöki Kar Erdőfeltárási Kutatócsoportja készítette. Közreműködők: Markó Gergely, Primusz Péter és Péterfalvi József.

A repository nem egyetlen modern, készre csomagolt alkalmazás, hanem egy fejlesztési archívum: tartalmaz kísérleti Arduino kódokat, C# desktop alkalmazásokat, hardverrajzokat, bekötési jegyzeteket, mérési fájlokat, fotókat és videót is.

## Fő részek

- `Code/` - Arduino sketch-ek a szenzorokhoz és motorvezérlési kísérletekhez.
- `Programozás/KELE Source2/` - a legteljesebb C# Windows Forms KELE alkalmazás forrása.
- `Programozás/KELE Source1/` - korábbi C# WinForms/ZedGraph fejlesztési változat.
- `Programozás/KELE Desktop/` - lefordított desktop program és kapcsolódó fájlok.
- `Documents/` - műszaki jegyzetek, táblázatok, CAD/NYÁK fájlok és bekötési dokumentumok.
- `Layout/` - mechanikai/nyáktervi layout fájlok és tervek.
- `Képek/` - építési és mérési fotódokumentáció.
- `Videók/` - demonstrációs videó.
- `Alkatrészek/`, `Ötletek/`, `Jegyzetek/` - alkatrész-, ötlet- és fejlesztési jegyzetek.

## Hardver koncepció

A `Documents/KELE vezérlés.txt` alapján a rendszer fő moduljai:

- Mérőgerenda: kb. 3 méter hosszú sín, amelyen a mérőkocsi fut.
- Mozgó kocsi: csavarorsós/léptetőmotoros hajtással mozgatott szenzoregység.
- Lézeres távolságmérő: soros/RS232 jelet ad, MAX232 illesztésen keresztül TTL szintre alakítva.
- Dőlésmérő: analóg 4-20 mA jel X és Y tengelyre, ellenálláson mért feszültséggel A/D bemenetre kötve.
- Végállás- és pozícióérzékelés: optokapuk a túlfutás elleni védelemhez, valamint START/END pozíciókhoz.
- Vezérlés: PIC/Arduino kísérletek, Bluetooth/soros kommunikáció, STEP/DIR motorvezérlés.

## Arduino kódok

A `Code/` mappában több részegységhez vannak sketch-ek:

- `kubler_inclinometer/` - két analóg csatornás dőlésmérő olvasása, szűrés `ResponsiveAnalogRead` könyvtárral.
- `leutz_laser1/` és `leutz_laser2/` - Leutz lézeres távolságmérő soros protokolljának olvasása.
- `nema34_arduino/` - NEMA34 léptetőmotoros tesztprogramok, `AccelStepper` használattal.
- `stepper_motor_tests/` - alap léptetőmotoros próbák és gyors tesztprogramok.

Az Arduino kódok többnyire prototípus- vagy részegységtesztek. Fordítás előtt ellenőrizni kell az adott sketch könyvtárait, a használt lábkiosztást és a konkrét hardververziót.

## Desktop alkalmazás

A fő C# alkalmazás helye:

```text
Programozás/KELE Source2/KELE.sln
```

Jellemzők:

- Windows Forms alkalmazás.
- C# projekt, .NET Framework 3.5 célverzióval.
- Soros port kezelés COM port és baud rate választással.
- KELE projektfájlok mentése és megnyitása `.kele` kiterjesztéssel.
- Mérési szelvények, dőlésmérő-adatok és lézeres mérési pontok kezelése.
- ZedGraph DLL használata grafikus megjelenítéshez.

A forrás alapján a mérési adatmodellben szerepel:

- szelvényérték és szelvénytáv,
- X/Y dőlésmérő adat,
- lézerrel mért ferde távolság,
- léptetőmotor-pozíció,
- számított bal/jobb oldali pontlisták.

## Fordítás és futtatás

### C# alkalmazás

1. Nyisd meg a `Programozás/KELE Source2/KELE.sln` fájlt Visual Studio-ban.
2. Használj olyan Visual Studio/.NET környezetet, amely tud .NET Framework 3.5 célverzióra fordítani.
3. Ellenőrizd, hogy a `ZedGraph.dll` elérhető-e a projekt számára. A repository tartalmaz ZedGraph DLL-eket, de a projektfájlban szereplő hint path környezetfüggő lehet.
4. Fordítás után a program a `bin/Debug` vagy `bin/Release` mappából indítható.

### Arduino sketch-ek

1. Nyisd meg az adott `.ino` fájlt Arduino IDE-ben vagy kompatibilis fejlesztőkörnyezetben.
2. Telepítsd a szükséges könyvtárakat, például:
   - `ResponsiveAnalogRead`,
   - `AccelStepper`.
3. Ellenőrizd a lábkiosztást, a szenzor bekötését és a soros port sebességét.
4. Töltsd fel a sketch-et a megfelelő mikrokontrollerre.

## Adat- és fájlformátumok

- `.kele` - KELE projekt/mérési fájl.
- `.bak` - automatikus vagy kézi biztonsági mentések.
- `.xlsx` - mérési, időzítési vagy dokumentációs táblázatok.
- `.dwg`, `.lay`, `.pcb` - műszaki rajzok, layoutok és NYÁK-tervek.
- `.ino` - Arduino forráskódok.
- `.cs`, `.sln`, `.csproj` - C# Windows Forms alkalmazás forrásai.

## Megjegyzések a repository állapotához

- A repo archív jellegű, ezért build outputok, régi backupok, bináris fájlok és dokumentációs médiafájlok is vannak benne.
- A `Videók/` mappában található WMV fájl nagyobb, mint a GitHub által ajánlott 50 MB-os méret, de a 100 MB-os korlát alatt marad.
- A `bin/` és `obj/` mappák több helyen verziózva vannak; új fejlesztésnél érdemes lenne külön tisztítási lépésben rendezni a `.gitignore`-t és a bináris artefaktumokat.
- A forrásokban magyar kommentek és régi Visual Studio projektbeállítások szerepelnek.

## Javasolt következő lépések

- A C# projekt buildelhetőségének ellenőrzése modern Windows/Visual Studio környezetben.
- A ZedGraph hivatkozás rendezése repository-n belüli stabil elérési útra.
- A bináris build outputok és nagy médiafájlok szétválasztása, szükség esetén Git LFS használatával.
- A hardververziók, lábkiosztások és bekötési rajzok összevezetése egy külön `docs/` struktúrába.

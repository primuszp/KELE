# Archívum

Három korszak, időrendben. Az [aktuális rev C](../elektronika/rev-c/README.md) nem itt van.

1. [prototipus/](prototipus/): az eredeti gép, 2008–2017.
2. [sanguino/](sanguino/README.md): az A.3 és a B.1 hordozópanel terve a kész Sanguino-modulhoz.
3. [rev-b/](rev-b/README.md): a kétpaneles C.1 + P1.

**Az itteni KiCad-tervek (A.3, B.1, C.1, P1) korai fázisok: panelt csak a rev C-ből szabad gyártani.** A C.1 kapcsolási rajzát a rev C bekötésellenőrzése még használja, ezért nem törölhető.

| Gyűjtemény | Tartalom |
| --- | --- |
| [Windows-alkalmazások és források](prototipus/programozas/) | KELE Source1, Source2, desktop kiadás, kapcsolódó formátumok és korabeli buildtermékek. |
| [Arduino-próbák](prototipus/arduino-probak/) | A motor, a lézer és a dőlésmérő önálló programjai. |
| [Eredeti dokumentumok és mérések](prototipus/dokumentumok/) | Munkafüzetek, bekötési jegyzetek, rajzok, mérési próbák. |
| [Alkatrészek](prototipus/alkatreszek/) · [fotók](prototipus/kepek/) · [videók](prototipus/videok/) | Az eredeti eszközök azonosításához és az építés visszakövetéséhez. |
| [Jegyzetek](prototipus/jegyzetek/) · [ötletek](prototipus/otletek/) · [Sprint-Layout-anyagok](prototipus/sprint-layout/) | Tervezési háttér és eredeti szerkeszthető állományok. |
| [Sanguino-tervek](sanguino/README.md) | Az [A.3 és B.1 panelek](sanguino/hordozopanel/README.md), a kész Sanguino-modulhoz készült [szerelési rajzok](sanguino/mechanika/), történeti ellenőrzések. A Gerber–Excellon ZIP az A.3-hoz tartozik. |
| [Rev B (C.1 + P1)](rev-b/README.md) | A kétpaneles rev B: [C.1 főpanel](rev-b/fopanel/README.md), [P1 táp- és rádiópanel](rev-b/tap-radio/README.md) KiCad-projektje, [alkatrészjegyzéke](rev-b/alkatreszjegyzek.md), [mechanikai beépítése](rev-b/mechanika/README.md), [méretellenőrzése](rev-b/meretellenorzes.md), [felülvizsgálata](rev-b/felulvizsgalat.md) és [kicad-happy ellenőrzése](rev-b/kicad-happy-felulvizsgalat.md). A rev C a [kapcsolasproba.py](../elektronika/rev-c/kapcsolasproba.py)-ban a C.1 kábeloldali bekötéséhez igazodik. |

Az eredeti [Source2 megoldás](prototipus/programozas/kele-source2/KELE.sln) fordításához Windows és .NET Framework 3.5-öt célzó MSBuild szükséges. A ZedGraph DLL a megoldás mellett található. A forrásmappák belső szerkezete megmaradt. A [részletes forrásjegyzék](forrasjegyzek.md) egyenként is hivatkozik a mérési mintákra és munkafüzetekre.

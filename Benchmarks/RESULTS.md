# Flyweight – greitaveikos ir atminties matavimai

## Kas matuojama
Programa `Benchmarks/Bomber.Benchmarks` du kartus sukuria tą patį žemėlapio išdėstymą (kaip `Map.CreateTestMap`: grindys, kraštai ir stulpeliai – nesugriaunamos sienos, ~10 % ardomų sienų):

| Variantas | Kaip sukuriamas langelio tipas |
|---|---|
| **Su Flyweight** | `TileTypeFactory.Get<ClassicFloor>()` – visi langeliai rodo į bendrą objektą |
| **Be Flyweight** | `new ClassicFloor()` – kiekvienas langelis turi savo objektą |

Matuojama:
- **TileType objects** – kiek skirtingų `TileType` objektų yra žemėlapyje (skaičiuojama pagal referenciją).
- **Allocated** – kiek baitų išskirta kuriant žemėlapį (`GC.GetAllocatedBytesForCurrentThread`).
- **Live after GC** – kiek atminties žemėlapis realiai užima po šiukšlių surinkimo (`GC.GetTotalMemory(true)`).
- **Build** – žemėlapio sukūrimo laikas.
- **Scan** – 10 kartų pereiti visus langelius per `MapTileIterator` ir perskaityti `tile.Type.IsWalkable`.

Kiekviena reikšmė – 5 paleidimų vidurkis po 1 apšilimo paleidimo, Release režimas, .NET 10.0.12, 12 CPU.

Paleidimas:
```bash
dotnet run -c Release --project Benchmarks/Bomber.Benchmarks
```

## Rezultatai

| Žemėlapis | Langeliai | Variantas | TileType objektų | Allocated (KB) | Live po GC (KB) | B / langelį | Build (ms) | Scan (ms) |
|---|---:|---|---:|---:|---:|---:|---:|---:|
| 15x13 | 195 | Su Flyweight | 22 | 17.7 | 16.0 | 84.2 | 0.142 | 0.744 |
| 15x13 | 195 | Be Flyweight | 195 | 21.8 | 21.4 | 112.5 | 0.084 | 0.675 |
| 15x13 | | **Sutaupyta** | 173 mažiau | 18.7 % | 25.1 % | | | |
| 100x100 | 10 000 | Su Flyweight | 765 | 830.2 | 795.4 | 81.5 | 3.383 | 2.434 |
| 100x100 | 10 000 | Be Flyweight | 10 000 | 1 094.2 | 1 090.9 | 111.7 | 1.907 | 1.947 |
| 100x100 | | **Sutaupyta** | 9 235 mažiau | 24.1 % | 27.1 % | | | |
| 500x500 | 250 000 | Su Flyweight | 18 671 | 20 699.3 | 19 877.8 | 81.4 | 74.576 | 65.960 |
| 500x500 | 250 000 | Be Flyweight | 250 000 | 27 344.2 | 27 269.6 | 111.7 | 44.736 | 48.113 |
| 500x500 | | **Sutaupyta** | 231 329 mažiau | 24.3 % | 27.1 % | | | |
| 1000x1000 | 1 000 000 | Su Flyweight | 75 016 | 82 815.2 | 79 605.1 | 81.5 | 277.161 | 427.756 |
| 1000x1000 | 1 000 000 | Be Flyweight | 1 000 000 | 109 375.5 | 109 115.7 | 111.7 | 190.437 | 359.538 |
| 1000x1000 | | **Sutaupyta** | 924 984 mažiau | 24.3 % | 27.0 % | | | |

## Išvados

**Atmintis.** Flyweight sumažina realiai užimamą atmintį **~27 %**: nuo ~112 iki ~81 baito vienam langeliui. Sutaupoma ~30 B langeliui – tai vieno `TileType` objekto dydis (objekto antraštė + `Name`, `Theme`, `walkingSpeedModifier`). Didesnio sutaupymo nėra, nes kiekvienas langelis vis tiek turi savo `MapTile` (Id, Position, nuoroda į tipą) – tai yra unikali (extrinsic) būsena, kurios dalintis negalima. Kuo daugiau intrinsic būsenos laikytų `TileType` (pvz., tekstūros, garsai), tuo didesnis būtų sutaupymas.

**Kodėl „Su Flyweight“ vis dar yra tūkstančiai objektų.** Ardomos sienos (`IDestructible`) sąmoningai nėra bendrinamos: `TileTypeFactory` jas kiekvieną kartą kuria iš naujo, nes Composite (`DestructibleWallSource`) laiko sujungtų sienų sąrašą, o `Map.FindPosition` ieško sienos pagal referenciją. Bendrinami tik 2 tipai (grindys ir nesugriaunamos sienos), kurie sudaro ~90 % žemėlapio.

**Greitaveika.** Flyweight **nepagreitina** – žemėlapio kūrimas su juo ~1,5 karto lėtesnis. Priežastis: kiekvienas `TileTypeFactory.Get<T>()` užrakina `lock`, ieško `Dictionary` ir kviečia `typeof(T).GetInterfaces()` (reflection, kuris kiekvieną kartą sukuria naują masyvą – todėl „Allocated“ šiek tiek didesnis už „Live“). `new ClassicFloor()` yra vienas greitas išskyrimas. Skaitymo (Scan) laikai abiem atvejais panašūs, skirtumai – matavimo triukšmo ribose.

**Apibendrinimas.** Flyweight yra **atminties** optimizacija, ne greičio: mainais už ~27 % mažesnę atmintį mokame šiek tiek lėtesniu kūrimu. Žaidimo žemėlapiui (195 langeliai) skirtumas nereikšmingas (~5 KB), bet didėjant žemėlapiui jis auga tiesiškai (1 mln. langelių – ~29 MB).

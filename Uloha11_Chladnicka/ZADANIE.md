# Úloha 11 · Chladnička

**Úroveň:** Ladenie · ⭐⭐⭐ · asi 15 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

Trieda `Chladnicka` drží zoznam potravín. Vie ich vypísať a vyhodiť tie, ktoré sú
po záruke (dní do spotreby je menej ako 0). Program nefunguje správne. Tvojím cieľom
je opraviť ho tak, aby vypísal presne tento výstup:

```text
V chladničke:
- mlieko (dni do spotreby: 2)
- jogurt (dni do spotreby: -1)
- syr (dni do spotreby: -3)
- šunka (dni do spotreby: 4)
- vajcia (dni do spotreby: -2)
- maslo (dni do spotreby: 10)
Vyhodené potraviny: 3
Po upratovaní:
- mlieko (dni do spotreby: 2)
- šunka (dni do spotreby: 4)
- maslo (dni do spotreby: 10)
```

Výstup musí sedieť presne: medzery, bodky, veľké písmená aj diakritika.
**Funkciu `Main` nemeň.** Keď výstup sedí, urob commit `Úloha 11: oprava chladničky` a Push.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- V triede `Chladnicka` sú **2 chyby**, každá v inej funkcii.
- Jedna je jednoduchá a uvidíš ju hneď v prvom výpise. Druhá je zákerná:
  vyhodia sa iba dve potraviny a jedna potravina po záruke v chladničke ostane.
- Na čo sa pozrieť:
  - Od akého indexu sa začína zoznam?
  - Daj breakpoint do funkcie `VyhodPoZaruke` a krokuj ju. Sleduj `i` a obsah zoznamu
    `Potraviny`. Čo sa stane so `syrom`, keď sa odstráni `jogurt`, ktorý je pred ním?
  - Prečítaj si komentár pri `RemoveAt`: kam sa posunú prvky za odstráneným prvkom?

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

| Riadok | Chyba | Správne |
|--------|-------|---------|
| 23 | výpis začína indexom 1, prvá potravina sa nevypíše | `for (int i = 0; i < Potraviny.Count; i++)` |
| 35 | po `RemoveAt(i)` sa ďalšia potravina posunie na index `i`, ale cyklus pokračuje `i + 1`, takže ju preskočí | prechádzaj zoznam odzadu: `for (int i = Potraviny.Count - 1; i >= 0; i--)` |

Druhá správna možnosť: nechaj cyklus dopredu a hneď za `RemoveAt(i);` pridaj `i--;`.
Index sa tak vráti o jedno späť a posunutú potravinu cyklus skontroluje.

Prečo: keď zo zoznamu odstrániš prvok, všetky prvky za ním sa posunú o jedno miesto
dopredu. Cyklus, ktorý ide dopredu, potom prvok hneď za odstráneným preskočí. Keď ide
cyklus odzadu, posúvajú sa iba prvky, ktoré už skontroloval.

</details>

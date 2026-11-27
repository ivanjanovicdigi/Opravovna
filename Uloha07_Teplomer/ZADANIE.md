# Úloha 07 · Teplomer

**Úroveň:** Ladenie · ⭐⭐ · asi 10 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

Program vypíše teploty za týždeň, najvyššiu a najnižšiu teplotu a počet dní pod nulou.
Nefunguje správne. Tvojím cieľom je opraviť ho tak, aby vypísal presne tento výstup:

```text
Týždeň v januári: -3 -7 -1 -5 -9 -2 -4
Najvyššia: -1 °C
Najnižšia: -9 °C
Dni pod nulou: 7
Týždeň v apríli: 4 9 -2 12 15 7 10
Najvyššia: 15 °C
Najnižšia: -2 °C
Dni pod nulou: 1
```

Výstup musí sedieť presne: medzery, bodky, veľké písmená aj diakritika.
**Funkciu `Main` nemeň.** Keď výstup sedí, urob commit `Úloha 07: oprava teplomera` a Push.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- V programe sú **2 chyby**. Jedna z troch počítacích funkcií je v poriadku.
- Program nespadne, iba vypíše zlé čísla. Porovnaj jeho výstup s očakávaným:
  ktoré čísla sú zlé a v ktorom týždni?
- Na čo sa pozrieť:
  - Čo vráti funkcia `Najvyssia`, ak sú všetky teploty pod nulou? Akú počiatočnú hodnotu má `max`?
  - Porovnaj funkcie `Najvyssia` a `Najnizsia` riadok po riadku.

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

| Riadok | Chyba | Správne |
|--------|-------|---------|
| 6 | `max` začína na 0, preto pri samých záporných teplotách vyjde 0 | `int max = teploty[0];` |
| 23 | vo funkcii `Najnizsia` je opačné porovnanie | `if (teploty[i] < min)` |

Funkcia `PocetDniPodNulou` je správne.

Prečo: hľadanie najväčšej alebo najmenšej hodnoty má začínať prvým prvkom poľa,
nie vymysleným číslom. Číslo 0 funguje iba vtedy, keď sú všetky teploty kladné.
Pri hľadaní najmenšej hodnoty nahrádzame `min` menším číslom, preto `<`.

</details>

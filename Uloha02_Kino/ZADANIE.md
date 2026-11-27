# Úloha 02 · Kino

**Úroveň:** Kompilácia · ⭐ · asi 5 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

Program počíta, koľko zaplatíš za lístky do kina. Nedá sa spustiť.
Tvojím cieľom je opraviť ho tak, aby vypísal presne tento výstup:

```text
Film: Duna
Počet lístkov: 3
Zaplatíš: 20.5 €
```

Výstup musí sedieť presne: medzery, bodky, veľké písmená aj diakritika.
Desatinné číslo sa vypíše s bodkou. Keď výstup sedí, urob commit
`Úloha 02: oprava typov` a Push.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- V programe sú **3 chyby**, každá na inom riadku.
- Všetky sú rovnakého druhu: hodnota nesedí s typom premennej, do ktorej ju ukladáme.
  Rider to hlási ako `Cannot implicitly convert type ... to ...`. Prvý typ je typ hodnoty,
  druhý typ premennej.
- Na čo sa pozrieť:
  - Čo je v úvodzovkách? Je to číslo, alebo text?
  - Aké dve hodnoty môže mať premenná typu `bool`?
  - Zmestí sa do premennej typu `int` výsledok 22.5?
- Výsledok nezaokrúhľuj: 3 lístky po 7.5 € sú 22.5 € a po zľave 2 € to je 20.5 €.

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

| Riadok | Chyba | Správne |
|--------|-------|---------|
| 10 | text `"3"` sa ukladá do premennej typu `int` | `int pocetListkov = 3;` |
| 12 | text `"ano"` sa ukladá do premennej typu `bool` | `bool maStudentskuZlavu = true;` |
| 15 | desatinný výsledok sa ukladá do premennej typu `int` | `double spolu = pocetListkov * cenaListka;` |

Prečo: typ premennej určuje, aké hodnoty sa do nej zmestia. Čokoľvek v úvodzovkách
je text (`string`), aj `"3"`. Premenná `bool` má iba hodnoty `true` a `false`.
Do `int` sa zmestí iba celé číslo.

Ak by si na riadku 15 použil `(int)`, program sa spustí, ale desatinná časť sa stratí:
vypíše `Zaplatíš: 20 €`. Preto je správne zmeniť typ premennej na `double`.

</details>

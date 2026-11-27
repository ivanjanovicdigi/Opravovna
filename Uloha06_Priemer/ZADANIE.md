# Úloha 06 · Priemer známok

**Úroveň:** Ladenie · ⭐⭐ · asi 10 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

Program vypíše známky z troch predmetov a ich priemer. Nefunguje správne.
Tvojím cieľom je opraviť ho tak, aby vypísal presne tento výstup:

```text
Matematika
Známky: 1 2 2 3 1 2
Priemer: 1.83
Fyzika
Známky: 2 2 1 1
Priemer: 1.5
Chémia
Známky: 3 4 2
Priemer: 3
```

Výstup musí sedieť presne: medzery, bodky, veľké písmená aj diakritika.
**Funkciu `Main` nemeň.** Keď výstup sedí, urob commit `Úloha 06: oprava priemeru` a Push.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- V programe sú **2 chyby**, obe vo funkcii `Priemer`.
- Program najprv spadne s chybou `IndexOutOfRangeException`. Keď ju opravíš,
  priemery budú ešte zlé.
- Keď program spadne, Rider ukáže riadok, na ktorom sa to stalo.
- Na čo sa pozrieť:
  - Pole so 6 prvkami má indexy 0 až 5. Aký index skúsi cyklus v poslednom kroku?
  - Čo vyjde, keď sa delia dve celé čísla, napríklad `11 / 6`?

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

| Riadok | Chyba | Správne |
|--------|-------|---------|
| 7 | cyklus ide o jeden krok ďalej, než má pole prvkov | `for (int i = 0; i < znamky.Length; i++)` |
| 11 | delenie dvoch celých čísel zahodí desatinnú časť | `double priemer = (double)sucet / znamky.Length;` |

Prečo: posledný index poľa je `Length - 1`, preto podmienka cyklu musí byť `<`, nie `<=`.
Keď delíš dve čísla typu `int`, výsledok je tiež celé číslo: `11 / 6` je `1`.
Zápis `(double)sucet` zmení súčet na desatinné číslo a delenie potom vráti `1.8333...`.

</details>

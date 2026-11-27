# Úloha 05 · Klub

**Úroveň:** Kompilácia · ⭐⭐ · asi 10 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

Program spracuje prihlášku do klubu. Vypíše meno a vek, či môže uchádzač vstúpiť
(do klubu sa dá od 15 rokov) a jeho skupinu. Program sa nedá spustiť. Tvojím cieľom
je opraviť ho tak, aby vypísal presne tento výstup:

```text
Prihláška: Patrik, 16 rokov
Môžeš vstúpiť do klubu.
Skupina: B
```

Výstup musí sedieť presne: medzery, bodky, veľké písmená aj diakritika.
Keď výstup sedí, urob commit `Úloha 05: oprava podmienok` a Push.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- Programátor urobil **4 chyby**.
- Rider najprv ukáže chybu pri slove `else`. Jej príčina je však o pár riadkov vyššie.
  Kompilátor niekedy hlási chybu až tam, kde si ju všimne, nie tam, kde vznikla.
- Keď ju opravíš, objavia sa ďalšie tri chyby.
- Na čo sa pozrieť:
  - Patrí za `if (...)` bodkočiarka?
  - Čím sa v podmienke porovnáva: `=` alebo `==`?
  - Aký je rozdiel medzi `'B'` a `"B"`?
  - Kde existuje premenná, ktorá vznikla vo vnútri zložených zátvoriek `{ }`?

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

| Riadok | Chyba | Správne |
|--------|-------|---------|
| 21 | bodkočiarka za `if (...)` podmienku ukončí, `else` potom nemá svoj `if` (Rider hlási chybu pri `else`) | `if (vek >= 15)` |
| 11 | typ `char` je jeden znak v apostrofoch, `"B"` je text | `char skupina = 'B';` |
| 15 | `=` hodnotu priraďuje, porovnáva sa cez `==` | `if (vek == 18)` |
| 23, 27, 29 | premenná `sprava` vzniká vo vnútri `{ }` a za nimi už neexistuje | premennú vytvor pred `if`, v oboch vetvách ju iba nastav |

Časť programu po oprave:

```csharp
// Do klubu sa dá vstúpiť od 15 rokov.
string sprava;
if (vek >= 15)
{
    sprava = "Môžeš vstúpiť do klubu.";
}
else
{
    sprava = "Do klubu môžeš až od 15 rokov.";
}
Console.WriteLine(sprava);
```

Prečo: za `if (...)` nepatrí bodkočiarka, inak podmienka nič neriadi. V podmienke sa
porovnáva cez `==`, jedno `=` je priradenie. Znak (`char`) sa píše v apostrofoch,
text (`string`) v úvodzovkách. Premenná platí iba v zátvorkách `{ }`, v ktorých vznikla.

</details>

# Úloha 08 · Vstupné

**Úroveň:** Ladenie · ⭐⭐ · asi 10 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

Program počíta cenu vstupenky do ZOO podľa veku:

- deti do 6 rokov (vrátane) majú vstup zadarmo,
- deti a mládež od 7 do 17 rokov platia 5 €,
- dospelí od 18 do 64 rokov platia 12 €,
- seniori od 65 rokov platia 6 €.

Potom spočíta, koľko zaplatí celá rodina. Program nefunguje správne. Tvojím cieľom
je opraviť ho tak, aby vypísal presne tento výstup:

```text
Vek 3: 0 €
Vek 6: 0 €
Vek 7: 5 €
Vek 12: 5 €
Vek 17: 5 €
Vek 18: 12 €
Vek 40: 12 €
Vek 64: 12 €
Vek 65: 6 €
Vek 80: 6 €
Rodina s vekmi 40, 38, 12, 6 a 70 zaplatí: 35 €
```

Výstup musí sedieť presne: medzery, bodky, veľké písmená aj diakritika.
**Funkciu `Main` nemeň.** Keď výstup sedí, urob commit `Úloha 08: oprava cien` a Push.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- V programe sú **2 chyby**, obe vo funkcii `Cena`. Funkcia `CenaPreRodinu` je správne.
- Pozri sa, pri ktorých vekoch je cena zlá. Sú to hranice medzi skupinami?
- Na čo sa pozrieť:
  - Pri `if` a `else if` sa vykoná iba prvá vetva, ktorej podmienka platí.
    Dostane sa program pri 70-ročnom niekedy k vetve pre seniorov?
  - Koľko rokov má najmladšie dieťa, ktoré platí 5 €? Platí pre tento vek podmienka `vek > 7`?
- Skús breakpoint na prvý riadok funkcie `Cena` a krokuj ju pre vek 65.

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

| Riadok | Chyba | Správne |
|--------|-------|---------|
| 10 až 17 | podmienka `vek >= 18` platí aj pre seniorov, takže vetva `vek >= 65` sa nikdy nevykoná | najprv over `vek >= 65`, až potom `vek >= 18` |
| 18 | sedemročné dieťa podmienku `vek > 7` nesplní a má vstup zadarmo | `else if (vek >= 7)` |

Funkcia `Cena` po oprave:

```csharp
static int Cena(int vek)
{
    if (vek >= 65)
    {
        return 6;
    }
    else if (vek >= 18)
    {
        return 12;
    }
    else if (vek >= 7)
    {
        return 5;
    }
    else
    {
        return 0;
    }
}
```

Prečo: pri reťazi `if` / `else if` záleží na poradí. Program prejde podmienky zhora
a vykoná prvú, ktorá platí. Užšia podmienka (`vek >= 65`) preto musí byť pred širšou
(`vek >= 18`). Pri hraniciach si over, či hraničný vek patrí do skupiny: „od 7 rokov“
je `vek >= 7`, nie `vek > 7`.

</details>

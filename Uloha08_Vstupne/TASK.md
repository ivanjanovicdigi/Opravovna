# Task 08 · Vstupné (Admission)

**Level:** Debugging · ⭐⭐ · about 10 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

The program calculates the price of a ZOO ticket by age:

- children up to 6 years (inclusive) get in for free,
- children and teenagers from 7 to 17 years pay 5 €,
- adults from 18 to 64 years pay 12 €,
- seniors from 65 years pay 6 €.

Then it adds up how much a whole family pays. The program does not work correctly.
Your goal is to fix it so that it prints exactly this output:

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

The output must match exactly: spaces, full stops, capital letters and diacritics.
The program prints Slovak text; keep it as it is. **Do not change the function `Main`.**
When the output matches, commit `Task 08: fix prices` and push.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- There are **2 mistakes**, both in the function `Cena`. The function `CenaPreRodinu` is correct.
- Look at which ages get the wrong price. Are they on the borders between groups?
- What to look at:
  - With `if` and `else if`, only the first branch whose condition is true runs.
    Does the program ever reach the senior branch for a 70-year-old?
  - How old is the youngest child that pays 5 €? Is the condition `vek > 7` true for that age?
- Try a breakpoint on the first line of the function `Cena` and step through it for age 65.

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

| Line | Error | Correct |
|------|-------|---------|
| 10 to 17 | the condition `vek >= 18` is true for seniors too, so the branch `vek >= 65` never runs | check `vek >= 65` first, then `vek >= 18` |
| 18 | a seven-year-old does not meet `vek > 7` and gets in for free | `else if (vek >= 7)` |

The function `Cena` after the fix:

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

Why: in a chain of `if` / `else if` the order matters. The program checks the conditions
from the top and runs the first one that is true. The narrower condition (`vek >= 65`)
must therefore come before the wider one (`vek >= 18`). At the borders, check whether
the border age belongs to the group: "from 7 years" is `vek >= 7`, not `vek > 7`.

</details>

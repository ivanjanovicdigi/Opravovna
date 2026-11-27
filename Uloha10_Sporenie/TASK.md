# Task 10 · Sporenie (Savings)

**Level:** Debugging · ⭐⭐ · about 10 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

The program calculates how many months you need to save for something. Someone who saves
0 € a month never gets there. The program does not work correctly. Your goal is to fix it
so that it prints exactly this output:

```text
Slúchadlá za 100 €, sporím 20 € mesačne: 5 mesiacov
Bicykel za 300 €, sporím 0 € mesačne: nikdy to nenasporím
Mobil za 450 €, sporím 40 € mesačne: 12 mesiacov
```

The output must match exactly: spaces, full stops, capital letters and diacritics.
The program prints Slovak text; keep it as it is. **Do not change the function `Main`.**
If the program gets stuck, stop it with the Stop button (red square). When the output
matches, commit `Task 10: fix savings` and push.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- There are **3 mistakes** in the function `PocetMesiacov`. Two of them make the program
  get stuck, so it prints nothing.
- Read the comment above the function `PocetMesiacov`: it says what the function should do.
- When the program is stuck, you can pause it in Debug mode (Pause) and see which loop it
  is in and what values the variables have.
- What to look at:
  - A `while` loop runs while its condition is true. Does anything change inside the loop
    that the condition depends on?
  - 100 € at 20 € a month is exactly 5 months, not 6. When should the saving stop?
  - What happens when someone saves 0 € a month? The function should find out before the loop.

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

| Line | Error | Correct |
|------|-------|---------|
| 12 | the saving is never added in the loop, `usporene` stays 0 and the loop runs forever | before line 12 add `usporene = usporene + mesacne;` |
| 8 | when saving 0 €, the loop condition never changes and the program gets stuck | before line 8 add `if (mesacne <= 0) { return -1; }` |
| 10 | with an exact amount (100 € = 5 × 20 €) one extra month is counted | `while (usporene < cena)` |

The function after the fix:

```csharp
static int PocetMesiacov(int cena, int mesacne)
{
    if (mesacne <= 0)
    {
        return -1;
    }

    int usporene = 0;
    int mesiace = 0;
    while (usporene < cena)
    {
        usporene = usporene + mesacne;
        mesiace = mesiace + 1;
    }
    return mesiace;
}
```

Why: a `while` loop ends only when its condition becomes false. So the variable that the
condition checks must change inside the loop. The case where the loop would never end
(0 € a month) has to be handled before the loop. We save while we have **less** than the
price: with the exact amount there is nothing more to save.

</details>

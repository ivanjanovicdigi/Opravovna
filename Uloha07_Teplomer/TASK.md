# Task 07 · Teplomer (Thermometer)

**Level:** Debugging · ⭐⭐ · about 10 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

The program prints the temperatures for a week, the highest and the lowest temperature
and the number of days below zero. It does not work correctly. Your goal is to fix it so
that it prints exactly this output:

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

The output must match exactly: spaces, full stops, capital letters and diacritics.
The program prints Slovak text; keep it as it is. **Do not change the function `Main`.**
When the output matches, commit `Task 07: fix thermometer` and push.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- There are **2 mistakes**. One of the three calculating functions is correct.
- The program does not crash, it only prints wrong numbers. Compare its output with the
  expected one: which numbers are wrong, and in which week?
- What to look at:
  - What does the function `Najvyssia` return when all temperatures are below zero?
    What is the starting value of `max`?
  - Compare the functions `Najvyssia` and `Najnizsia` line by line.

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

| Line | Error | Correct |
|------|-------|---------|
| 6 | `max` starts at 0, so with only negative temperatures the result is 0 | `int max = teploty[0];` |
| 23 | the comparison in the function `Najnizsia` is the wrong way round | `if (teploty[i] < min)` |

The function `PocetDniPodNulou` is correct.

Why: searching for the largest or smallest value should start with the first item of the
array, not with a made-up number. The number 0 only works when all temperatures are
positive. When searching for the smallest value we replace `min` with a smaller number,
so the comparison is `<`.

</details>

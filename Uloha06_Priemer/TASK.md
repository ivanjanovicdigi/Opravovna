# Task 06 · Priemer (Average grade)

**Level:** Debugging · ⭐⭐ · about 10 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

The program prints the grades from three subjects and their average. It does not work
correctly. Your goal is to fix it so that it prints exactly this output:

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

The output must match exactly: spaces, full stops, capital letters and diacritics.
The program prints Slovak text; keep it as it is. **Do not change the function `Main`.**
When the output matches, commit `Task 06: fix average` and push.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- There are **2 mistakes**, both in the function `Priemer`.
- First the program crashes with `IndexOutOfRangeException`. When you fix that,
  the averages are still wrong.
- When the program crashes, Rider shows the line where it happened.
- What to look at:
  - An array with 6 items has indexes 0 to 5. Which index does the loop try in its last step?
  - What is the result when you divide two whole numbers, for example `11 / 6`?

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

| Line | Error | Correct |
|------|-------|---------|
| 7 | the loop goes one step further than the array has items | `for (int i = 0; i < znamky.Length; i++)` |
| 11 | dividing two whole numbers drops the decimal part | `double priemer = (double)sucet / znamky.Length;` |

Why: the last index of an array is `Length - 1`, so the loop condition must be `<`, not `<=`.
When you divide two `int` numbers, the result is also a whole number: `11 / 6` is `1`.
Writing `(double)sucet` turns the sum into a decimal number, and the division then
returns `1.8333...`.

</details>

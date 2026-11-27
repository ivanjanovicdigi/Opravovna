# Task 02 · Kino (Cinema)

**Level:** Compilation · ⭐ · about 5 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

The program calculates how much you pay for cinema tickets. It does not compile.
Your goal is to fix it so that it prints exactly this output:

```text
Film: Duna
Počet lístkov: 3
Zaplatíš: 20.5 €
```

The output must match exactly: spaces, full stops, capital letters and diacritics.
The program prints Slovak text; keep it as it is. The decimal number is printed with
a dot. When the output matches, commit `Task 02: fix types` and push.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- There are **3 errors**, each on a different line.
- They are all the same kind: the value does not match the type of the variable
  it is stored in. Rider reports this as `Cannot implicitly convert type ... to ...`.
  The first type is the type of the value, the second is the type of the variable.
- What to look at:
  - What is inside quotation marks? Is it a number or text?
  - Which two values can a variable of type `bool` hold?
  - Does the result 22.5 fit into a variable of type `int`?
- Do not round the result: 3 tickets at 7.5 € are 22.5 €, and after the 2 € discount
  that is 20.5 €.

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

| Line | Error | Correct |
|------|-------|---------|
| 10 | the text `"3"` is stored in a variable of type `int` | `int pocetListkov = 3;` |
| 12 | the text `"ano"` is stored in a variable of type `bool` | `bool maStudentskuZlavu = true;` |
| 15 | a decimal result is stored in a variable of type `int` | `double spolu = pocetListkov * cenaListka;` |

Why: the type of a variable decides which values fit into it. Anything inside
quotation marks is text (`string`), even `"3"`. A `bool` variable can only be `true`
or `false`. An `int` holds only whole numbers.

If you used `(int)` on line 15, the program would run, but the decimal part would be
lost: it would print `Zaplatíš: 20 €`. That is why the correct fix is to change the type
of the variable to `double`.

</details>

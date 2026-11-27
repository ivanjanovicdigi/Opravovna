# Task 05 · Klub (Club)

**Level:** Compilation · ⭐⭐ · about 10 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

The program processes an application to a club. It prints the name and age, whether
the applicant may join (the club is open from the age of 15) and their group.
The program does not compile. Your goal is to fix it so that it prints exactly this output:

```text
Prihláška: Patrik, 16 rokov
Môžeš vstúpiť do klubu.
Skupina: B
```

The output must match exactly: spaces, full stops, capital letters and diacritics.
The program prints Slovak text; keep it as it is. When the output matches, commit
`Task 05: fix conditions` and push.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- The programmer made **4 mistakes**.
- At first Rider shows an error at the word `else`. Its cause is a few lines higher.
  The compiler sometimes reports an error where it notices it, not where it was made.
- When you fix it, three more errors appear.
- What to look at:
  - Does a semicolon belong after `if (...)`?
  - What compares in a condition: `=` or `==`?
  - What is the difference between `'B'` and `"B"`?
  - Where does a variable exist that was created inside curly brackets `{ }`?

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

| Line | Error | Correct |
|------|-------|---------|
| 21 | a semicolon after `if (...)` ends the condition, so `else` has no `if` (Rider reports the error at `else`) | `if (vek >= 15)` |
| 11 | the type `char` is one character in single quotes, `"B"` is text | `char skupina = 'B';` |
| 15 | `=` assigns a value, comparing uses `==` | `if (vek == 18)` |
| 23, 27, 29 | the variable `sprava` is created inside `{ }` and does not exist after them | create the variable before `if`, only set it in both branches |

This part of the program after the fix:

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

Why: no semicolon goes after `if (...)`, otherwise the condition controls nothing.
A condition compares with `==`; a single `=` is an assignment. A character (`char`) is
written in single quotes, text (`string`) in double quotes. A variable exists only inside
the brackets `{ }` where it was created.

</details>

# Task 09 · Heslo (Strong password)

**Level:** Debugging · ⭐⭐⭐ · about 15 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

The function `JeSilne` should check whether a password is strong. A strong password has
**all at once**:

- at least 8 characters,
- at least one digit,
- at least one capital letter.

The program does not work correctly. Your goal is to fix it so that it prints exactly
this output:

```text
macka -> slabé
mackamacka -> slabé
Macka12 -> slabé
kocur2024 -> slabé
Pes12345 -> silné
Lev2024ab -> silné
```

The output must match exactly: spaces, full stops, capital letters and diacritics.
The program prints Slovak text (`silné` = strong, `slabé` = weak); keep it as it is.
**Do not change the function `Main`.** When the output matches, commit
`Task 09: fix password check` and push.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- There are **3 mistakes** in the function `JeSilne`.
- After you fix one mistake, the output may get worse for a while. The wrong lines lead
  you to the next mistake.
- Try a breakpoint: put it on the `return` line in the function `JeSilne`, start Debug and
  for each password look at the values of `maDlzku`, `maCislicu` and `maVelkePismeno`.
- What to look at:
  - What does `||` mean and what does `&&` mean? All three rules must be true at once.
  - "At least 8 characters": is a password with exactly 8 characters fine?
  - The password `Lev2024ab` has digits but does not end with a digit. What happens to
    `maCislicu` at the letters `a` and `b` at the end?

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

| Line | Error | Correct |
|------|-------|---------|
| 36 | with `\|\|` (or) one rule is enough | `return maDlzku && maCislicu && maVelkePismeno;` |
| 10 | a password with exactly 8 characters does not pass | `bool maDlzku = heslo.Length >= 8;` |
| 20 to 23 | the `else` branch overwrites `maCislicu` at every character that is not a digit, so only the last character decides | delete the whole `else` branch |

Why: `&&` means "and at the same time", `||` means "or". "At least 8" includes 8, so `>=`.
The variable `maCislicu` should become `true` when the loop finds the first digit and then
never change back. The `else` branch set it back to `false` at every letter.

</details>

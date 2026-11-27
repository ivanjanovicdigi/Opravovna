# Task 01 · Pozdrav (Greeting)

**Level:** Compilation · ⭐ · about 5 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

The program does not compile. Your goal is to fix it so that it prints exactly
this output:

```text
Ahoj, Lucia!
Máš 17 rokov.
O rok budeš mať 18 rokov.
Pekný deň, Lucia!
```

The output must match exactly: spaces, full stops, capital letters and diacritics.
The program prints Slovak text; keep it as it is. When the output matches, commit
`Task 01: fix errors` and push.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- There are **4 errors**, each on a different line.
- Rider underlines an error with a red squiggle. Hover over it with the mouse to see
  what is wrong. When you run the program, Rider also lists the errors with the file
  and line number.
- Fix them from the top down. The compiler first reports syntax errors, such as
  a missing character. Errors in names appear only after the syntax errors are fixed.
- What to look at:
  - How does every statement end?
  - Does every opening bracket `(` have a closing `)`?
  - Are the names spelled the same way, including upper and lower case?

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

| Line | Error | Correct |
|------|-------|---------|
| 7 | missing `;` at the end of the statement | `string meno = "Lucia";` |
| 10 | `Writeline` with a lowercase `l` does not exist | `Console.WriteLine("Ahoj, " + meno + "!");` |
| 12 | missing closing bracket `)` | `Console.WriteLine("O rok budeš mať " + (vek + 1) + " rokov.");` |
| 13 | variable `Meno` does not exist, it is called `meno` | `Console.WriteLine("Pekný deň, " + meno + "!");` |

Why: every statement in C# ends with a semicolon, and every bracket must be closed.
C# is case-sensitive in the names of functions and variables: `WriteLine` and
`Writeline` are two different names, and so are `meno` and `Meno`.

</details>

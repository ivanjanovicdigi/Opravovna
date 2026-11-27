# Task 04 · Zvieratá (Animals)

**Level:** Compilation · ⭐⭐ · about 10 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

The class `Zviera` (animal) remembers an animal's name and hunger. Feeding lowers the
hunger by 2, but never below 0. The program does not compile. Your goal is to fix it so
that it prints exactly this output:

```text
Micka má hlad 5.
Micka má hlad 3.
Dunčo má hlad 0.
```

The output must match exactly: spaces, full stops, capital letters and diacritics.
The program prints Slovak text; keep it as it is. When the output matches, commit
`Task 04: fix classes` and push.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- The programmer made **4 mistakes**. They are all about classes and objects.
- One of them causes a red underline on four lines at once.
- What to look at:
  - How is a new object created?
  - Who may call a function that has no `public` in front of it?
  - Is the name of the class spelled the same everywhere?
  - How do you call a function that has no parameters?

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

| Line | Error | Correct |
|------|-------|---------|
| 30 | the object is created without `new` | `Zviera macka = new Zviera();` |
| 7 | the function `Nakrm` is not `public`, so `Main` cannot call it (Rider underlines all four calls) | `public void Nakrm()` |
| 36 | typo in the name of the class | `Zviera pes = new Zviera();` |
| 41 | the function is called without brackets | `pes.VypisStav();` |

Why: a new object is always created with `new`. A function without `public` is private:
only the class itself can call it, not the function `Main`. The name of a class must be
the same everywhere. Even a function without parameters is called with brackets `()`.

</details>

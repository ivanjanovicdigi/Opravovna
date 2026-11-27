# Task 03 · Záhrada (Garden)

**Level:** Compilation · ⭐⭐ · about 10 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

The program calculates the length of the fence and the area of the lawn for a garden
with sides of 5 m and 3 m. It does not compile. Your goal is to fix it so that it prints
exactly this output:

```text
Záhrada má rozmery 5 x 3 m.
Plot bude dlhý 16 m.
Trávnik má 15 m².
```

The output must match exactly: spaces, full stops, capital letters and diacritics.
The program prints Slovak text; keep it as it is. Do not type the sizes 5 and 3 into the
printed text by hand. The program must keep them in variables. When the output matches,
commit `Task 03: fix functions` and push.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- The programmer made **4 mistakes**. They are all about functions: how they are written
  and how they are called.
- At first Rider shows only one of them. The others appear after you fix the first one.
- One mistake shows up in two places at once.
- What to look at:
  - What must every function have in front of its name?
  - What must a function that is not `void` do before it ends?
  - How many values do you have to give when you call a function with two parameters?
  - Where do the variables `a` and `b` exist? Do they exist in the function `Main` too?

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

| Line | Error | Correct |
|------|-------|---------|
| 10 | the function `Obsah` has no return type | `static int Obsah(int a, int b)` |
| 6 | the function `Obvod` calculates the result but does not return it (Rider reports line 4) | after line 6 add `return vysledok;` |
| 19 | the function `Obvod` has two parameters, the call gives only one value | `int obvod = Obvod(a, b);` |
| 22 | the variables `a` and `b` do not exist in the function `Main` | at the start of `Main` add `int a = 5;` and `int b = 3;` |

The function `Main` after the fix:

```csharp
// Záhrada má strany 5 m a 3 m.
int a = 5;
int b = 3;
int obvod = Obvod(a, b);
int obsah = Obsah(a, b);

Console.WriteLine("Záhrada má rozmery " + a + " x " + b + " m.");
Console.WriteLine("Plot bude dlhý " + obvod + " m.");
Console.WriteLine("Trávnik má " + obsah + " m².");
```

Why: every function has the type of its result in front of its name (`int`, `double`,
`string`, `void` ...). A function that is not `void` must return its result with `return`.
When you call a function, you give as many values as it has parameters. A variable exists
only in the function where it was created: `Main` cannot see the parameters `a` and `b`
of the function `Obvod`, so it needs its own variables.

</details>

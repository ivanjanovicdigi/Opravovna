# Task 16 · Hádaj číslo (Guess the number)

**Level:** Completion · ⭐⭐ · about 20 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

A game: the computer thinks of a number from 1 to 100 and the player guesses it. After
each guess the player learns whether the secret number is bigger or smaller. Guesses
outside 1 to 100 do not count as attempts. Your goal is to finish the function `Skus`
(try) in the class `Hra` (game) and the game loop in the function `Main` (they are marked
`TODO`), so that with the test input the program prints exactly the expected output.

### Test input

After starting the program, type these guesses one by one (press Enter after each):

```text
50
150
25
37
```

### Expected output

This is how the console should look when you type the test input:

```text
Myslím si číslo od 1 do 100.
Tvoj tip: 50
Menej.
Tvoj tip: 150
Číslo musí byť od 1 do 100.
Tvoj tip: 25
Viac.
Tvoj tip: 37
Uhádol si!
Počet pokusov: 3
```

The output must match exactly: spaces, full stops, capital letters and diacritics.
The program prints Slovak text (`Viac.` = higher, `Menej.` = lower); keep it as it is.
When the output matches, commit `Task 16: finish game` and push.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- You need to finish **2 things**: the function `Skus` and the loop in the function `Main`.
- Start with the function `Skus`. Read the comment above it: it says what to return in which case.
- What to look at:
  - A guess outside the range must be checked first, before the number of attempts goes up.
  - To repeat until the player guesses, a `while` loop with the variable `uhadnute` (guessed) fits well.
  - Read a number from the console the same way as in other tasks: `Console.ReadLine()` and `int.Parse`.
  - `Console.Write` prints text without a new line, so the guess stays on the `Tvoj tip:` line.

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

The function `Skus` in the class `Hra`:

```csharp
public string Skus(int tip)
{
    if (tip < 1 || tip > 100)
    {
        return "Číslo musí byť od 1 do 100.";
    }

    Pokusy = Pokusy + 1;

    if (tip < TajneCislo)
    {
        return "Viac.";
    }
    else if (tip > TajneCislo)
    {
        return "Menej.";
    }
    else
    {
        return "Uhádol si!";
    }
}
```

In the function `Main`, instead of the `TODO` comment:

```csharp
while (uhadnute == false)
{
    Console.Write("Tvoj tip: ");
    string text = Console.ReadLine();
    int tip = int.Parse(text);

    string odpoved = hra.Skus(tip);
    Console.WriteLine(odpoved);

    if (odpoved == "Uhádol si!")
    {
        uhadnute = true;
    }
}
```

Why: the rules of the game are in the function `Skus`; `Main` only reads the input and
prints the answers. An invalid guess returns right at the start with `return`, so the line
with `Pokusy` does not run for it. The `while` loop runs until the number is guessed and
ends when `uhadnute` becomes `true`.

</details>

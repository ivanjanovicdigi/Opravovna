# Task 15 · Peňaženka (Wallet)

**Level:** Completion · ⭐⭐⭐ · about 20 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

The program is a simple wallet with a menu. The commands `vklad` (deposit) and `stav`
(balance) work. Your goal is to finish the function `Vyber` (withdraw) in the class
`Penazenka` and the commands `vyber` and `koniec` (end) in the function `Main` (they are
marked `TODO`), so that with the test input the program prints exactly the expected output.

### Test input

After starting the program, type these lines one by one (press Enter after each):

```text
stav
vklad
15
vyber
50
vyber
30
stav
nakup
koniec
```

### Expected output

This is how the console should look when you type the test input:

```text
Peňaženka: Tomáš
Príkazy: vklad, vyber, stav, koniec
Zadaj príkaz: stav
Zostatok: 20 €
Zadaj príkaz: vklad
Zadaj sumu: 15
Vložené: 15 €
Zadaj príkaz: vyber
Zadaj sumu: 50
Nedostatok peňazí.
Zadaj príkaz: vyber
Zadaj sumu: 30
Vybraté: 30 €
Zadaj príkaz: stav
Zostatok: 5 €
Zadaj príkaz: nakup
Neznámy príkaz.
Zadaj príkaz: koniec
Koniec programu.
```

The output must match exactly: spaces, full stops, capital letters and diacritics.
The program prints Slovak text; keep it as it is. Until the command `koniec` works, stop
the program with the Stop button (red square). When the output matches, commit
`Task 15: finish wallet` and push.

**Bonus (not graded):** make sure a negative amount or zero cannot be deposited or withdrawn.
The program then prints `Suma musí byť kladná.` and the balance does not change.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- You need to finish **3 things**: the function `Vyber` and two menu branches, `vyber` and `koniec`.
- The new `else if` branches go before the last `else`.
- The command `vyber` reads the amount exactly like the command `vklad`. Look at how it does it.
- What to look at:
  - In the function `Vyber`: when is there enough money? Compare the amount with the balance.
  - The loop `while (bezi)` ends when the variable `bezi` becomes `false`.

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

The function `Vyber` in the class `Penazenka`:

```csharp
public void Vyber(int suma)
{
    if (suma > Zostatok)
    {
        Console.WriteLine("Nedostatok peňazí.");
    }
    else
    {
        Zostatok = Zostatok - suma;
        Console.WriteLine("Vybraté: " + suma + " €");
    }
}
```

In the function `Main`, instead of the `TODO` comments, before the last `else`:

```csharp
else if (prikaz == "vyber")
{
    Console.Write("Zadaj sumu: ");
    string text = Console.ReadLine();
    int suma = int.Parse(text);
    penazenka.Vyber(suma);
}
else if (prikaz == "koniec")
{
    Console.WriteLine("Koniec programu.");
    bezi = false;
}
```

Why: the wallet itself decides whether money can be withdrawn, so the condition is in the
function `Vyber`, not in `Main`. The menu only reads the input and calls the right function.
The loop ends when the variable in its condition changes.

</details>

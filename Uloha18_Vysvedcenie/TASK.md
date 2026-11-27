# Task 18 · Vysvedčenie (School report)

**Level:** Structure · ⭐⭐ · about 20 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

The program prints the average and the result of three students. The same code is copied
three times in a row. Your goal is to rewrite the program with functions, add a fourth
student and get exactly this output:

```text
Žiak: Adam
Priemer: 1.25
Výsledok: prospel s vyznamenaním
Žiak: Bea
Priemer: 2.5
Výsledok: prospel
Žiak: Cyril
Priemer: 4
Výsledok: neprospel
Žiak: Dana
Priemer: 1.5
Výsledok: prospel s vyznamenaním
```

Required structure:

- `static double Priemer(int[] znamky)` returns the average of the grades,
- `static bool MaPatku(int[] znamky)` returns `true` if there is a 5 among the grades,
- `static void VypisVysvedcenie(string meno, int[] znamky)` prints the name, the average
  and the result, and uses both functions above,
- the function `Main` only prepares the grades and calls `VypisVysvedcenie` four times,
- the text `"Žiak: "` appears in the whole program only once.

Result rules (Slovak grades, 1 is best): with a 5 the student failed (`neprospel`);
otherwise with an average of at most 1.5 the student passed with distinction
(`prospel s vyznamenaním`); otherwise passed (`prospel`). The fourth student is **Dana**
with the grades 1, 2, 2, 1.

The output must match exactly: spaces, full stops, capital letters and diacritics.
The program prints Slovak text; keep it as it is. When the output matches and the program
has the required structure, commit `Task 18: functions instead of copies` and push.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- Copying created **1 mistake**: one student gets the wrong result. When you rewrite the
  code into functions, it disappears by itself, because the code will be there only once.
- Steps:
  1. Create the function `VypisVysvedcenie` and move the block of the first student into it.
     Replace the variables `meno1` and `znamky1` with the parameters `meno` and `znamky`.
  2. Call it for Adam and check that his output matches.
  3. Delete the blocks of the other students and call the function for them too. Add Dana.
  4. Move the average calculation into `Priemer` and the search for a 5 into `MaPatku`.
- Run the program after each step. The output should not change (except for the fixed
  student and Dana).

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

The copying mistake: in the block of the third student (line 88) the 5 is searched for in
`znamky2` instead of `znamky3`, so Cyril came out as `prospel`.

The whole program after the rewrite:

```csharp
class Program
{
    static double Priemer(int[] znamky)
    {
        int sucet = 0;
        for (int i = 0; i < znamky.Length; i++)
        {
            sucet = sucet + znamky[i];
        }
        double priemer = (double)sucet / znamky.Length;
        return priemer;
    }

    static bool MaPatku(int[] znamky)
    {
        for (int i = 0; i < znamky.Length; i++)
        {
            if (znamky[i] == 5)
            {
                return true;
            }
        }
        return false;
    }

    static void VypisVysvedcenie(string meno, int[] znamky)
    {
        Console.WriteLine("Žiak: " + meno);

        double priemer = Priemer(znamky);
        Console.WriteLine("Priemer: " + priemer);

        bool maPatku = MaPatku(znamky);
        if (maPatku)
        {
            Console.WriteLine("Výsledok: neprospel");
        }
        else if (priemer <= 1.5)
        {
            Console.WriteLine("Výsledok: prospel s vyznamenaním");
        }
        else
        {
            Console.WriteLine("Výsledok: prospel");
        }
    }

    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        int[] znamkyAdam = { 1, 2, 1, 1 };
        int[] znamkyBea = { 2, 3, 3, 2 };
        int[] znamkyCyril = { 4, 3, 5, 4 };
        int[] znamkyDana = { 1, 2, 2, 1 };

        VypisVysvedcenie("Adam", znamkyAdam);
        VypisVysvedcenie("Bea", znamkyBea);
        VypisVysvedcenie("Cyril", znamkyCyril);
        VypisVysvedcenie("Dana", znamkyDana);
    }
}
```

Why: when code is copied three times, a fix has to be made in three places and it is easy
to forget one. That is exactly what happened here. In a function the code is there only
once, a fix applies to everyone and a new student is one line.

</details>

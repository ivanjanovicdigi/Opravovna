# Task 20 · Turnaj (Tournament)

**Level:** Structure · ⭐⭐⭐ · about 30 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

The program records three matches of a tournament and prints the table and the winner.
It works correctly, but it is badly written: everything is in the function `Main`, the data
of a team is spread over three lists that must always match index by index, and the code
of a match is copied three times. Your goal is to rewrite it with two classes that work
together. **The output must not change:**

```text
Zápas: Draci 3:1 Sokoly
Zápas: Sokoly 2:2 Vlci
Zápas: Vlci 0:1 Draci
Tabuľka:
Draci - body: 6, góly: 4
Sokoly - body: 1, góly: 3
Vlci - body: 1, góly: 2
Víťaz: Draci
```

First try to design it yourself on paper: which classes would you create, what does each
one remember and what can it do? Then compare your design with the required structure.

Required structure:

- **The class `Tim`** (team) is one team: the variables `Nazov`, `Body`, `Goly` (name,
  points, goals) and the function `Vypis()`, which prints one table row, for example
  `Draci - body: 6, góly: 4`.
- **The class `Turnaj`** (tournament) contains the teams:
  - the variable `Timy` of type `List<Tim>`,
  - `PridajTim(string nazov)` creates a team and adds it to the list,
  - `NajdiTim(string nazov)` returns the team with the given name,
  - `ZapisZapas(string domaci, string hostia, int golyDomaci, int golyHostia)` prints the
    line `Zápas: ...` and adds goals and points to the teams (win 3, draw 1, loss 0),
  - `VypisTabulku()` prints `Tabuľka:` and the rows of all teams,
  - `Vitaz()` returns the team with the most points.
- **The function `Main`** creates the tournament, adds three teams, records three matches,
  prints the table and the winner. It should have about 15 lines.
- No `List<string>` or `List<int>` lists may remain in the program. The text `"Zápas: "`
  appears in the program only once.
- Put each class in its own file: in Rider right-click the project `Uloha20_Turnaj` →
  Add → Class/Interface → name `Tim`. Create `Turnaj` the same way. Rider writes
  `namespace Uloha20_Turnaj` at the top of the new file. **Delete it.** If there are curly
  brackets after it around the whole class, delete those too. The file `Program.cs` has no
  namespace, and without this change it would not see your classes.

The program prints Slovak text; keep it as it is. When the output matches and the program
has the required structure, commit `Task 20: classes Tim and Turnaj` and push.

**Bonus (not graded):** add a fourth team `Orly` and two matches with it. Notice how many
lines it took in the new version and how many it would take in the original one.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- There is no mistake in the result in this task. It is only about how the program is built.
- Steps:
  1. Create the class `Tim` and in `Main` try to create three teams and print them.
  2. Create the class `Turnaj` with the list `Timy` and the functions `PridajTim` and `VypisTabulku`.
  3. Write `NajdiTim`: it goes through the list with a `for` loop and returns the team whose
     `Nazov` matches. If it does not find one, it returns `null`.
  4. Write `ZapisZapas`: first find both teams (`Tim d = NajdiTim(domaci);`) and then change
     `d.Goly` and `d.Body`. There is no need to look for indexes in three lists any more.
  5. Write `Vitaz` and finally delete the old code from `Main`.
- Run the program after each step and compare the output.

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

File `Tim.cs`:

```csharp
class Tim
{
    public string Nazov;
    public int Body;
    public int Goly;

    public void Vypis()
    {
        Console.WriteLine(Nazov + " - body: " + Body + ", góly: " + Goly);
    }
}
```

File `Turnaj.cs`:

```csharp
class Turnaj
{
    public List<Tim> Timy = new List<Tim>();

    public void PridajTim(string nazov)
    {
        Tim tim = new Tim();
        tim.Nazov = nazov;
        Timy.Add(tim);
    }

    public Tim NajdiTim(string nazov)
    {
        for (int i = 0; i < Timy.Count; i++)
        {
            Tim tim = Timy[i];
            if (tim.Nazov == nazov)
            {
                return tim;
            }
        }
        return null;
    }

    public void ZapisZapas(string domaci, string hostia, int golyDomaci, int golyHostia)
    {
        Console.WriteLine("Zápas: " + domaci + " " + golyDomaci + ":" + golyHostia + " " + hostia);

        Tim d = NajdiTim(domaci);
        Tim h = NajdiTim(hostia);

        d.Goly = d.Goly + golyDomaci;
        h.Goly = h.Goly + golyHostia;

        if (golyDomaci > golyHostia)
        {
            d.Body = d.Body + 3;
        }
        else if (golyDomaci < golyHostia)
        {
            h.Body = h.Body + 3;
        }
        else
        {
            d.Body = d.Body + 1;
            h.Body = h.Body + 1;
        }
    }

    public void VypisTabulku()
    {
        Console.WriteLine("Tabuľka:");
        for (int i = 0; i < Timy.Count; i++)
        {
            Tim tim = Timy[i];
            tim.Vypis();
        }
    }

    public Tim Vitaz()
    {
        Tim najlepsi = Timy[0];
        for (int i = 1; i < Timy.Count; i++)
        {
            Tim tim = Timy[i];
            if (tim.Body > najlepsi.Body)
            {
                najlepsi = tim;
            }
        }
        return najlepsi;
    }
}
```

File `Program.cs`:

```csharp
class Program
{
    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Turnaj turnaj = new Turnaj();
        turnaj.PridajTim("Draci");
        turnaj.PridajTim("Sokoly");
        turnaj.PridajTim("Vlci");

        turnaj.ZapisZapas("Draci", "Sokoly", 3, 1);
        turnaj.ZapisZapas("Sokoly", "Vlci", 2, 2);
        turnaj.ZapisZapas("Vlci", "Draci", 0, 1);

        turnaj.VypisTabulku();

        Tim vitaz = turnaj.Vitaz();
        Console.WriteLine("Víťaz: " + vitaz.Nazov);
    }
}
```

Why: in the original program three lists took care of one team, and one wrong index was
enough to give the points to another team. A `Tim` object keeps its data together. `Turnaj`
takes care of the list of teams and the rules of a match, and `Main` only says what should
happen. Each part of the program has one job, and a new match is one line.

</details>

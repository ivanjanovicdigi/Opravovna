# Task 17 · Parkovisko (Car park)

**Level:** Completion · ⭐⭐⭐ · about 25 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

The class `Parkovisko` (car park) remembers how many cars fit in (`Kapacita`) and the
number plates of the cars that are parked right now. The functions with a `TODO` comment
do nothing yet. Your goal is to finish them according to the comments above them, so that
the program prints exactly this output:

```text
Obsadené: 0 z 2, voľné: 2
Auto BA123AB zaparkovalo.
Auto KE456CD zaparkovalo.
Parkovisko je plné, auto NR789EF nemôže vojsť.
Auto BA123AB už je na parkovisku.
Obsadené: 2 z 2, voľné: 0
Auto BA123AB odišlo.
Auto ZA111ZZ na parkovisku nie je.
Auto NR789EF zaparkovalo.
Obsadené: 2 z 2, voľné: 0
```

The output must match exactly: spaces, full stops, capital letters and diacritics.
The program prints Slovak text; keep it as it is. **Do not change the function `Main`.**
When the output matches, commit `Task 17: finish car park` and push.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- You need to finish **4 functions**: `JeNaParkovisku`, `Prichod` (arrival), `Odchod`
  (departure) and `VolneMiesta` (free spaces).
- Start with the functions `VolneMiesta` and `JeNaParkovisku`. The other two then use them.
- What to look at:
  - How many spaces are free when you know the capacity and the number of cars in the list
    (`Auta.Count`)?
  - `JeNaParkovisku` goes through the list with a `for` loop and compares the number plates.
    Look at the similar function `Obsahuje` in task 13.
  - In `Prichod` the order of the conditions matters: a car that is already parked in a full
    car park should get the message "already parked", not "the car park is full".
  - You remove an item from the list with `Auta.Remove(spz)`. It removes the first item
    equal to `spz`.

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

```csharp
public bool JeNaParkovisku(string spz)
{
    for (int i = 0; i < Auta.Count; i++)
    {
        if (Auta[i] == spz)
        {
            return true;
        }
    }
    return false;
}

public void Prichod(string spz)
{
    bool uzJe = JeNaParkovisku(spz);
    int volne = VolneMiesta();

    if (uzJe)
    {
        Console.WriteLine("Auto " + spz + " už je na parkovisku.");
    }
    else if (volne == 0)
    {
        Console.WriteLine("Parkovisko je plné, auto " + spz + " nemôže vojsť.");
    }
    else
    {
        Auta.Add(spz);
        Console.WriteLine("Auto " + spz + " zaparkovalo.");
    }
}

public void Odchod(string spz)
{
    bool je = JeNaParkovisku(spz);

    if (je)
    {
        Auta.Remove(spz);
        Console.WriteLine("Auto " + spz + " odišlo.");
    }
    else
    {
        Console.WriteLine("Auto " + spz + " na parkovisku nie je.");
    }
}

public int VolneMiesta()
{
    int volne = Kapacita - Auta.Count;
    return volne;
}
```

Why: the small functions `JeNaParkovisku` and `VolneMiesta` each answer one question, and
the bigger functions just use them. That way you do not write the search through the list
twice. The order of the conditions in `Prichod` decides which message wins when two are
true at once.

</details>

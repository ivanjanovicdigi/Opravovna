# Task 14 · Playlist

**Level:** Completion · ⭐⭐ · about 20 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

The classes `Pesnicka` (song) and `Playlist` are unfinished. The functions with a `TODO`
comment do nothing yet. Your goal is to finish them according to the comments above them,
so that the program prints exactly this output:

```text
Playlist: Na cestu
1. Nočná zmena - Svetlá mesta (3:35)
2. Lúka - Ráno pri rieke (3:05)
3. Nočná zmena - Posledný autobus (4:08)
4. Kvapka - Dážď (2:52)
5. Lúka - Leto (5:01)
Celková dĺžka: 18 min 41 s
Pesničky interpreta Nočná zmena:
Nočná zmena - Svetlá mesta (3:35)
Nočná zmena - Posledný autobus (4:08)
Najdlhšia pesnička:
Lúka - Leto (5:01)
```

The output must match exactly: spaces, full stops, capital letters and diacritics.
The program prints Slovak text; keep it as it is. **Do not change the function `Main`.**
When the output matches, commit `Task 14: finish playlist` and push.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- You need to finish **5 functions**: `DlzkaText`, `VypisVsetky`, `CelkovaDlzka`, `VypisOd`
  and `Najdlhsia`.
- Until you finish the function `Najdlhsia`, the program crashes at the end. Go one function
  at a time and run the program after each one.
- The function `Vypis` in the class `Pesnicka` can already print one song. Use it.
- What to look at:
  - With whole numbers `/` divides without the remainder and `%` returns the remainder:
    `215 / 60` is `3`, `215 % 60` is `35`. The function `Main` does the same for the total length.
  - If there are fewer than 10 seconds, add a zero in front of them: `3:05`, not `3:5`.
  - The position number is 1 more than the index.
  - The longest song: start with the first song and compare it with the others.

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

In the class `Pesnicka`:

```csharp
public string DlzkaText()
{
    int minuty = DlzkaSekund / 60;
    int sekundy = DlzkaSekund % 60;
    if (sekundy < 10)
    {
        return minuty + ":0" + sekundy;
    }
    return minuty + ":" + sekundy;
}
```

In the class `Playlist`:

```csharp
public void VypisVsetky()
{
    for (int i = 0; i < Pesnicky.Count; i++)
    {
        Pesnicka pesnicka = Pesnicky[i];
        Console.Write((i + 1) + ". ");
        pesnicka.Vypis();
    }
}

public int CelkovaDlzka()
{
    int sucet = 0;
    for (int i = 0; i < Pesnicky.Count; i++)
    {
        Pesnicka pesnicka = Pesnicky[i];
        sucet = sucet + pesnicka.DlzkaSekund;
    }
    return sucet;
}

public void VypisOd(string interpret)
{
    for (int i = 0; i < Pesnicky.Count; i++)
    {
        Pesnicka pesnicka = Pesnicky[i];
        if (pesnicka.Interpret == interpret)
        {
            pesnicka.Vypis();
        }
    }
}

public Pesnicka Najdlhsia()
{
    Pesnicka najdlhsia = Pesnicky[0];
    for (int i = 1; i < Pesnicky.Count; i++)
    {
        Pesnicka pesnicka = Pesnicky[i];
        if (pesnicka.DlzkaSekund > najdlhsia.DlzkaSekund)
        {
            najdlhsia = pesnicka;
        }
    }
    return najdlhsia;
}
```

Why: each function does one thing and the others just use it. `VypisVsetky` and `VypisOd`
do not write the song format again, they call `Vypis`, so the format is in the program only
once. `Console.Write` does not print a new line, so the position number and the song stay
on one line.

</details>

# Task 19 · Hrdina (Hero)

**Level:** Structure · ⭐⭐ · about 20 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

The game has a rule: the hero's health (`Zivoty`) never drops below 0 and never rises above
the maximum. The class `Hrdina` (hero) has everything `public`, and the function `Main`
changes the health directly, separately at every attack and every healing. Your goal is to
move the rules into the class `Hrdina` so that they cannot be bypassed from outside, and to
get exactly this output:

```text
Aria: 100/100 životov
Vlk útočí za 30.
Aria: 70/100 životov
Elixír lieči za 50.
Aria: 100/100 životov
Drak útočí za 80.
Aria: 20/100 životov
Trol útočí za 60.
Aria: 0/100 životov
Aria padla.
```

Required structure of the class `Hrdina`:

- the variables `Zivoty` and `MaxZivoty` are `private` (not `public`),
- `public void Priprav(int maxZivoty)` sets the maximum and full health for the start of the game,
- `public void Zran(int sila)` takes health away, never below 0,
- `public void Uzdrav(int body)` adds health, never above the maximum,
- `public bool JeZivy()` returns `true` if the hero has at least one point of health,
- `public void VypisStav()` stays.

The function `Main` changes the health only through these functions. The lines with the
messages (`Vlk útočí za 30.` and the others) stay in `Main`.

The output must match exactly: spaces, full stops, capital letters and diacritics.
The program prints Slovak text; keep it as it is. When the output matches and the program
has the required structure, commit `Task 19: encapsulate hero` and push.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- The original program breaks the rule in **2 places**: once the maximum limit was forgotten
  and once the 0 limit. When the rules are only in the functions, both mistakes disappear.
- Steps:
  1. Write the functions `Priprav`, `Zran`, `Uzdrav` and `JeZivy` in the class `Hrdina`.
  2. Change `public int Zivoty` and `public int MaxZivoty` to `private`.
  3. Rider now underlines every place in `Main` that changes the health directly.
     Replace exactly those places with calls of the functions.
- When the variable is `private`, Rider does not let you forget the rule: from outside you
  can reach the health only through the functions of the class.

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

The original mistakes: after the elixir the result was `120/100` (the maximum limit was
missing) and after the troll `-20/100` (the 0 limit was missing), which is also why
`Aria padla.` was not printed.

The class `Hrdina` after the rewrite:

```csharp
class Hrdina
{
    public string Meno;
    private int Zivoty;
    private int MaxZivoty;

    public void Priprav(int maxZivoty)
    {
        MaxZivoty = maxZivoty;
        Zivoty = maxZivoty;
    }

    public void Zran(int sila)
    {
        Zivoty = Zivoty - sila;
        if (Zivoty < 0)
        {
            Zivoty = 0;
        }
    }

    public void Uzdrav(int body)
    {
        Zivoty = Zivoty + body;
        if (Zivoty > MaxZivoty)
        {
            Zivoty = MaxZivoty;
        }
    }

    public bool JeZivy()
    {
        return Zivoty > 0;
    }

    public void VypisStav()
    {
        Console.WriteLine(Meno + ": " + Zivoty + "/" + MaxZivoty + " životov");
    }
}
```

The function `Main` after the rewrite:

```csharp
Hrdina hrdina = new Hrdina();
hrdina.Meno = "Aria";
hrdina.Priprav(100);
hrdina.VypisStav();

Console.WriteLine("Vlk útočí za 30.");
hrdina.Zran(30);
hrdina.VypisStav();

Console.WriteLine("Elixír lieči za 50.");
hrdina.Uzdrav(50);
hrdina.VypisStav();

Console.WriteLine("Drak útočí za 80.");
hrdina.Zran(80);
hrdina.VypisStav();

Console.WriteLine("Trol útočí za 60.");
hrdina.Zran(60);
hrdina.VypisStav();

bool zivy = hrdina.JeZivy();
if (zivy == false)
{
    Console.WriteLine(hrdina.Meno + " padla.");
}
```

Why: when a rule is written separately in every place, forgetting it once is enough to
break the game. A class that guards its own data (`private` variables and functions with
the rules) cannot be used the wrong way. This is called encapsulation.

</details>

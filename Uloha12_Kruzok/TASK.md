# Task 12 · Krúžok (Club group)

**Level:** Debugging · ⭐⭐⭐ · about 15 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

The class `Kruzok` (after-school club) keeps a list of members. It can print them and find
the oldest member. The program does not work correctly. Your goal is to fix it so that it
prints exactly this output:

```text
Krúžok Robotika:
1. Ema, 16 rokov
2. Filip, 18 rokov
3. Nina, 17 rokov
Najstarší: Filip, 18 rokov
```

The output must match exactly: spaces, full stops, capital letters and diacritics.
The program prints Slovak text; keep it as it is. **Do not change the function `Main`.**
When the output matches, commit `Task 12: fix club` and push.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- There are **2 mistakes** in the class `Kruzok`. The class `Clen` (member) is correct.
- The first mistake is why all members are the same. You will see the second one only
  after fixing the first.
- What to look at:
  - How many times is `new Clen()` called in the program? So how many `Clen` objects exist?
  - Put a breakpoint in the function `Pridaj` and at the second call look into the list
    `Clenovia`. What happened to Ema when Filip was being added?
  - Who does the function `Najstarsi` compare each member with: the oldest so far, or the first one?

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

| Line | Error | Correct |
|------|-------|---------|
| 11 | one object `novy` is created once for the whole club; every call of `Pridaj` only overwrites it and adds the same object to the list again | delete line 11 and create the object in the function `Pridaj`: `Clen novy = new Clen();` |
| 38 | the member is compared with the first member, not with the oldest so far | `if (clen.Vek > najstarsi.Vek)` |

The function `Pridaj` after the fix:

```csharp
public void Pridaj(string meno, int vek)
{
    Clen novy = new Clen();
    novy.Meno = meno;
    novy.Vek = vek;
    Clenovia.Add(novy);
}
```

Why: a list does not keep a copy of an object, it keeps a reference to it. When you add
the same object to the list three times, the list holds three references to one object.
Changing the name then shows up in all three. That is why every member needs its own
`new Clen()`. When searching for the oldest, compare with whoever is the oldest so far
(`najstarsi`).

</details>

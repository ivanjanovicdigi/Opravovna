# Úloha 17 · Parkovisko

**Úroveň:** Dokončenie · ⭐⭐⭐ · asi 25 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

Trieda `Parkovisko` si pamätá, koľko áut sa zmestí (`Kapacita`) a ŠPZ áut, ktoré práve
stoja na parkovisku. Funkcie s komentárom `TODO` ešte nič nerobia. Tvojím cieľom je
dokončiť ich podľa komentárov nad nimi tak, aby program vypísal presne tento výstup:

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

Výstup musí sedieť presne: medzery, bodky, veľké písmená aj diakritika.
**Funkciu `Main` nemeň.** Keď výstup sedí, urob commit `Úloha 17: dokončené parkovisko` a Push.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- Dokončiť treba **4 funkcie**: `JeNaParkovisku`, `Prichod`, `Odchod` a `VolneMiesta`.
- Začni funkciami `VolneMiesta` a `JeNaParkovisku`. Ostatné dve ich potom použijú.
- Na čo sa pozrieť:
  - Koľko je voľných miest, keď poznáš kapacitu a počet áut v zozname (`Auta.Count`)?
  - `JeNaParkovisku` prejde zoznam cyklom `for` a porovnáva ŠPZ. Pozri si podobnú funkciu
    `Obsahuje` v úlohe 13.
  - V `Prichod` záleží na poradí podmienok: auto, ktoré už stojí na plnom parkovisku,
    má dostať správu „už je na parkovisku“, nie „parkovisko je plné“.
  - Zo zoznamu odstrániš prvok cez `Auta.Remove(spz)`. Odstráni prvý prvok, ktorý sa rovná `spz`.

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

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

Prečo: malé funkcie `JeNaParkovisku` a `VolneMiesta` odpovedajú na jednu otázku a väčšie
funkcie ich iba používajú. Nemusíš tak písať hľadanie v zozname dvakrát. Poradie podmienok
v `Prichod` určuje, ktorá správa vyhrá, keď platia dve naraz.

</details>

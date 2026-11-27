# Úloha 16 · Hádaj číslo

**Úroveň:** Dokončenie · ⭐⭐ · asi 20 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

Hra: počítač si myslí číslo od 1 do 100 a hráč ho háda. Po každom tipe sa dozvie,
či je tajné číslo väčšie, alebo menšie. Tipy mimo 1 až 100 sa nepočítajú do pokusov.
Tvojím cieľom je dokončiť funkciu `Skus` v triede `Hra` a cyklus hry vo funkcii `Main`
(sú označené `TODO`) tak, aby program pri skúšobnom vstupe vypísal presne očakávaný výstup.

### Skúšobný vstup

Po spustení zadaj postupne tieto tipy (každý potvrď Enterom):

```text
50
150
25
37
```

### Očakávaný výstup

Takto má vyzerať konzola, keď zadáš skúšobný vstup:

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

Výstup musí sedieť presne: medzery, bodky, veľké písmená aj diakritika.
Keď výstup sedí, urob commit `Úloha 16: dokončená hra` a Push.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- Dokončiť treba **2 veci**: funkciu `Skus` a cyklus vo funkcii `Main`.
- Začni funkciou `Skus`. Prečítaj si komentár nad ňou: hovorí, čo má vrátiť v ktorom prípade.
- Na čo sa pozrieť:
  - Tip mimo rozsahu treba overiť ako prvý, ešte predtým, než sa zvýši počet pokusov.
  - Na opakovanie, kým hráč neuhádne, sa hodí cyklus `while` s premennou `uhadnute`.
  - Číslo z konzoly načítaš rovnako ako v iných úlohách: `Console.ReadLine()` a `int.Parse`.
  - `Console.Write` vypíše text bez nového riadku, preto tip ostane na riadku `Tvoj tip:`.

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

Funkcia `Skus` v triede `Hra`:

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

Vo funkcii `Main` namiesto komentára `TODO`:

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

Prečo: pravidlá hry sú vo funkcii `Skus`, `Main` iba číta vstup a vypisuje odpovede.
Neplatný tip sa vráti hneď na začiatku cez `return`, takže riadok s `Pokusy` sa preň
nevykoná. Cyklus `while` beží, kým nie je uhádnuté, a skončí, keď sa `uhadnute` zmení na `true`.

</details>

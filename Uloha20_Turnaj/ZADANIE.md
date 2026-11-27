# Úloha 20 · Turnaj

**Úroveň:** Štruktúra · ⭐⭐⭐ · asi 30 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

Program zapíše tri zápasy turnaja, vypíše tabuľku a víťaza. Funguje správne, ale je
napísaný zle: všetko je vo funkcii `Main`, údaje o tíme sú v troch zoznamoch, ktoré musia
stále sedieť index na index, a kód zápasu je skopírovaný trikrát. Tvojím cieľom je
prepísať ho pomocou dvoch tried, ktoré spolupracujú. **Výstup sa nesmie zmeniť:**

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

Skús si najprv sám navrhnúť na papieri: aké triedy by si vytvoril, čo si každá pamätá
a čo vie urobiť? Potom svoj návrh porovnaj s požadovanou štruktúrou.

Požadovaná štruktúra:

- **Trieda `Tim`** je jeden tím: premenné `Nazov`, `Body`, `Goly` a funkcia `Vypis()`,
  ktorá vypíše riadok tabuľky, napríklad `Draci - body: 6, góly: 4`.
- **Trieda `Turnaj`** obsahuje tímy:
  - premenná `Timy` typu `List<Tim>`,
  - `PridajTim(string nazov)` vytvorí tím a pridá ho do zoznamu,
  - `NajdiTim(string nazov)` vráti tím so zadaným názvom,
  - `ZapisZapas(string domaci, string hostia, int golyDomaci, int golyHostia)` vypíše
    riadok `Zápas: ...` a pripíše tímom góly a body (výhra 3, remíza 1, prehra 0),
  - `VypisTabulku()` vypíše `Tabuľka:` a riadky všetkých tímov,
  - `Vitaz()` vráti tím s najviac bodmi.
- **Funkcia `Main`** vytvorí turnaj, pridá tri tímy, zapíše tri zápasy, vypíše tabuľku
  a víťaza. Má mať okolo 15 riadkov.
- V programe nesmú ostať zoznamy `List<string>` ani `List<int>`. Text `"Zápas: "` je
  v programe iba raz.
- Každú triedu daj do samostatného súboru: v Rideri klikni pravým tlačidlom na projekt
  `Uloha20_Turnaj` → Add → Class/Interface → názov `Tim`. Rovnako vytvor `Turnaj`.
  Rider na začiatok nového súboru napíše `namespace Uloha20_Turnaj`. **Zmaž ho.**
  Ak sú za ním zložené zátvorky okolo celej triedy, zmaž aj tie. Súbor `Program.cs`
  namespace nemá a bez tejto úpravy by tvoje triedy nevidel.

Keď výstup sedí a program má požadovanú štruktúru, urob commit
`Úloha 20: triedy Tim a Turnaj` a Push.

**Bonus (nehodnotí sa):** pridaj štvrtý tím `Orly` a dva zápasy s ním. Všimni si, koľko
riadkov to stálo v novej verzii a koľko by to stálo v pôvodnej.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- V tejto úlohe nie je chyba vo výsledku. Ide iba o to, ako je program postavený.
- Postup:
  1. Vytvor triedu `Tim` a v `Main` skús vytvoriť tri tímy a vypísať ich.
  2. Vytvor triedu `Turnaj` so zoznamom `Timy` a funkciami `PridajTim` a `VypisTabulku`.
  3. Dopíš `NajdiTim`: prejde zoznam cyklom `for` a vráti tím, ktorého `Nazov` sa zhoduje.
     Keď ho nenájde, vráti `null`.
  4. Dopíš `ZapisZapas`: najprv si nájdi oba tímy (`Tim d = NajdiTim(domaci);`) a potom
     meň `d.Goly` a `d.Body`. Indexy v troch zoznamoch už hľadať netreba.
  5. Dopíš `Vitaz` a nakoniec zmaž starý kód z `Main`.
- Po každom kroku program spusti a porovnaj výstup.

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

Súbor `Tim.cs`:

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

Súbor `Turnaj.cs`:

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

Súbor `Program.cs`:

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

Prečo: v pôvodnom programe sa o jeden tím starali tri zoznamy a stačilo pomýliť index,
aby sa body pripísali inému tímu. Objekt `Tim` drží svoje údaje pokope. `Turnaj` sa stará
o zoznam tímov a pravidlá zápasu, `Main` iba hovorí, čo sa má stať. Každá časť programu
má jednu úlohu a nový zápas je jeden riadok.

</details>

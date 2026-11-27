# Úloha 19 · Hrdina

**Úroveň:** Štruktúra · ⭐⭐ · asi 20 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

V hre platí pravidlo: životy hrdinu nikdy neklesnú pod 0 a nikdy nestúpnu nad maximum.
Trieda `Hrdina` má všetko `public` a funkcia `Main` mení životy priamo, pri každom
útoku a liečení zvlášť. Tvojím cieľom je presunúť pravidlá do triedy `Hrdina` tak, aby ich
zvonka nebolo možné obísť, a dosiahnuť presne tento výstup:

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

Požadovaná štruktúra triedy `Hrdina`:

- premenné `Zivoty` a `MaxZivoty` sú `private` (nie `public`),
- `public void Priprav(int maxZivoty)` nastaví maximum a plné životy na začiatok hry,
- `public void Zran(int sila)` uberie životy, nikdy nie pod 0,
- `public void Uzdrav(int body)` pridá životy, nikdy nie nad maximum,
- `public bool JeZivy()` vráti `true`, ak má hrdina aspoň jeden život,
- `public void VypisStav()` ostáva.

Funkcia `Main` mení životy iba cez tieto funkcie. Riadky so správami
(`Vlk útočí za 30.` a ďalšie) v `Main` ostávajú.

Výstup musí sedieť presne: medzery, bodky, veľké písmená aj diakritika.
Keď výstup sedí a program má požadovanú štruktúru, urob commit
`Úloha 19: zapuzdrenie hrdinu` a Push.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- Pôvodný program porušuje pravidlo na **2 miestach**: raz sa zabudlo na hranicu
  maxima a raz na hranicu 0. Keď budú pravidlá iba vo funkciách, zmiznú obe chyby.
- Postup:
  1. Do triedy `Hrdina` dopíš funkcie `Priprav`, `Zran`, `Uzdrav` a `JeZivy`.
  2. Zmeň `public int Zivoty` a `public int MaxZivoty` na `private`.
  3. Rider teraz podčiarkne v `Main` každé miesto, ktoré mení životy priamo.
     Presne tieto miesta nahraď volaním funkcií.
- Keď je premenná `private`, Rider ti nedovolí zabudnúť na pravidlo: ku životom sa
  zvonka dostaneš iba cez funkcie triedy.

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

Pôvodné chyby: po elixíre vyšlo `120/100` (chýbala hranica maxima) a po trolovi `-20/100`
(chýbala hranica 0), preto sa nevypísalo ani `Aria padla.`.

Trieda `Hrdina` po prepise:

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

Funkcia `Main` po prepise:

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

Prečo: keď je pravidlo napísané na každom mieste zvlášť, stačí raz zabudnúť a hra sa
pokazí. Trieda, ktorá si svoje údaje stráži sama (`private` premenné a funkcie s pravidlami),
sa nedá použiť zle. Tomu sa hovorí zapuzdrenie.

</details>

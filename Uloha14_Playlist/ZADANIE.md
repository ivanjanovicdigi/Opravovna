# Úloha 14 · Playlist

**Úroveň:** Dokončenie · ⭐⭐ · asi 20 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

Triedy `Pesnicka` a `Playlist` sú rozpracované. Funkcie s komentárom `TODO` ešte nič
nerobia. Tvojím cieľom je dokončiť ich podľa komentárov nad nimi tak, aby program
vypísal presne tento výstup:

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

Výstup musí sedieť presne: medzery, bodky, veľké písmená aj diakritika.
**Funkciu `Main` nemeň.** Keď výstup sedí, urob commit `Úloha 14: dokončený playlist` a Push.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- Dokončiť treba **5 funkcií**: `DlzkaText`, `VypisVsetky`, `CelkovaDlzka`, `VypisOd` a `Najdlhsia`.
- Kým nedokončíš funkciu `Najdlhsia`, program na konci spadne. Postupuj po jednej funkcii
  a po každej program spusti.
- Funkcia `Vypis` v triede `Pesnicka` už vie vypísať jednu pesničku. Použi ju.
- Na čo sa pozrieť:
  - Pri celých číslach `/` delí bez zvyšku a `%` vráti zvyšok: `215 / 60` je `3`,
    `215 % 60` je `35`. Rovnako to robí funkcia `Main` pri celkovej dĺžke.
  - Ak je sekúnd menej ako 10, treba pred ne pridať nulu: `3:05`, nie `3:5`.
  - Poradové číslo je o 1 väčšie ako index.
  - Najdlhšia pesnička: začni prvou pesničkou a porovnávaj ju s ostatnými.

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

V triede `Pesnicka`:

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

V triede `Playlist`:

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

Prečo: každá funkcia robí jednu vec a ostatné ju iba používajú. `VypisVsetky` a `VypisOd`
nepíšu formát pesničky znova, ale volajú `Vypis`, takže formát je v programe iba raz.
`Console.Write` nevypíše nový riadok, preto poradové číslo a pesnička ostanú na jednom riadku.

</details>

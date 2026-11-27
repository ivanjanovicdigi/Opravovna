# Úloha 12 · Krúžok

**Úroveň:** Ladenie · ⭐⭐⭐ · asi 15 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

Trieda `Kruzok` drží zoznam členov krúžku. Vie ich vypísať a nájsť najstaršieho člena.
Program nefunguje správne. Tvojím cieľom je opraviť ho tak, aby vypísal presne tento výstup:

```text
Krúžok Robotika:
1. Ema, 16 rokov
2. Filip, 18 rokov
3. Nina, 17 rokov
Najstarší: Filip, 18 rokov
```

Výstup musí sedieť presne: medzery, bodky, veľké písmená aj diakritika.
**Funkciu `Main` nemeň.** Keď výstup sedí, urob commit `Úloha 12: oprava krúžku` a Push.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- V triede `Kruzok` sú **2 chyby**. Trieda `Clen` je v poriadku.
- Prvá chyba je, prečo sú všetci členovia rovnakí. Druhú uvidíš až po oprave prvej.
- Na čo sa pozrieť:
  - Koľkokrát sa v programe zavolá `new Clen()`? Koľko objektov typu `Clen` teda vznikne?
  - Daj breakpoint do funkcie `Pridaj` a pri druhom volaní sa pozri do zoznamu
    `Clenovia`. Čo sa stalo s Emou, keď sa pridával Filip?
  - S kým porovnáva funkcia `Najstarsi` každého člena: s doteraz najstarším, alebo s prvým?

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

| Riadok | Chyba | Správne |
|--------|-------|---------|
| 11 | jeden objekt `novy` vznikne raz pre celý krúžok; každé volanie `Pridaj` ho iba prepíše a do zoznamu pridá znova ten istý objekt | riadok 11 zmaž a objekt vytváraj vo funkcii `Pridaj`: `Clen novy = new Clen();` |
| 38 | člen sa porovnáva s prvým členom, nie s doteraz najstarším | `if (clen.Vek > najstarsi.Vek)` |

Funkcia `Pridaj` po oprave:

```csharp
public void Pridaj(string meno, int vek)
{
    Clen novy = new Clen();
    novy.Meno = meno;
    novy.Vek = vek;
    Clenovia.Add(novy);
}
```

Prečo: zoznam si nepamätá kópiu objektu, ale odkaz na neho. Keď do zoznamu trikrát pridáš
ten istý objekt, sú v ňom tri odkazy na jeden objekt. Zmena mena sa potom prejaví vo
všetkých troch. Každý člen preto potrebuje vlastné `new Clen()`.
Pri hľadaní najstaršieho porovnávaš s tým, kto je zatiaľ najstarší (`najstarsi`).

</details>

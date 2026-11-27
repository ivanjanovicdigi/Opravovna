# Úloha 10 · Sporenie

**Úroveň:** Ladenie · ⭐⭐ · asi 10 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

Program počíta, koľko mesiacov treba sporiť na vec. Kto sporí 0 € mesačne, nikdy
nenasporí. Program nefunguje správne. Tvojím cieľom je opraviť ho tak, aby vypísal
presne tento výstup:

```text
Slúchadlá za 100 €, sporím 20 € mesačne: 5 mesiacov
Bicykel za 300 €, sporím 0 € mesačne: nikdy to nenasporím
Mobil za 450 €, sporím 40 € mesačne: 12 mesiacov
```

Výstup musí sedieť presne: medzery, bodky, veľké písmená aj diakritika.
**Funkciu `Main` nemeň.** Ak sa program zasekne, zastav ho tlačidlom Stop (červený štvorec).
Keď výstup sedí, urob commit `Úloha 10: oprava sporenia` a Push.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- Vo funkcii `PocetMesiacov` sú **3 chyby**. Dve z nich zaseknú program, takže nič nevypíše.
- Prečítaj si komentár nad funkciou `PocetMesiacov`: hovorí, čo má funkcia robiť.
- Keď je program zaseknutý, môžeš ho v Debug režime pozastaviť (Pause) a pozrieť sa,
  v ktorom cykle stojí a aké hodnoty majú premenné.
- Na čo sa pozrieť:
  - Cyklus `while` beží, kým platí podmienka. Mení sa v cykle niečo, od čoho podmienka závisí?
  - 100 € po 20 € mesačne je presne 5 mesiacov, nie 6. Kedy sa má sporenie skončiť?
  - Čo sa stane pri sporení 0 € mesačne? Funkcia to má zistiť ešte pred cyklom.

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

| Riadok | Chyba | Správne |
|--------|-------|---------|
| 12 | v cykle sa nikdy nepripočíta úspora, `usporene` ostane 0 a cyklus beží donekonečna | pred riadok 12 pridaj `usporene = usporene + mesacne;` |
| 8 | pri sporení 0 € sa podmienka cyklu nikdy nezmení a program sa zasekne | pred riadok 8 pridaj `if (mesacne <= 0) { return -1; }` |
| 10 | pri presnej sume (100 € = 5 × 20 €) sa sporí o mesiac navyše | `while (usporene < cena)` |

Funkcia po oprave:

```csharp
static int PocetMesiacov(int cena, int mesacne)
{
    if (mesacne <= 0)
    {
        return -1;
    }

    int usporene = 0;
    int mesiace = 0;
    while (usporene < cena)
    {
        usporene = usporene + mesacne;
        mesiace = mesiace + 1;
    }
    return mesiace;
}
```

Prečo: cyklus `while` skončí iba vtedy, keď sa jeho podmienka zmení na nepravdu.
Preto sa v ňom musí meniť premenná, ktorú podmienka kontroluje. Prípad, keď by cyklus
nikdy neskončil (0 € mesačne), treba vyriešiť ešte pred cyklom. Sporíme, kým máme
**menej** ako cenu: pri presnej sume už sporiť netreba.

</details>

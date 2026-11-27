# Úloha 13 · Nákupný košík

**Úroveň:** Ladenie · ⭐⭐⭐ · asi 15 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

Trieda `Kosik` drží zoznam položiek nákupu. Vie ich vypísať, spočítať cenu a zistiť,
či je niečo v košíku. Program nefunguje správne. Tvojím cieľom je opraviť ho tak,
aby vypísal presne tento výstup:

```text
1 x pizza po 8 € = 8 €
3 x kofola po 2 € = 6 €
4 x zmrzlina po 1 € = 4 €
Spolu: 18 €
Je v košíku kofola? áno
Je v košíku bageta? nie
```

Výstup musí sedieť presne: medzery, bodky, veľké písmená aj diakritika.
**Funkciu `Main` nemeň.** Keď výstup sedí, urob commit `Úloha 13: oprava košíka` a Push.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- V triede `Kosik` sú **3 chyby**. Trieda `Polozka` je v poriadku.
- Program najprv spadne s chybou `NullReferenceException`. Znamená to, že program chcel
  použiť objekt, ktorý ešte nevznikol.
- Pozri sa aj na žlté upozornenia (warnings), ktoré Rider ukáže pri zostavení. Dve z nich
  ukazujú presne na chyby.
- Na čo sa pozrieť:
  - Aj zoznam je objekt. Kde v triede `Kosik` vzniká cez `new`?
  - Vo funkcii `Spolu` sleduj premennú `sucet` breakpointom: pripočítava sa, alebo sa prepisuje?
  - `return` ukončí funkciu hneď, aj keď cyklus ešte neprešiel všetky položky.
    Kedy už naozaj vieme, že položka v košíku nie je?

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

| Riadok | Chyba | Správne |
|--------|-------|---------|
| 22 | zoznam `Polozky` nikdy nevznikne, pridanie položky spadne | `public List<Polozka> Polozky = new List<Polozka>();` |
| 50 | súčet sa v každom kroku prepíše cenou poslednej položky | `sucet = sucet + cena;` |
| 65 až 68 | vetva `else` s `return false` ukončí hľadanie už pri prvej položke | celú vetvu `else` zmaž, `return false;` za cyklom stačí |

Prečo: premenná typu zoznam je iba miesto pre zoznam. Samotný zoznam vznikne až cez `new`.
Pri sčítavaní treba k doterajšiemu súčtu pripočítať, nie ho nahradiť. Že položka v košíku
nie je, vieme až vtedy, keď cyklus prejde všetky položky, preto `return false` patrí za cyklus.

</details>

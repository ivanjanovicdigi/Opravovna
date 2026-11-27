# Úloha 09 · Silné heslo

**Úroveň:** Ladenie · ⭐⭐⭐ · asi 15 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

Funkcia `JeSilne` má overiť, či je heslo silné. Silné heslo má **naraz**:

- aspoň 8 znakov,
- aspoň jednu číslicu,
- aspoň jedno veľké písmeno.

Program nefunguje správne. Tvojím cieľom je opraviť ho tak, aby vypísal presne tento výstup:

```text
macka -> slabé
mackamacka -> slabé
Macka12 -> slabé
kocur2024 -> slabé
Pes12345 -> silné
Lev2024ab -> silné
```

Výstup musí sedieť presne: medzery, bodky, veľké písmená aj diakritika.
**Funkciu `Main` nemeň.** Keď výstup sedí, urob commit `Úloha 09: oprava kontroly hesla` a Push.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- Vo funkcii `JeSilne` sú **3 chyby**.
- Po oprave jednej chyby sa výstup môže na chvíľu zhoršiť. Zlé riadky ťa navedú na ďalšiu chybu.
- Vyskúšaj breakpoint: daj ho na riadok `return` vo funkcii `JeSilne`, spusti Debug
  a pri každom hesle si pozri hodnoty `maDlzku`, `maCislicu` a `maVelkePismeno`.
- Na čo sa pozrieť:
  - Čo znamená `||` a čo `&&`? Majú platiť všetky tri pravidlá naraz.
  - „Aspoň 8 znakov“: je heslo s presne 8 znakmi v poriadku?
  - Heslo `Lev2024ab` má číslice, ale nekončí číslicou. Čo sa stane s `maCislicu`
    pri písmenách `a` a `b` na konci?

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

| Riadok | Chyba | Správne |
|--------|-------|---------|
| 36 | `\|\|` (alebo) stačí, aby platilo jedno pravidlo | `return maDlzku && maCislicu && maVelkePismeno;` |
| 10 | heslo s presne 8 znakmi neprejde | `bool maDlzku = heslo.Length >= 8;` |
| 20 až 23 | vetva `else` prepíše `maCislicu` pri každom znaku, ktorý nie je číslica, takže rozhoduje iba posledný znak | celú vetvu `else` zmaž |

Prečo: `&&` znamená „a zároveň“, `||` znamená „alebo“. „Aspoň 8“ zahŕňa aj 8, preto `>=`.
Premenná `maCislicu` sa má zmeniť na `true`, keď cyklus nájde prvú číslicu, a potom
sa už nemá meniť späť. Vetva `else` ju pri každom písmene nastavila znova na `false`.

</details>

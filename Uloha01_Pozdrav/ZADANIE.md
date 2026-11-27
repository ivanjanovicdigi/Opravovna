# Úloha 01 · Pozdrav

**Úroveň:** Kompilácia · ⭐ · asi 5 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

Program sa nedá spustiť. Tvojím cieľom je opraviť ho tak, aby vypísal presne
tento výstup:

```text
Ahoj, Lucia!
Máš 17 rokov.
O rok budeš mať 18 rokov.
Pekný deň, Lucia!
```

Výstup musí sedieť presne: medzery, bodky, veľké písmená aj diakritika.
Keď sedí, urob commit `Úloha 01: oprava chýb` a Push.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- V programe sú **4 chyby**, každá na inom riadku.
- Rider podčiarkne chybu červenou vlnovkou. Keď na ňu ukážeš myšou, napíše, čo je zle.
  Pri spustení vypíše zoznam chýb aj so súborom a číslom riadku.
- Opravuj zhora. Kompilátor najprv hlási chyby zápisu, napríklad chýbajúci znak.
  Chyby v názvoch ukáže až potom, keď sú chyby zápisu opravené.
- Na čo sa pozrieť:
  - Ako končí každý príkaz?
  - Má každá otvorená zátvorka `(` aj zatvorenú `)`?
  - Sú názvy napísané rovnako, aj veľké a malé písmená?

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

| Riadok | Chyba | Správne |
|--------|-------|---------|
| 7 | chýba `;` na konci príkazu | `string meno = "Lucia";` |
| 10 | `Writeline` s malým `l` neexistuje | `Console.WriteLine("Ahoj, " + meno + "!");` |
| 12 | chýba zatvorená zátvorka `)` | `Console.WriteLine("O rok budeš mať " + (vek + 1) + " rokov.");` |
| 13 | premenná `Meno` neexistuje, volá sa `meno` | `Console.WriteLine("Pekný deň, " + meno + "!");` |

Prečo: každý príkaz v C# končí bodkočiarkou a každá zátvorka musí byť uzavretá.
C# rozlišuje veľké a malé písmená v názvoch funkcií aj premenných:
`WriteLine` a `Writeline` sú dva rôzne názvy, rovnako `meno` a `Meno`.

</details>

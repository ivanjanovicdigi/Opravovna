# Úloha 04 · Zvieratá

**Úroveň:** Kompilácia · ⭐⭐ · asi 10 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

Trieda `Zviera` si pamätá meno a hlad zvieraťa. Kŕmenie zníži hlad o 2, nikdy však
nie pod 0. Program sa nedá spustiť. Tvojím cieľom je opraviť ho tak, aby vypísal
presne tento výstup:

```text
Micka má hlad 5.
Micka má hlad 3.
Dunčo má hlad 0.
```

Výstup musí sedieť presne: medzery, bodky, veľké písmená aj diakritika.
Keď výstup sedí, urob commit `Úloha 04: oprava tried` a Push.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- Programátor urobil **4 chyby**. Všetky súvisia s triedami a objektmi.
- Jedna z nich spôsobí červené podčiarknutie na štyroch riadkoch naraz.
- Na čo sa pozrieť:
  - Ako vzniká nový objekt?
  - Kto smie zavolať funkciu, pred ktorou nie je `public`?
  - Je názov triedy všade napísaný rovnako?
  - Ako sa volá funkcia, ktorá nemá parametre?

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

| Riadok | Chyba | Správne |
|--------|-------|---------|
| 26 | objekt sa vytvára bez `new` | `Zviera macka = new Zviera();` |
| 7 | funkcia `Nakrm` nie je `public`, `Main` ju nemôže zavolať (Rider podčiarkne všetky štyri volania) | `public void Nakrm()` |
| 32 | preklep v názve triedy | `Zviera pes = new Zviera();` |
| 37 | funkcia sa volá bez zátvoriek | `pes.VypisStav();` |

Prečo: nový objekt vzniká vždy cez `new`. Funkcia bez `public` je súkromná (`private`):
môže ju zavolať iba samotná trieda, nie funkcia `Main`. Názov triedy musí byť všade
rovnaký. Aj funkcia bez parametrov sa volá so zátvorkami `()`.

</details>

# Úloha 03 · Záhrada

**Úroveň:** Kompilácia · ⭐⭐ · asi 10 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

Program počíta dĺžku plotu a plochu trávnika pre záhradu so stranami 5 m a 3 m.
Nedá sa spustiť. Tvojím cieľom je opraviť ho tak, aby vypísal presne tento výstup:

```text
Záhrada má rozmery 5 x 3 m.
Plot bude dlhý 16 m.
Trávnik má 15 m².
```

Výstup musí sedieť presne: medzery, bodky, veľké písmená aj diakritika.
Rozmery 5 a 3 nepíš ručne do textu výpisu. Program ich má mať uložené v premenných.
Keď výstup sedí, urob commit `Úloha 03: oprava funkcií` a Push.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- Programátor urobil **4 chyby**. Všetky súvisia s funkciami: ako sa píšu a ako sa volajú.
- Rider najprv ukáže iba jednu z nich. Ďalšie sa objavia, keď opravíš prvú.
- Jedna chyba sa prejaví na dvoch miestach naraz.
- Na čo sa pozrieť:
  - Čo musí mať každá funkcia pred svojím názvom?
  - Čo musí urobiť funkcia, ktorá nie je `void`, kým skončí?
  - Koľko hodnôt treba zadať pri volaní funkcie, ktorá má dva parametre?
  - Kde existujú premenné `a` a `b`? Platia aj vo funkcii `Main`?

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

| Riadok | Chyba | Správne |
|--------|-------|---------|
| 10 | funkcia `Obsah` nemá návratový typ | `static int Obsah(int a, int b)` |
| 6 | funkcia `Obvod` vypočíta výsledok, ale nevráti ho (Rider hlási riadok 4) | za riadok 6 pridaj `return vysledok;` |
| 23 | funkcia `Obvod` má dva parametre, volanie dáva iba jednu hodnotu | `int obvod = Obvod(a, b);` |
| 26 | premenné `a` a `b` vo funkcii `Main` neexistujú | na začiatok funkcie `Main` pridaj `int a = 5;` a `int b = 3;` |

Funkcia `Main` po oprave:

```csharp
// Záhrada má strany 5 m a 3 m.
int a = 5;
int b = 3;
int obvod = Obvod(a, b);
int obsah = Obsah(a, b);

Console.WriteLine("Záhrada má rozmery " + a + " x " + b + " m.");
Console.WriteLine("Plot bude dlhý " + obvod + " m.");
Console.WriteLine("Trávnik má " + obsah + " m².");
```

Prečo: každá funkcia má pred názvom typ výsledku (`int`, `double`, `string`, `void` ...).
Funkcia, ktorá nie je `void`, musí výsledok vrátiť cez `return`. Pri volaní treba zadať
toľko hodnôt, koľko má funkcia parametrov. Premenná platí iba vo funkcii, v ktorej vznikla:
parametre `a` a `b` funkcie `Obvod` funkcia `Main` nevidí, preto potrebuje vlastné premenné.

</details>

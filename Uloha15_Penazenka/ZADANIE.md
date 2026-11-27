# Úloha 15 · Peňaženka

**Úroveň:** Dokončenie · ⭐⭐⭐ · asi 20 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

Program je jednoduchá peňaženka s menu. Príkazy `vklad` a `stav` fungujú. Tvojím cieľom
je dokončiť funkciu `Vyber` v triede `Penazenka` a príkazy `vyber` a `koniec` vo funkcii
`Main` (sú označené `TODO`) tak, aby program pri skúšobnom vstupe vypísal presne
očakávaný výstup.

### Skúšobný vstup

Po spustení zadaj postupne tieto riadky (každý potvrď Enterom):

```text
stav
vklad
15
vyber
50
vyber
30
stav
nakup
koniec
```

### Očakávaný výstup

Takto má vyzerať konzola, keď zadáš skúšobný vstup:

```text
Peňaženka: Tomáš
Príkazy: vklad, vyber, stav, koniec
Zadaj príkaz: stav
Zostatok: 20 €
Zadaj príkaz: vklad
Zadaj sumu: 15
Vložené: 15 €
Zadaj príkaz: vyber
Zadaj sumu: 50
Nedostatok peňazí.
Zadaj príkaz: vyber
Zadaj sumu: 30
Vybraté: 30 €
Zadaj príkaz: stav
Zostatok: 5 €
Zadaj príkaz: nakup
Neznámy príkaz.
Zadaj príkaz: koniec
Koniec programu.
```

Výstup musí sedieť presne: medzery, bodky, veľké písmená aj diakritika.
Kým nefunguje príkaz `koniec`, program zastavíš tlačidlom Stop (červený štvorec).
Keď výstup sedí, urob commit `Úloha 15: dokončená peňaženka` a Push.

**Bonus (nehodnotí sa):** ošetri, aby sa nedala vložiť ani vybrať záporná suma alebo nula.
Program vtedy vypíše `Suma musí byť kladná.` a zostatok sa nezmení.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- Dokončiť treba **3 veci**: funkciu `Vyber` a dve vetvy menu, `vyber` a `koniec`.
- Nové vetvy `else if` patria pred posledné `else`.
- Príkaz `vyber` načíta sumu presne tak ako príkaz `vklad`. Pozri si, ako to robí.
- Na čo sa pozrieť:
  - Vo funkcii `Vyber`: kedy je peňazí dosť? Porovnaj sumu so zostatkom.
  - Cyklus `while (bezi)` skončí, keď premenná `bezi` dostane hodnotu `false`.

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

Funkcia `Vyber` v triede `Penazenka`:

```csharp
public void Vyber(int suma)
{
    if (suma > Zostatok)
    {
        Console.WriteLine("Nedostatok peňazí.");
    }
    else
    {
        Zostatok = Zostatok - suma;
        Console.WriteLine("Vybraté: " + suma + " €");
    }
}
```

Vo funkcii `Main` namiesto komentárov `TODO`, pred posledné `else`:

```csharp
else if (prikaz == "vyber")
{
    Console.Write("Zadaj sumu: ");
    string text = Console.ReadLine();
    int suma = int.Parse(text);
    penazenka.Vyber(suma);
}
else if (prikaz == "koniec")
{
    Console.WriteLine("Koniec programu.");
    bezi = false;
}
```

Prečo: o tom, či sa dá vybrať, rozhoduje peňaženka sama, preto je podmienka vo funkcii
`Vyber`, nie v `Main`. Menu iba načíta vstup a zavolá správnu funkciu. Cyklus skončí,
keď sa zmení premenná v jeho podmienke.

</details>

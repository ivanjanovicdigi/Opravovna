# Úloha 18 · Vysvedčenie

**Úroveň:** Štruktúra · ⭐⭐ · asi 20 minút

English version: [TASK.md](TASK.md)

## 1 · Zadanie

Program vypíše priemer a výsledok troch žiakov. Ten istý kód je v ňom skopírovaný
trikrát za sebou. Tvojím cieľom je prepísať program pomocou funkcií, pridať štvrtú
žiačku a dosiahnuť presne tento výstup:

```text
Žiak: Adam
Priemer: 1.25
Výsledok: prospel s vyznamenaním
Žiak: Bea
Priemer: 2.5
Výsledok: prospel
Žiak: Cyril
Priemer: 4
Výsledok: neprospel
Žiak: Dana
Priemer: 1.5
Výsledok: prospel s vyznamenaním
```

Požadovaná štruktúra:

- `static double Priemer(int[] znamky)` vráti priemer známok,
- `static bool MaPatku(int[] znamky)` vráti `true`, ak je medzi známkami 5,
- `static void VypisVysvedcenie(string meno, int[] znamky)` vypíše meno, priemer
  a výsledok a použije pritom obe funkcie vyššie,
- funkcia `Main` iba pripraví známky a štyrikrát zavolá `VypisVysvedcenie`,
- text `"Žiak: "` je v celom programe iba raz.

Pravidlá výsledku: s päťkou žiak neprospel; inak s priemerom najviac 1.5 prospel
s vyznamenaním; inak prospel. Štvrtá žiačka je **Dana** so známkami 1, 2, 2, 1.

Výstup musí sedieť presne: medzery, bodky, veľké písmená aj diakritika.
Keď výstup sedí a program má požadovanú štruktúru, urob commit
`Úloha 18: funkcie namiesto kopírovania` a Push.

> **Odporúčanie:** rieš úlohu bez AI (ChatGPT, Copilot, AI Assistant v Rideri).
> Cieľom je naučiť sa chyby hľadať a opravovať sám.

Skús to najprv sám. Nápoveda a riešenie sú nižšie, schované.

---

## 2 · Nápoveda

<details>
<summary>Otvor, ak si sa zasekol</summary>

- Pri kopírovaní vznikla **1 chyba**: jeden žiak dostane zlý výsledok. Pri prepise
  do funkcií zmizne sama, lebo kód bude iba raz.
- Postup:
  1. Vytvor funkciu `VypisVysvedcenie` a presuň do nej blok prvého žiaka. Premenné
     `meno1` a `znamky1` nahraď parametrami `meno` a `znamky`.
  2. Zavolaj ju pre Adama a over, že výstup pre neho sedí.
  3. Zmaž bloky ostatných žiakov a zavolaj funkciu aj pre nich. Pridaj Danu.
  4. Z funkcie vyber výpočet priemeru do `Priemer` a hľadanie päťky do `MaPatku`.
- Po každom kroku program spusti. Výstup sa nemá zmeniť (okrem opraveného žiaka a Dany).

</details>

---

## 3 · Riešenie

<details>
<summary>Otvor až po vlastnom pokuse</summary>

Chyba z kopírovania: v bloku tretieho žiaka (riadok 88) sa päťka hľadá v `znamky2`
namiesto `znamky3`, preto Cyril vyšiel „prospel“.

Celý program po prepise:

```csharp
class Program
{
    static double Priemer(int[] znamky)
    {
        int sucet = 0;
        for (int i = 0; i < znamky.Length; i++)
        {
            sucet = sucet + znamky[i];
        }
        double priemer = (double)sucet / znamky.Length;
        return priemer;
    }

    static bool MaPatku(int[] znamky)
    {
        for (int i = 0; i < znamky.Length; i++)
        {
            if (znamky[i] == 5)
            {
                return true;
            }
        }
        return false;
    }

    static void VypisVysvedcenie(string meno, int[] znamky)
    {
        Console.WriteLine("Žiak: " + meno);

        double priemer = Priemer(znamky);
        Console.WriteLine("Priemer: " + priemer);

        bool maPatku = MaPatku(znamky);
        if (maPatku)
        {
            Console.WriteLine("Výsledok: neprospel");
        }
        else if (priemer <= 1.5)
        {
            Console.WriteLine("Výsledok: prospel s vyznamenaním");
        }
        else
        {
            Console.WriteLine("Výsledok: prospel");
        }
    }

    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        int[] znamkyAdam = { 1, 2, 1, 1 };
        int[] znamkyBea = { 2, 3, 3, 2 };
        int[] znamkyCyril = { 4, 3, 5, 4 };
        int[] znamkyDana = { 1, 2, 2, 1 };

        VypisVysvedcenie("Adam", znamkyAdam);
        VypisVysvedcenie("Bea", znamkyBea);
        VypisVysvedcenie("Cyril", znamkyCyril);
        VypisVysvedcenie("Dana", znamkyDana);
    }
}
```

Prečo: keď je kód skopírovaný trikrát, chybu treba opraviť na troch miestach a ľahko sa
na jedno zabudne. Presne to sa tu stalo. Vo funkcii je kód iba raz, oprava platí pre
všetkých a nový žiak je jeden riadok.

</details>

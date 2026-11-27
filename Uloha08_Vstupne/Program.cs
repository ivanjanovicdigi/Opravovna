class Program
{
    // Vráti cenu vstupenky do ZOO podľa veku:
    //  - deti do 6 rokov (vrátane) majú vstup zadarmo,
    //  - deti a mládež od 7 do 17 rokov platia 5 €,
    //  - dospelí od 18 do 64 rokov platia 12 €,
    //  - seniori od 65 rokov platia 6 €.
    static int Cena(int vek)
    {
        if (vek >= 18)
        {
            return 12;
        }
        else if (vek >= 65)
        {
            return 6;
        }
        else if (vek > 7)
        {
            return 5;
        }
        else
        {
            return 0;
        }
    }

    // Vráti súčet cien vstupeniek pre všetkých členov rodiny.
    static int CenaPreRodinu(int[] veky)
    {
        int sucet = 0;
        for (int i = 0; i < veky.Length; i++)
        {
            int cena = Cena(veky[i]);
            sucet = sucet + cena;
        }
        return sucet;
    }

    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        int[] skusobneVeky = { 3, 6, 7, 12, 17, 18, 40, 64, 65, 80 };
        for (int i = 0; i < skusobneVeky.Length; i++)
        {
            int vek = skusobneVeky[i];
            int cena = Cena(vek);
            Console.WriteLine("Vek " + vek + ": " + cena + " €");
        }

        int[] rodina = { 40, 38, 12, 6, 70 };
        int spolu = CenaPreRodinu(rodina);
        Console.WriteLine("Rodina s vekmi 40, 38, 12, 6 a 70 zaplatí: " + spolu + " €");
    }
}

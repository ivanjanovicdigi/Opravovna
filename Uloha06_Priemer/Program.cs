class Program
{
    // Vráti priemer známok, napríklad pre známky 1, 2, 2, 1 vráti 1.5.
    static double Priemer(int[] znamky)
    {
        int sucet = 0;
        for (int i = 0; i <= znamky.Length; i++)
        {
            sucet = sucet + znamky[i];
        }
        double priemer = sucet / znamky.Length;
        return priemer;
    }

    static void VypisPredmet(string predmet, int[] znamky)
    {
        Console.WriteLine(predmet);

        Console.Write("Známky:");
        for (int i = 0; i < znamky.Length; i++)
        {
            Console.Write(" " + znamky[i]);
        }
        Console.WriteLine();

        double priemer = Priemer(znamky);
        // Math.Round zaokrúhli číslo na 2 desatinné miesta.
        double zaokruhleny = Math.Round(priemer, 2);
        Console.WriteLine("Priemer: " + zaokruhleny);
    }

    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        int[] matematika = { 1, 2, 2, 3, 1, 2 };
        int[] fyzika = { 2, 2, 1, 1 };
        int[] chemia = { 3, 4, 2 };

        VypisPredmet("Matematika", matematika);
        VypisPredmet("Fyzika", fyzika);
        VypisPredmet("Chémia", chemia);
    }
}

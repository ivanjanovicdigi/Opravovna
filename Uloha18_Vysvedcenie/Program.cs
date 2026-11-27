class Program
{
    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string meno1 = "Adam";
        int[] znamky1 = { 1, 2, 1, 1 };
        string meno2 = "Bea";
        int[] znamky2 = { 2, 3, 3, 2 };
        string meno3 = "Cyril";
        int[] znamky3 = { 4, 3, 5, 4 };

        // Prvý žiak
        Console.WriteLine("Žiak: " + meno1);
        int sucet1 = 0;
        for (int i = 0; i < znamky1.Length; i++)
        {
            sucet1 = sucet1 + znamky1[i];
        }
        double priemer1 = (double)sucet1 / znamky1.Length;
        Console.WriteLine("Priemer: " + priemer1);
        bool maPatku1 = false;
        for (int i = 0; i < znamky1.Length; i++)
        {
            if (znamky1[i] == 5)
            {
                maPatku1 = true;
            }
        }
        if (maPatku1)
        {
            Console.WriteLine("Výsledok: neprospel");
        }
        else if (priemer1 <= 1.5)
        {
            Console.WriteLine("Výsledok: prospel s vyznamenaním");
        }
        else
        {
            Console.WriteLine("Výsledok: prospel");
        }

        // Druhý žiak
        Console.WriteLine("Žiak: " + meno2);
        int sucet2 = 0;
        for (int i = 0; i < znamky2.Length; i++)
        {
            sucet2 = sucet2 + znamky2[i];
        }
        double priemer2 = (double)sucet2 / znamky2.Length;
        Console.WriteLine("Priemer: " + priemer2);
        bool maPatku2 = false;
        for (int i = 0; i < znamky2.Length; i++)
        {
            if (znamky2[i] == 5)
            {
                maPatku2 = true;
            }
        }
        if (maPatku2)
        {
            Console.WriteLine("Výsledok: neprospel");
        }
        else if (priemer2 <= 1.5)
        {
            Console.WriteLine("Výsledok: prospel s vyznamenaním");
        }
        else
        {
            Console.WriteLine("Výsledok: prospel");
        }

        // Tretí žiak
        Console.WriteLine("Žiak: " + meno3);
        int sucet3 = 0;
        for (int i = 0; i < znamky3.Length; i++)
        {
            sucet3 = sucet3 + znamky3[i];
        }
        double priemer3 = (double)sucet3 / znamky3.Length;
        Console.WriteLine("Priemer: " + priemer3);
        bool maPatku3 = false;
        for (int i = 0; i < znamky3.Length; i++)
        {
            if (znamky2[i] == 5)
            {
                maPatku3 = true;
            }
        }
        if (maPatku3)
        {
            Console.WriteLine("Výsledok: neprospel");
        }
        else if (priemer3 <= 1.5)
        {
            Console.WriteLine("Výsledok: prospel s vyznamenaním");
        }
        else
        {
            Console.WriteLine("Výsledok: prospel");
        }
    }
}

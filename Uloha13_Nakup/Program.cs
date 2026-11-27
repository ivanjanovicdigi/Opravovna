class Polozka
{
    public string Nazov;
    public int Cena;
    public int Pocet;

    public int CenaSpolu()
    {
        int spolu = Cena * Pocet;
        return spolu;
    }

    public void Vypis()
    {
        int spolu = CenaSpolu();
        Console.WriteLine(Pocet + " x " + Nazov + " po " + Cena + " € = " + spolu + " €");
    }
}

class Kosik
{
    public List<Polozka> Polozky;

    public void Pridaj(string nazov, int cena, int pocet)
    {
        Polozka polozka = new Polozka();
        polozka.Nazov = nazov;
        polozka.Cena = cena;
        polozka.Pocet = pocet;
        Polozky.Add(polozka);
    }

    public void VypisObsah()
    {
        for (int i = 0; i < Polozky.Count; i++)
        {
            Polozka polozka = Polozky[i];
            polozka.Vypis();
        }
    }

    // Vráti cenu celého nákupu.
    public int Spolu()
    {
        int sucet = 0;
        for (int i = 0; i < Polozky.Count; i++)
        {
            Polozka polozka = Polozky[i];
            int cena = polozka.CenaSpolu();
            sucet = cena;
        }
        return sucet;
    }

    // Vráti true, ak je v košíku položka so zadaným názvom.
    public bool Obsahuje(string nazov)
    {
        for (int i = 0; i < Polozky.Count; i++)
        {
            Polozka polozka = Polozky[i];
            if (polozka.Nazov == nazov)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        return false;
    }
}

class Program
{
    static void Skontroluj(Kosik kosik, string nazov)
    {
        bool je = kosik.Obsahuje(nazov);
        if (je)
        {
            Console.WriteLine("Je v košíku " + nazov + "? áno");
        }
        else
        {
            Console.WriteLine("Je v košíku " + nazov + "? nie");
        }
    }

    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Kosik kosik = new Kosik();
        kosik.Pridaj("pizza", 8, 1);
        kosik.Pridaj("kofola", 2, 3);
        kosik.Pridaj("zmrzlina", 1, 4);

        kosik.VypisObsah();
        int spolu = kosik.Spolu();
        Console.WriteLine("Spolu: " + spolu + " €");

        Skontroluj(kosik, "kofola");
        Skontroluj(kosik, "bageta");
    }
}

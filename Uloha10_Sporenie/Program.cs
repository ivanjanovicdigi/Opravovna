class Program
{
    // Vráti, koľko mesiacov treba sporiť, kým je usporených aspoň toľko eur, koľko stojí vec.
    // Každý mesiac sa usporí suma "mesacne".
    // Ak je "mesacne" 0 alebo menej, nikdy sa nenasporí: vtedy funkcia vráti -1.
    static int PocetMesiacov(int cena, int mesacne)
    {
        int usporene = 0;
        int mesiace = 0;
        while (usporene <= cena)
        {
            mesiace = mesiace + 1;
        }
        return mesiace;
    }

    static void VypisPlan(string vec, int cena, int mesacne)
    {
        int mesiace = PocetMesiacov(cena, mesacne);

        Console.Write(vec + " za " + cena + " €, sporím " + mesacne + " € mesačne: ");
        if (mesiace == -1)
        {
            Console.WriteLine("nikdy to nenasporím");
        }
        else
        {
            Console.WriteLine(mesiace + " mesiacov");
        }
    }

    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        VypisPlan("Slúchadlá", 100, 20);
        VypisPlan("Bicykel", 300, 0);
        VypisPlan("Mobil", 450, 40);
    }
}

class Clen
{
    public string Meno;
    public int Vek;
}

class Kruzok
{
    public string Nazov;
    public List<Clen> Clenovia = new List<Clen>();
    Clen novy = new Clen();

    // Pridá do krúžku nového člena.
    public void Pridaj(string meno, int vek)
    {
        novy.Meno = meno;
        novy.Vek = vek;
        Clenovia.Add(novy);
    }

    public void Vypis()
    {
        Console.WriteLine("Krúžok " + Nazov + ":");
        for (int i = 0; i < Clenovia.Count; i++)
        {
            Clen clen = Clenovia[i];
            Console.WriteLine((i + 1) + ". " + clen.Meno + ", " + clen.Vek + " rokov");
        }
    }

    // Vráti najstaršieho člena krúžku.
    public Clen Najstarsi()
    {
        Clen najstarsi = Clenovia[0];
        for (int i = 1; i < Clenovia.Count; i++)
        {
            Clen clen = Clenovia[i];
            if (clen.Vek > Clenovia[0].Vek)
            {
                najstarsi = clen;
            }
        }
        return najstarsi;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Kruzok kruzok = new Kruzok();
        kruzok.Nazov = "Robotika";
        kruzok.Pridaj("Ema", 16);
        kruzok.Pridaj("Filip", 18);
        kruzok.Pridaj("Nina", 17);

        kruzok.Vypis();

        Clen najstarsi = kruzok.Najstarsi();
        Console.WriteLine("Najstarší: " + najstarsi.Meno + ", " + najstarsi.Vek + " rokov");
    }
}

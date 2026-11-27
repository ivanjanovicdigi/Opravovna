class Zviera
{
    public string Meno;
    public int Hlad = 5;

    // Kŕmenie zníži hlad o 2, ale nikdy nie pod 0.
    void Nakrm()
    {
        Hlad = Hlad - 2;
        if (Hlad < 0)
        {
            Hlad = 0;
        }
    }

    public void VypisStav()
    {
        Console.WriteLine(Meno + " má hlad " + Hlad + ".");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Zviera macka = Zviera();
        macka.Meno = "Micka";
        macka.VypisStav();
        macka.Nakrm();
        macka.VypisStav();

        Zviera pes = new Zviere();
        pes.Meno = "Dunčo";
        pes.Nakrm();
        pes.Nakrm();
        pes.Nakrm();
        pes.VypisStav;
    }
}

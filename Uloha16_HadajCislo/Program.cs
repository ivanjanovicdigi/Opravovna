class Hra
{
    public int TajneCislo;
    public int Pokusy;

    // Vyhodnotí jeden tip a vráti odpoveď:
    //  - tip mimo rozsahu 1 až 100: "Číslo musí byť od 1 do 100." (pokus sa nepočíta),
    //  - tip menší ako tajné číslo: "Viac.",
    //  - tip väčší ako tajné číslo: "Menej.",
    //  - tip rovný tajnému číslu: "Uhádol si!".
    // Každý tip od 1 do 100 zvýši počet pokusov o 1.
    public string Skus(int tip)
    {
        // TODO: dokonči funkciu.
        return "";
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Hra hra = new Hra();
        hra.TajneCislo = 37;

        Console.WriteLine("Myslím si číslo od 1 do 100.");

        bool uhadnute = false;
        // TODO: kým číslo nie je uhádnuté, opakuj:
        //  - vypíš "Tvoj tip: " (Console.Write, bez nového riadku),
        //  - načítaj číslo z konzoly,
        //  - zavolaj funkciu Skus a vypíš jej odpoveď,
        //  - keď je odpoveď "Uhádol si!", cyklus skončí.

        Console.WriteLine("Počet pokusov: " + hra.Pokusy);
    }
}

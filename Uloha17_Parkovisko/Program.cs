class Parkovisko
{
    public int Kapacita;
    // Zoznam ŠPZ áut, ktoré práve stoja na parkovisku.
    public List<string> Auta = new List<string>();

    // Vráti true, ak je auto so zadanou ŠPZ na parkovisku.
    public bool JeNaParkovisku(string spz)
    {
        // TODO: dokonči funkciu.
        return false;
    }

    // Auto prichádza na parkovisko. Podmienky over v tomto poradí:
    //  - ak už na parkovisku je, vypíše "Auto BA123AB už je na parkovisku.",
    //  - ak je parkovisko plné, vypíše "Parkovisko je plné, auto BA123AB nemôže vojsť.",
    //  - inak auto pridá do zoznamu a vypíše "Auto BA123AB zaparkovalo.".
    // Namiesto BA123AB sa vypíše skutočná ŠPZ.
    public void Prichod(string spz)
    {
        // TODO: dokonči funkciu.
    }

    // Auto odchádza z parkoviska:
    //  - ak na parkovisku nie je, vypíše "Auto BA123AB na parkovisku nie je.",
    //  - inak auto odstráni zo zoznamu a vypíše "Auto BA123AB odišlo.".
    public void Odchod(string spz)
    {
        // TODO: dokonči funkciu.
    }

    // Vráti počet voľných miest.
    public int VolneMiesta()
    {
        // TODO: dokonči funkciu.
        return 0;
    }

    public void VypisStav()
    {
        int volne = VolneMiesta();
        Console.WriteLine("Obsadené: " + Auta.Count + " z " + Kapacita + ", voľné: " + volne);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Parkovisko parkovisko = new Parkovisko();
        parkovisko.Kapacita = 2;
        parkovisko.VypisStav();

        parkovisko.Prichod("BA123AB");
        parkovisko.Prichod("KE456CD");
        parkovisko.Prichod("NR789EF");
        parkovisko.Prichod("BA123AB");
        parkovisko.VypisStav();

        parkovisko.Odchod("BA123AB");
        parkovisko.Odchod("ZA111ZZ");
        parkovisko.Prichod("NR789EF");
        parkovisko.VypisStav();
    }
}

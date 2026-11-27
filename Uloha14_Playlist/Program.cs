class Pesnicka
{
    public string Nazov;
    public string Interpret;
    public int DlzkaSekund;

    // Vráti dĺžku pesničky ako text "minúty:sekundy".
    // Príklady: 215 sekúnd -> "3:35", 185 sekúnd -> "3:05", 60 sekúnd -> "1:00".
    public string DlzkaText()
    {
        // TODO: dokonči funkciu.
        return "?:??";
    }

    public void Vypis()
    {
        string dlzka = DlzkaText();
        Console.WriteLine(Interpret + " - " + Nazov + " (" + dlzka + ")");
    }
}

class Playlist
{
    public string Nazov;
    public List<Pesnicka> Pesnicky = new List<Pesnicka>();

    public void Pridaj(string nazov, string interpret, int dlzkaSekund)
    {
        Pesnicka pesnicka = new Pesnicka();
        pesnicka.Nazov = nazov;
        pesnicka.Interpret = interpret;
        pesnicka.DlzkaSekund = dlzkaSekund;
        Pesnicky.Add(pesnicka);
    }

    // Vypíše všetky pesničky. Pred každou je jej poradové číslo, začína sa od 1:
    // 1. Nočná zmena - Svetlá mesta (3:35)
    public void VypisVsetky()
    {
        // TODO: dokonči funkciu.
    }

    // Vráti súčet dĺžok všetkých pesničiek v sekundách.
    public int CelkovaDlzka()
    {
        // TODO: dokonči funkciu.
        return 0;
    }

    // Vypíše iba pesničky zadaného interpreta (bez poradového čísla).
    public void VypisOd(string interpret)
    {
        // TODO: dokonči funkciu.
    }

    // Vráti najdlhšiu pesničku v playliste.
    public Pesnicka Najdlhsia()
    {
        // TODO: dokonči funkciu.
        return null;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Playlist playlist = new Playlist();
        playlist.Nazov = "Na cestu";
        playlist.Pridaj("Svetlá mesta", "Nočná zmena", 215);
        playlist.Pridaj("Ráno pri rieke", "Lúka", 185);
        playlist.Pridaj("Posledný autobus", "Nočná zmena", 248);
        playlist.Pridaj("Dážď", "Kvapka", 172);
        playlist.Pridaj("Leto", "Lúka", 301);

        Console.WriteLine("Playlist: " + playlist.Nazov);
        playlist.VypisVsetky();

        int celkovo = playlist.CelkovaDlzka();
        int minuty = celkovo / 60;
        int sekundy = celkovo % 60;
        Console.WriteLine("Celková dĺžka: " + minuty + " min " + sekundy + " s");

        Console.WriteLine("Pesničky interpreta Nočná zmena:");
        playlist.VypisOd("Nočná zmena");

        Pesnicka najdlhsia = playlist.Najdlhsia();
        Console.WriteLine("Najdlhšia pesnička:");
        najdlhsia.Vypis();
    }
}

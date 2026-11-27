class Potravina
{
    public string Nazov;
    // Koľko dní ešte možno potravinu jesť. Záporné číslo znamená, že je po záruke.
    public int DniDoSpotreby;
}

class Chladnicka
{
    public List<Potravina> Potraviny = new List<Potravina>();

    public void Pridaj(string nazov, int dniDoSpotreby)
    {
        Potravina potravina = new Potravina();
        potravina.Nazov = nazov;
        potravina.DniDoSpotreby = dniDoSpotreby;
        Potraviny.Add(potravina);
    }

    // Vypíše všetky potraviny v chladničke.
    public void VypisObsah()
    {
        for (int i = 1; i < Potraviny.Count; i++)
        {
            Potravina potravina = Potraviny[i];
            Console.WriteLine("- " + potravina.Nazov + " (dni do spotreby: " + potravina.DniDoSpotreby + ")");
        }
    }

    // Vyhodí zo zoznamu všetky potraviny po záruke (DniDoSpotreby je menej ako 0)
    // a vráti, koľko ich vyhodila.
    public int VyhodPoZaruke()
    {
        int vyhodene = 0;
        for (int i = 0; i < Potraviny.Count; i++)
        {
            Potravina potravina = Potraviny[i];
            if (potravina.DniDoSpotreby < 0)
            {
                // RemoveAt(i) odstráni prvok na indexe i.
                // Všetky prvky za ním sa posunú o jedno miesto dopredu.
                Potraviny.RemoveAt(i);
                vyhodene++;
            }
        }
        return vyhodene;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Chladnicka chladnicka = new Chladnicka();
        chladnicka.Pridaj("mlieko", 2);
        chladnicka.Pridaj("jogurt", -1);
        chladnicka.Pridaj("syr", -3);
        chladnicka.Pridaj("šunka", 4);
        chladnicka.Pridaj("vajcia", -2);
        chladnicka.Pridaj("maslo", 10);

        Console.WriteLine("V chladničke:");
        chladnicka.VypisObsah();

        int vyhodene = chladnicka.VyhodPoZaruke();
        Console.WriteLine("Vyhodené potraviny: " + vyhodene);

        Console.WriteLine("Po upratovaní:");
        chladnicka.VypisObsah();
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string film = "Duna";
        int pocetListkov = "3";
        double cenaListka = 7.5;
        bool maStudentskuZlavu = "ano";

        // Študentská zľava je 2 € z celej objednávky.
        int spolu = pocetListkov * cenaListka;
        if (maStudentskuZlavu)
        {
            spolu = spolu - 2;
        }

        Console.WriteLine("Film: " + film);
        Console.WriteLine("Počet lístkov: " + pocetListkov);
        Console.WriteLine("Zaplatíš: " + spolu + " €");
    }
}

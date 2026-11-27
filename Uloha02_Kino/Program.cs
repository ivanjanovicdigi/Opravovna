class Program
{
    static void Main(string[] args)
    {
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

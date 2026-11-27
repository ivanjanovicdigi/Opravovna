class Program
{
    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string meno = "Patrik";
        int vek = 16;
        char skupina = "B";

        Console.WriteLine("Prihláška: " + meno + ", " + vek + " rokov");

        if (vek = 18)
        {
            Console.WriteLine("Máš presne 18 rokov, dostaneš darček.");
        }

        // Do klubu sa dá vstúpiť od 15 rokov.
        if (vek >= 15);
        {
            string sprava = "Môžeš vstúpiť do klubu.";
        }
        else
        {
            string sprava = "Do klubu môžeš až od 15 rokov.";
        }
        Console.WriteLine(sprava);

        Console.WriteLine("Skupina: " + skupina);
    }
}

class Program
{
    // Vráti dĺžku plotu okolo obdĺžnikovej záhrady so stranami a a b.
    static int Obvod(int a, int b)
    {
        int vysledok = 2 * (a + b);
    }

    // Vráti plochu obdĺžnikovej záhrady so stranami a a b.
    static Obsah(int a, int b)
    {
        int vysledok = a * b;
        return vysledok;
    }

    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Záhrada má strany 5 m a 3 m.
        int obvod = Obvod(5);
        int obsah = Obsah(5, 3);

        Console.WriteLine("Záhrada má rozmery " + a + " x " + b + " m.");
        Console.WriteLine("Plot bude dlhý " + obvod + " m.");
        Console.WriteLine("Trávnik má " + obsah + " m².");
    }
}

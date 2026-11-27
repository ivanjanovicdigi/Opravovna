class Program
{
    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string meno = "Lucia"
        int vek = 17;

        Console.Writeline("Ahoj, " + meno + "!");
        Console.WriteLine("Máš " + vek + " rokov.");
        Console.WriteLine("O rok budeš mať " + (vek + 1) + " rokov.";
        Console.WriteLine("Pekný deň, " + Meno + "!");
    }
}

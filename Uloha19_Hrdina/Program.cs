class Hrdina
{
    public string Meno;
    public int Zivoty;
    public int MaxZivoty;

    public void VypisStav()
    {
        Console.WriteLine(Meno + ": " + Zivoty + "/" + MaxZivoty + " životov");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Pravidlá hry: životy nikdy neklesnú pod 0 a nikdy nestúpnu nad maximum.

        Hrdina hrdina = new Hrdina();
        hrdina.Meno = "Aria";
        hrdina.MaxZivoty = 100;
        hrdina.Zivoty = 100;
        hrdina.VypisStav();

        Console.WriteLine("Vlk útočí za 30.");
        hrdina.Zivoty = hrdina.Zivoty - 30;
        if (hrdina.Zivoty < 0)
        {
            hrdina.Zivoty = 0;
        }
        hrdina.VypisStav();

        Console.WriteLine("Elixír lieči za 50.");
        hrdina.Zivoty = hrdina.Zivoty + 50;
        hrdina.VypisStav();

        Console.WriteLine("Drak útočí za 80.");
        hrdina.Zivoty = hrdina.Zivoty - 80;
        if (hrdina.Zivoty < 0)
        {
            hrdina.Zivoty = 0;
        }
        hrdina.VypisStav();

        Console.WriteLine("Trol útočí za 60.");
        hrdina.Zivoty = hrdina.Zivoty - 60;
        hrdina.VypisStav();

        if (hrdina.Zivoty == 0)
        {
            Console.WriteLine(hrdina.Meno + " padla.");
        }
    }
}

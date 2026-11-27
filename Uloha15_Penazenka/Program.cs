class Penazenka
{
    public string Majitel;
    public int Zostatok;

    public void Vloz(int suma)
    {
        Zostatok = Zostatok + suma;
        Console.WriteLine("Vložené: " + suma + " €");
    }

    // Vyberie peniaze, iba ak ich je v peňaženke dosť.
    // Ak je dosť: zníži zostatok a vypíše "Vybraté: 30 €" (so skutočnou sumou).
    // Ak nie je dosť: vypíše "Nedostatok peňazí." a zostatok sa nezmení.
    public void Vyber(int suma)
    {
        // TODO: dokonči funkciu.
    }

    public void VypisZostatok()
    {
        Console.WriteLine("Zostatok: " + Zostatok + " €");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Penazenka penazenka = new Penazenka();
        penazenka.Majitel = "Tomáš";
        penazenka.Zostatok = 20;

        Console.WriteLine("Peňaženka: " + penazenka.Majitel);
        Console.WriteLine("Príkazy: vklad, vyber, stav, koniec");

        bool bezi = true;
        while (bezi)
        {
            Console.Write("Zadaj príkaz: ");
            string prikaz = Console.ReadLine();

            if (prikaz == "vklad")
            {
                Console.Write("Zadaj sumu: ");
                string text = Console.ReadLine();
                int suma = int.Parse(text);
                penazenka.Vloz(suma);
            }
            else if (prikaz == "stav")
            {
                penazenka.VypisZostatok();
            }
            // TODO: príkaz "vyber" vypýta sumu rovnako ako "vklad" a zavolá funkciu Vyber.
            // TODO: príkaz "koniec" vypíše "Koniec programu." a cyklus skončí.
            else
            {
                Console.WriteLine("Neznámy príkaz.");
            }
        }
    }
}

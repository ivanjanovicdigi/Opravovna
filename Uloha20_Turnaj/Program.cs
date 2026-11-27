class Program
{
    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Tri zoznamy: na rovnakom indexe je vždy ten istý tím.
        List<string> nazvy = new List<string>();
        List<int> body = new List<int>();
        List<int> goly = new List<int>();

        nazvy.Add("Draci");
        body.Add(0);
        goly.Add(0);
        nazvy.Add("Sokoly");
        body.Add(0);
        goly.Add(0);
        nazvy.Add("Vlci");
        body.Add(0);
        goly.Add(0);

        string domaci;
        string hostia;
        int golyDomaci;
        int golyHostia;
        int d;
        int h;

        // Zápas 1
        domaci = "Draci";
        hostia = "Sokoly";
        golyDomaci = 3;
        golyHostia = 1;
        Console.WriteLine("Zápas: " + domaci + " " + golyDomaci + ":" + golyHostia + " " + hostia);
        d = -1;
        h = -1;
        for (int i = 0; i < nazvy.Count; i++)
        {
            if (nazvy[i] == domaci)
            {
                d = i;
            }
            if (nazvy[i] == hostia)
            {
                h = i;
            }
        }
        goly[d] = goly[d] + golyDomaci;
        goly[h] = goly[h] + golyHostia;
        if (golyDomaci > golyHostia)
        {
            body[d] = body[d] + 3;
        }
        else if (golyDomaci < golyHostia)
        {
            body[h] = body[h] + 3;
        }
        else
        {
            body[d] = body[d] + 1;
            body[h] = body[h] + 1;
        }

        // Zápas 2
        domaci = "Sokoly";
        hostia = "Vlci";
        golyDomaci = 2;
        golyHostia = 2;
        Console.WriteLine("Zápas: " + domaci + " " + golyDomaci + ":" + golyHostia + " " + hostia);
        d = -1;
        h = -1;
        for (int i = 0; i < nazvy.Count; i++)
        {
            if (nazvy[i] == domaci)
            {
                d = i;
            }
            if (nazvy[i] == hostia)
            {
                h = i;
            }
        }
        goly[d] = goly[d] + golyDomaci;
        goly[h] = goly[h] + golyHostia;
        if (golyDomaci > golyHostia)
        {
            body[d] = body[d] + 3;
        }
        else if (golyDomaci < golyHostia)
        {
            body[h] = body[h] + 3;
        }
        else
        {
            body[d] = body[d] + 1;
            body[h] = body[h] + 1;
        }

        // Zápas 3
        domaci = "Vlci";
        hostia = "Draci";
        golyDomaci = 0;
        golyHostia = 1;
        Console.WriteLine("Zápas: " + domaci + " " + golyDomaci + ":" + golyHostia + " " + hostia);
        d = -1;
        h = -1;
        for (int i = 0; i < nazvy.Count; i++)
        {
            if (nazvy[i] == domaci)
            {
                d = i;
            }
            if (nazvy[i] == hostia)
            {
                h = i;
            }
        }
        goly[d] = goly[d] + golyDomaci;
        goly[h] = goly[h] + golyHostia;
        if (golyDomaci > golyHostia)
        {
            body[d] = body[d] + 3;
        }
        else if (golyDomaci < golyHostia)
        {
            body[h] = body[h] + 3;
        }
        else
        {
            body[d] = body[d] + 1;
            body[h] = body[h] + 1;
        }

        // Tabuľka
        Console.WriteLine("Tabuľka:");
        for (int i = 0; i < nazvy.Count; i++)
        {
            Console.WriteLine(nazvy[i] + " - body: " + body[i] + ", góly: " + goly[i]);
        }

        // Víťaz je tím s najviac bodmi.
        int najlepsi = 0;
        for (int i = 1; i < nazvy.Count; i++)
        {
            if (body[i] > body[najlepsi])
            {
                najlepsi = i;
            }
        }
        Console.WriteLine("Víťaz: " + nazvy[najlepsi]);
    }
}

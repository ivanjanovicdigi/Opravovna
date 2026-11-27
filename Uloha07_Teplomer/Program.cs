class Program
{
    // Vráti najvyššiu teplotu v týždni.
    static int Najvyssia(int[] teploty)
    {
        int max = 0;
        for (int i = 0; i < teploty.Length; i++)
        {
            if (teploty[i] > max)
            {
                max = teploty[i];
            }
        }
        return max;
    }

    // Vráti najnižšiu teplotu v týždni.
    static int Najnizsia(int[] teploty)
    {
        int min = teploty[0];
        for (int i = 1; i < teploty.Length; i++)
        {
            if (teploty[i] > min)
            {
                min = teploty[i];
            }
        }
        return min;
    }

    // Vráti počet dní, keď bola teplota pod nulou.
    static int PocetDniPodNulou(int[] teploty)
    {
        int pocet = 0;
        for (int i = 0; i < teploty.Length; i++)
        {
            if (teploty[i] < 0)
            {
                pocet++;
            }
        }
        return pocet;
    }

    static void VypisTyzden(string nazov, int[] teploty)
    {
        Console.Write(nazov + ":");
        for (int i = 0; i < teploty.Length; i++)
        {
            Console.Write(" " + teploty[i]);
        }
        Console.WriteLine();

        int najvyssia = Najvyssia(teploty);
        int najnizsia = Najnizsia(teploty);
        int podNulou = PocetDniPodNulou(teploty);

        Console.WriteLine("Najvyššia: " + najvyssia + " °C");
        Console.WriteLine("Najnižšia: " + najnizsia + " °C");
        Console.WriteLine("Dni pod nulou: " + podNulou);
    }

    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        int[] januar = { -3, -7, -1, -5, -9, -2, -4 };
        int[] april = { 4, 9, -2, 12, 15, 7, 10 };

        VypisTyzden("Týždeň v januári", januar);
        VypisTyzden("Týždeň v apríli", april);
    }
}

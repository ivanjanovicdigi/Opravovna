class Program
{
    // Silné heslo má:
    //  - aspoň 8 znakov,
    //  - aspoň jednu číslicu,
    //  - aspoň jedno veľké písmeno.
    // Ak platí všetko, funkcia vráti true. Inak vráti false.
    static bool JeSilne(string heslo)
    {
        bool maDlzku = heslo.Length > 8;

        bool maCislicu = false;
        for (int i = 0; i < heslo.Length; i++)
        {
            // char.IsDigit vráti true, ak je znak číslica 0 až 9.
            if (char.IsDigit(heslo[i]))
            {
                maCislicu = true;
            }
            else
            {
                maCislicu = false;
            }
        }

        bool maVelkePismeno = false;
        for (int i = 0; i < heslo.Length; i++)
        {
            // char.IsUpper vráti true, ak je znak veľké písmeno.
            if (char.IsUpper(heslo[i]))
            {
                maVelkePismeno = true;
            }
        }

        return maDlzku || maCislicu && maVelkePismeno;
    }

    static void Over(string heslo)
    {
        bool silne = JeSilne(heslo);
        if (silne)
        {
            Console.WriteLine(heslo + " -> silné");
        }
        else
        {
            Console.WriteLine(heslo + " -> slabé");
        }
    }

    static void Main(string[] args)
    {
        // Nastaví kódovanie výstupu na UTF-8. Bez neho konzola nevypíše správne
        // slovenské znaky ako á, č, š, ž, ť, ý.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Over("macka");
        Over("mackamacka");
        Over("Macka12");
        Over("kocur2024");
        Over("Pes12345");
        Over("Lev2024ab");
    }
}

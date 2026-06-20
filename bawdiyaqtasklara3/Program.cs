using System;

class Program
{
    static void Main()
    {
        string[] suallar = new string[10]
        {
            "Azerbaycanin paytaxti haradir?",
            "Azerbaycan pul vahidi nece adlanir?",
            "Xezer denizi hansi qitelerin arasindadir?",
            "Azerbaycanin bayraginda nece reng var? ",
            "Goygol hansi daghliq sistemde yerlesir? ",
            "Azerbaycanin resmi dovlet dili hansidir?",
            "Azerin masini hansi oktanli yanacaqdan istifade edir?",
            "Naxcivan hansi statusa malikdir?",
            "Azerbaycanin en uzun cayi hansidir?",
            "Heydar Eliyevin hakimiyyet illeri - ?"
        };

        string[][] cavablar = new string[10][]
        {
            new string[] {"Baku", "Ganja", "Shaki"},
            new string[] {"Manat", "Tenge", "Som"},
            new string[] {"Avropa-Asiya", "Afrika-Asiya", "Avropa-Amerika"},
            new string[] {"3", "2", "4"},
            new string[] {"Qafqaz", "Alp", "Ural"},
            new string[] {"Azerbaycan dili", "Rus dili", "Fars dili"},
            new string[] {"Dizel", "92", "95"},
            new string[] {"Muxtar respublika", "Vilayet", "Ozellesmis bolge"},
            new string[] {"Kur", "Araz", "Tertercay"},
            new string[] {"1993-2003", "1991-1993", "2003-2013"}
        };

        int[] duzgunIndex = new int[10] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        Random rnd = new Random(); /*arasdirildi!*/
        int xal = 0;

        for (int i = 0; i < 10; i++)
        {
            string[] variantlar = new string[3];
            for (int j = 0; j < 3; j++)
            {
                variantlar[j] = cavablar[i][j];
            }

            string duzgunCavab = variantlar[duzgunIndex[i]];

            for (int j = variantlar.Length - 1; j > 0; j--)
            {
                int k = rnd.Next(j + 1);
                string temp = variantlar[j];
                variantlar[j] = variantlar[k];
                variantlar[k] = temp;
            }
            int yeniDuzgunIndex = 0;
            for (int j = 0; j < 3; j++)
            {
                if (variantlar[j] == duzgunCavab)
                {
                    yeniDuzgunIndex = j;
                }
            }
            Console.WriteLine((i + 1) + ". " + suallar[i]);
            char herf = 'A';
            for (int j = 0; j < variantlar.Length; j++)
            {
                Console.WriteLine(herf + ") " + variantlar[j]);
                herf++;
            }


            Console.Write("Cavabin: ");
            string giris = Console.ReadLine().ToUpper();
            int secim = giris[0] - 'A';

            if (secim == yeniDuzgunIndex)
            {
                Console.WriteLine("Duzgun!\n");
                xal++;
            }
            else
            {
                Console.WriteLine("Sehv! Duzgun cavab: " + duzgunCavab + "\n");
            }
        }

        Console.WriteLine("Oyun bitdi Xaliniz: " +xal + "/10");
    }
}
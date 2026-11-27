
// C# til at lave te
// Run det for at få guiden
class Tebrygning{

    static void Main(string[] args)
    {
        Start();
        //CheckKettle();
        //CheckCup();
        //Trækketid();
        //Mælk();
        //Sukker();
        //Færdig();

    }

    static void Start()
    {
         Console.WriteLine("Start, klar til at lave te? (y/n)");
        string response = Console.ReadLine();

        if (response.ToLower() == "y" || response.ToLower() == "yes")
        {
            Console.WriteLine("Tilføj 250ml vand til elkedlen");
            Console.WriteLine("------------------------------");
            CheckKettle();
        }
        else
        {
            Console.WriteLine("WOMP WOMP Skill issue!");
           
        }

    }

    static void CheckKettle()
    {
        Console.WriteLine("Er elkedlen tændt? (y/n)");
        string elkedlen = Console.ReadLine();

        if (elkedlen.ToLower() == "y")
        {
            CheckCup();
        }
        else
        {
            Console.WriteLine("Husk at tænde elkedlen");
            Console.WriteLine("-------------------");
            Console.WriteLine("Tænd elkedlen (y/n)");

            string turnOnKettle = Console.ReadLine();

            if (turnOnKettle.ToLower() == "y")
            {
                Console.WriteLine("Så er den tændt");
                CheckCup();
            }
            else
            {
                Console.WriteLine("Ok, vi laver ikke te.");
                return;
            }
        }
    }

    static void CheckCup()
    {
        Console.WriteLine("----------");
        Console.WriteLine("Tag en kop");
        Console.WriteLine("Er den ren kop (y/n)");
        string cup = Console.ReadLine();

        if (cup.ToLower() == "y")
        {
            Console.WriteLine("Så vi klar til at lave te");
            Console.WriteLine("Hæld vanden op i Koppen");
            Console.WriteLine("Læg teposen i koppen");
            Trækketid();

        }
        else
        {
            Console.WriteLine("Tag en anden kop");
            CheckCup();
        }
    }

    static void Trækketid()
    {
        Console.WriteLine("-------------------------------------------------------------");
        Console.WriteLine("Hvordan ville du have din te? (1) Mild, (2) Mellem, (3) Stærk");
        string strength = Console.ReadLine();

        int traekketidMinutter = 0;
        int millisekunderPrMinut = 60000;


        if (strength.ToLower() == "1")
        {
            traekketidMinutter = 1;
        }
        else if (strength.ToLower() == "2")
        {
            traekketidMinutter = 3;
           
        }
        else if (strength.ToLower() == "3")
        {
             traekketidMinutter = 5;
        }
        else
        {
            Console.WriteLine("Ugyldigt valg. Prøv igen.");
            Trækketid();
        }

        Console.WriteLine($"Trækketid: {traekketidMinutter} minutter");
       

        System.Threading.Thread.Sleep(
        traekketidMinutter * millisekunderPrMinut);
        Mælk();
    }

    static void Mælk()
    {
        Console.WriteLine("--------------");
        Console.WriteLine("Tag teposen ud");
        Console.WriteLine("Skal der mælk i (y/n)");
        string mælk = Console.ReadLine();
    
            if(mælk.ToLower() == "y")
            {
                Console.WriteLine("Tilsæt 20 ml Mælk");
                Console.WriteLine("Rør rundt");
                Sukker();
            }
            else
            {
                Sukker();
            }
        
    }
    
    static void Sukker()
    {
       Console.WriteLine("---------------------------");
       Console.WriteLine("Skal du have sukker i (y/n)");
        string strength = Console.ReadLine();

        if(strength.ToLower() == "y")
        {
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine("Hvor mange sukkerknalder vil du have? (1, 2, 3)");

            string sukkerknalder = Console.ReadLine();
            if (sukkerknalder.ToLower() == "1")
            {
                Console.WriteLine("Tilsæt 1 sukkerknald");
            }
            else if (sukkerknalder.ToLower() == "2")
            {
                Console.WriteLine("Tilsæt 2 sukkerknalder");
            
            }
            else if (sukkerknalder.ToLower() == "3")
            {
                Console.WriteLine("Tilsæt 3 sukkerknalder"); 
            }
        }
        else
        {
            Console.WriteLine("Så er din te klar");
        }

        Console.WriteLine("Så er din te klar");
    }
}
 //Så du færdig
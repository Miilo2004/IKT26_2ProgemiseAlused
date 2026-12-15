namespace Töö_Geomeetrilised_kujundid
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Geomeetrilised kujundid");

            Console.WriteLine("vali üks kujund: Püramiid, Ristkülik, Ruut, Trapets");

            string vastus = Console.ReadLine();
            if (vastus == "Püramiid")
            {
                Püramiid();
            }
            if (vastus == "Ristkülik")
            {
                Ristkülik();
            }
            if (vastus == "Ruut")
            {
                Ruut();
            }
            if (vastus == "Trapets")
            {
                Trapets();
            }
            else
            {
                Console.WriteLine("Vigane sisend, palun valige uuesti");
            }

        }
        static void Püramiid()
        {
            Console.WriteLine("Sisesta püramiidi kõrgus: ");

            int i, j, n;
            n = Convert.ToInt32(Console.ReadLine());

            for (i = 0; i <= n; i++)
            {
                for (j = 1; j <= n - i; j++)
                {
                    Console.Write(" ");
                }
                for (j = 1; j <= 2 * i - 1; j++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");

            }

        }
        static void Ristkülik()
        {
            Console.WriteLine("Sisesta ristküliku kahe külje mõõdud");
            Console.WriteLine("kõrgus:");
            double kõrgus = double.Parse(Console.ReadLine());
            Console.WriteLine("Laius: ");
            double laius = double.Parse(Console.ReadLine());
            for (int row = 1; row <= laius; row++)
            {
                for (int column = 1; column <= kõrgus; column++)
                {
                    string mark;
                    if (row == column || row + column <= +1)
                    {
                        mark = "*";

                    }
                    else
                    {
                        mark = "*";
                    }
                    Console.Write(mark);
                }
                Console.WriteLine();
            }
        }
        static void Ruut()
            {
            Console.WriteLine("Seda ma välja ei mõelnud:(");


            }    

            static void Trapets()
            {
            Console.WriteLine("Trapetsi Pindala ja ümbermõõt");
            Console.WriteLine("Sisesta alus1 väärtus: ");
            int alus1 =Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Sisesta alus2 väärtus: ");
            int alus2 =Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("sisesta kõrguse väärtus");
            int kõrgus = Convert.ToInt32(Console.ReadLine());

            int pindala = alus1 + alus2 * kõrgus / 2;
            Console.WriteLine("Pindala on: " + pindala);

            Console.WriteLine("Ümbermõõt");
            Console.WriteLine("Sisesta külje pikkused");
            Console.WriteLine("külg a");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Sisesta külg b");
            int b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Sisest külg c");
            int c = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Sisesta külg d");
            int d = Convert.ToInt32(Console.ReadLine());
            int ümbermõõt = a + b + c + d;
            Console.WriteLine("Ümbermõõt on: "+ ümbermõõt);

            }
        
    }
}
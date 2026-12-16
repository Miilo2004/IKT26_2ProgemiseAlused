using System.Diagnostics.CodeAnalysis;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Cryptography.X509Certificates;

namespace MethodCallWithParam
{
    internal class Program
    {
        static void Main()
        {
            
            Console.WriteLine("Vali teema");
            Console.WriteLine("1. Nimi ja vanus");
            Console.WriteLine("2. Liitmine");
            //Intro meetod tuleb esile kutsuda
            Program pro = new();

            string valik = Console.ReadLine();

            if (valik == "1")
            {
            Console.WriteLine(pro.Intro("Andri", 22));
            Console.WriteLine(pro.Intro("Carolin", 24));
            Console.WriteLine(pro.Intro("Sass", 25));
            }
            else if (valik == "2")
            {
                Console.WriteLine("Sisesta kaks numbrit ja vajuta enter");
                int num1 = int.Parse(Console.ReadLine());
                Console.WriteLine("Vajuta uuesti");
                int num2 = int.Parse(Console.ReadLine());

                int sum = pro.Adding(num1, num2);
                Console.WriteLine("kahe numbri liitmisel said: "+sum);
            }
            else
            {
                Console.WriteLine("ERROR!");
            }

            pro.Intro("Andri", 22);
            pro.Intro("Carolin", 24);
            pro.Intro("Sass", 25);

            

            //kasutada if-i ja else-i, et kutsuda esile teine meetod, mis teeb liitmist
            //meetodi nimi on Adding
            
        }
        //tuleb kirjutada meetod nimega Intro, milles on name ja age muutujad
        public string Intro(string name, int age)
        {
            return $"Minu nimi on {name} ja vanus on {age}";
        }

        public int Adding(int arv1, int arv2)
        {
            return arv1 + arv2;
        }
    }
}

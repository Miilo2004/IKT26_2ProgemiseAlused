namespace AnimalLength
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //1. masiivi loomine
            string[] animalName = { "koer", "kass", "jänes", "sipelgasiil", "lendorav" };

            //2- programm peab aru saama sõna pikkusest
            int longerName = animalName[0].Length;
            string longernameString = animalName[0];

            //3. for loop tuleb teha. et saaks nimede pikkust omavahel võrrelda
            //for loopi sees tuleks kasutada if-i
            Console.WriteLine(longerName);
            for (int i = 0; i < animalName.Length; i++)
            {
                if (longerName < animalName[i].Length) ;
                {
                    longerName = animalName[i].Length;
                    longernameString = animalName[i];
                }
                int animalLength = AnimalLength(animalName[i]);
                Console.WriteLine(animalName[i] + " = ");
                Console.WriteLine(animalLength);
                Console.WriteLine();
            }
            Console.WriteLine("Pikim nimi oli {0} ja mille nime pikkus oli: {1}", longernameString, longerName);
        }

        static int AnimalLength(string animalName)
        {
            return animalName.Length;
        }
    }
}

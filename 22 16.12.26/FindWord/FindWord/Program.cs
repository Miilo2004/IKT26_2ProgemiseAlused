using System.Text;
using System.Text.RegularExpressions;

namespace FindWord
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisesta otsitav sõna: ");
            Console.WriteLine("kasuta formaati s--a, "+ 
                "Kus - tähistab tundmatut tähte");

            string valik = Console.ReadLine();
            //K välja kutsutav meetodis on parameeter, siis
            //tuleb välja kutsumise kohas lisada ka parameeter sulgudesse
            WordFinder(valik);
        }

        private static void WordFinder(string valik)
        {
            Regex regularExp = new Regex(@"\b" + valik.Replace("-", "\\w"),
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

            try
            {
                using(StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/lemmad.txt", Encoding.Default))
                {
                    int lineNumber = 0;
                    
                    while (sr.EndOfStream == false)
                    {
                        string line = sr.ReadLine();

                        if (line.Length==valik.Length)
                        {
                            MatchCollection matchCollection = regularExp.Matches(line);

                            if (matchCollection.Count >0)
                            {
                                lineNumber++;
                                Console.WriteLine(lineNumber+ " "+ line);
                            }
                        }
                    }
                    sr.Close();
                    
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("ei ole olemas sellise pikkusega sõna");
                Console.WriteLine(e.Message);
                throw;
            }
        }
    }
}

using System.Runtime.CompilerServices;

namespace FileWordReader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Luuletus");

            //kutsume meetodi nimega FileWordreadeer välja
            FileWordReader();    

        }

        static void FileWordReader()
        {
            string line;

            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/luuletus.txt"))
                {
                    int cnt = 0;
                    while(sr.EndOfStream == false)
                    {
                        line = sr.ReadLine();
                        ++cnt;
                        //tahan näga iga rea taga tähemärkide arvu
                        
                        Console.WriteLine(cnt + " " + line + " " + line.Length);
                        
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Faili ei saa lugeda");
                //Console.WriteLine(e.Message);
                throw;
            }
        }
    }
}

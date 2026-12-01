namespace RectangleFor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisesta ristkülku kahe külje mõõdud");
            Console.WriteLine("Pikkus:");
            double pikkus = double.Parse(Console.ReadLine());
            Console.WriteLine("Laius: ");
            double laius = double.Parse(Console.ReadLine());
            for (int row = 1; row <= laius; row++)
            {
                for (int column = 1; column <= pikkus; column++)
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
    }
}

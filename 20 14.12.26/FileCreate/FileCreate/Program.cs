namespace FileCreate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kirjutab faili läbi konsooli");

            //see on asukot, kuhu fail salvestatakse
            string filePath = "C:/Users/opilane/Desktop/Uus Tekstidokument.txt";
            //siin on tekst, mis kirjutatakse faili
            string input = Console.ReadLine();

            //meetod, mis salvestab faili koos tekstiga
            File.WriteAllText(filePath, input);
        }
    }
}

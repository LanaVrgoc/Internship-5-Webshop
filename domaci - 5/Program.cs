namespace dump_domaci_5
{
    internal class Program
    {
        static List<Product> products = new List<Product>();
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\nIZBORNIK APLIKACIJE\n\n1 - Proizvodi\n2 - Narudzbe\n3 - Izlaz iz programa\n");
                int choice = ReadIntegerNumber("Odaberite");

                switch (choice)
                {
                    case 1:
                        ShowProductMenu(products);
                        break;
                    case 2:
                        Console.WriteLine("Narudzbe");
                        break;
                    case 3:
                        Console.WriteLine("Izlaz");
                        return;
                    default:
                        Console.WriteLine("Krivi unos");
                        break;
                }
            }
        }

        static string ReadText(string message)
        {
            Console.Write(message + ": ");
            return (Console.ReadLine() ?? "").Trim();
        }
        static int ReadIntegerNumber(string message)
        {
            int number;
            while (!int.TryParse(ReadText(message), out number))
            {
                Console.WriteLine("Morate upisati broj.");
            }
            return number;
        }

        static void ShowProductMenu(List<Product> products)
        {
            while (true)
            {
                Console.WriteLine("\nPROIZVODI\n1 - Prikaz svih proizvoda\n2 - Dodavanje proizvoda\n3 - Pretrazivanje proizvoda\n4 - Povratak na prethodni izbornik");
                int choice = ReadIntegerNumber("Odaberite");

                switch (choice)
                {
                    case 1:
                        //prikaz
                        break;
                    case 2:
                        //dodavanje
                        break;
                    case 3:
                        //pretrazivanje
                        break;
                    case 4:
                        return;
                    default:
                        Console.WriteLine("Krivi unos");
                        break;
                }
            }
        }
    }
}

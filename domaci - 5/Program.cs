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
        static double ReadDoubleNumber(string message)
        {
            double number;
            while (!double.TryParse(ReadText(message), out number))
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
                        PrintProducts(products);
                        break;
                    case 2:
                        AddProduct(products);
                        break;
                    case 3:
                        //FindProduct(products);
                        break;
                    case 4:
                        return;
                    default:
                        Console.WriteLine("Krivi unos");
                        break;
                }
            }
        }
        static void PrintProducts(List<Product> products)
        {
            foreach (var product in products)
            {
                product.Print();
            }
        }
        static void AddProduct(List<Product> products)
        {
            Console.WriteLine("Unesite novi prozvod\n");
            string name = ReadText("Naziv");
            Category categoryName = InputCategory("Kategorija(1 - Elektronika, 2 - Periferija, 3 - Software, 4 - Ostalo)");
            double price = ReadDoubleNumber("Cijena");
            int available = ReadIntegerNumber("Na stanju");

            while (price <= 0)
                price = ReadDoubleNumber("Cijena mora biti veća od 0. Cijena");
            while (available < 0)
                available = ReadIntegerNumber("Količina ne može biti negativna. Na stanju");

            Product NewProduct = new Product(name, categoryName, price, available);

            products.Add(NewProduct);
        }
        static Category InputCategory(string message)
        {
            int choiceCategory = ReadIntegerNumber(message);
            while (choiceCategory > 4 || choiceCategory < 0)
            {
                Console.WriteLine("Krivi unos");
                choiceCategory = ReadIntegerNumber(message);
            }
            return (Category)(choiceCategory - 1);
        }
    }
}

using static dump_domaci_5.Input;

namespace dump_domaci_5
{
    static class ProductMenu
    {
        public static void ShowProductMenu(List<Product> products)
        {
            Console.Clear();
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
                        FindProduct(products);
                        break;
                    case 4:
                        return;
                    default:
                        Console.WriteLine("Krivi unos");
                        break;
                }
            }
        }
        public static void PrintProducts(List<Product> products)
        {
            foreach (var product in products)
            {
                product.Print();
            }
        }
        public static void AddProduct(List<Product> products)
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

            if (Confirm("Jeste li sigutni da želite dodati korisnika?"))
            {
                Product NewProduct = new Product(name, categoryName, price, available);
                products.Add(NewProduct);
                Console.WriteLine("Korisnik je dodan");
            }
            else
            {
                Console.WriteLine("Korisnik nije dodan");
            }
        }
        public static void FindProduct(List<Product> products)
        {
            Console.WriteLine("1 - Pretraživanje po id-ju\n2 - Pretraživanje po nazivu\n3 - Pretraživanje po kategoriji");
            int choice = ReadIntegerNumber("Odaberite");
            switch (choice)
            {
                case 1:
                    FindById(products);
                    break;
                case 2:
                    FindByName(products);
                    break;
                case 3:
                    FindByCategory(products);
                    break;
                default:
                    Console.WriteLine("Krivi unos");
                    break;
            }
        }
        public static void FindById(List<Product> products)
        {
            int id = ReadIntegerNumber("Unesite id");
            bool check = false;
            foreach (var product in products)
            {
                if (product.Id == id)
                {
                    product.Print();
                    check = true;
                }
            }
            if (!check)
                Console.WriteLine("Nije nadeno!");
        }
        public static void FindByName(List<Product> products)
        {
            string name = ReadText("Unesite naziv");
            bool check = false;
            foreach (var product in products)
            {
                if (product.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                {
                    product.Print();
                    check = true;
                }
            }
            if (!check)
                Console.WriteLine("Nije nadeno!");
        }
        public static void FindByCategory(List<Product> products)
        {
            Category category = InputCategory("Unesite kategoriju(1 - Elektronika, 2 - Periferija, 3 - Software, 4 - Ostalo)");
            bool check = false;
            foreach (var product in products)
            {
                if (product.CategoryName == category)
                {
                    product.Print();
                    check = true;
                }
            }
            if (!check)
                Console.WriteLine("Nije nadeno!");
        }
    }
}

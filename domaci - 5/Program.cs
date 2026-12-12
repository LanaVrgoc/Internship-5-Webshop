namespace dump_domaci_5
{
    internal class Program
    {
        static List<Product> products = new List<Product>();
        static List<Customer> customers = new List<Customer>();
        static List<Order> orders = new List<Order>();
        static void Main()
        {
            customers.Add(new Customer("Ana", "Anić"));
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
                        ShowOrderMenu(orders, customers, products);
                        break;
                    case 3:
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
        static void FindProduct(List<Product> products)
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
        static void FindById(List<Product> products)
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
        static void FindByName(List<Product> products)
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
        static void FindByCategory(List<Product> products)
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



        static void ShowOrderMenu(List<Order> orders, List<Customer> customers, List<Product> products)
        {
            while (true)
            {
                Console.WriteLine("\nNARUDŽBE\n1 - Prikaz svih narudžbi\n2 - Dodavanje narudžbi\n3 - Promjena statusa narudžbe\n4 - Povratak na prethodni izbornik");
                int choice = ReadIntegerNumber("Odaberite");

                switch (choice)
                {
                    case 1:
                        PrintOrders(orders);
                        break;
                    case 2:
                        AddOrder(orders, customers, products);
                        break;
                    case 3:
                        //ChangeStatus(orders);
                        break;
                    case 4:
                        return;
                    default:
                        Console.WriteLine("Krivi unos");
                        break;
                }
            }
        }
        static void PrintOrders(List<Order> orders)
        {
            foreach (var order in orders)
            {
                order.Print();
            }
        }
        static void AddOrder(List<Order> orders, List<Customer> customers, List<Product> products)
        {
            Console.WriteLine("Unesite novu narudžbu\n");

            Console.WriteLine("Korisnici: ");
            PrintCustomers(customers);
            Customer found = FindCustomerById(customers);
            if (found == null)
            {
                Console.WriteLine("Nije nađeno");
                return;
            }

            Console.WriteLine("Proizvodi: ");
            PrintProducts(products);
            var items = new Dictionary<Product, int>();

            while (true)
            {
                Product newProduct = FindProductById(products);
                if (newProduct == null)
                    break;

                int quantity = ReadIntegerNumber("Unesite količinu");
                if (quantity <= 0 || quantity > newProduct.Available)
                {
                    Console.WriteLine($"Kriva količina. Dostupno: {newProduct.Available}");
                    continue;
                }
                items.Add(newProduct, quantity);
            }
            var newOrder = new Order(found, items);
            orders.Add(newOrder);
        }
        static void PrintCustomers(List<Customer> customers)
        {
            foreach (var customer in customers)
            {
                customer.Print();
            }
        }
        static Customer FindCustomerById(List<Customer> customers)
        {
            int idCustomer = ReadIntegerNumber("Unesite id korisnika");
            foreach (var customer in customers)
            {
                if (customer.Id == idCustomer)
                {
                    return customer;
                }
            }
            return null;
        }
        static Product FindProductById(List<Product> products)
        {
            int idProduct = ReadIntegerNumber("Unesite id proizvoda");
            if (idProduct == 0)
                return null;
            foreach (var product in products)
            {
                if (product.Id == idProduct)
                {
                    return product;
                }
            }
            return null;
        }
    }
}

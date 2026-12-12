namespace dump_domaci_5
{
    internal class Program
    {
        static List<Product> products = new List<Product>();
        static List<Customer> customers = new List<Customer>();
        static List<Order> orders = new List<Order>();
        static void Main()
        {
            AddData(products, customers, orders);
            while (true)
            {
                Console.Clear();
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
        static void AddData(List<Product> products, List<Customer> customers, List<Order> orders)
        {
            products.Add(new Product("Tipkovnica", Category.Periferija, 23.50, 12));
            products.Add(new Product("Miš", Category.Periferija, 14.99, 30));
            products.Add(new Product("Monitor", Category.Elektronika, 179.90, 8));
            products.Add(new Product("Prijenosno računalo", Category.Elektronika, 749.00, 5));
            products.Add(new Product("Slušalice", Category.Periferija, 39.95, 17));
            products.Add(new Product("Web kamera", Category.Periferija, 45.00, 0));
            products.Add(new Product("Antivirusni program", Category.Software, 29.99, 100));
            products.Add(new Product("Uredski paket", Category.Software, 99.00, 50));
            products.Add(new Product("USB kabel", Category.Ostalo, 5.49, 75));
            products.Add(new Product("Podloga za miša", Category.Ostalo, 7.90, 22));

            customers.Add(new Customer("Ana", "Anić"));
            customers.Add(new Customer("Ivan", "Ivić"));
            customers.Add(new Customer("Petra", "Petrić"));
            customers.Add(new Customer("Marko", "Marković"));
            customers.Add(new Customer("Luka", "Horvat"));

            orders.Add(new Order(customers[0], new Dictionary<Product, int>
            {
                { products[1], 2 },
                { products[2], 1 }
            }));

            orders.Add(new Order(customers[1], new Dictionary<Product, int>
            {
                { products[0], 1 },
                { products[9], 1 }
            }));

            orders.Add(new Order(customers[2], new Dictionary<Product, int>
            {
                { products[3], 1 },
                { products[1], 1 },
                { products[7], 1 }
            }));

            orders.Add(new Order(customers[3], new Dictionary<Product, int>
            {
                { products[4], 2 }
            }));

            orders.Add(new Order(customers[4], new Dictionary<Product, int>
            {
                { products[6], 3 },
                { products[8], 5 }
            }));
        }
        static bool Confirm(string question)
        {
            while (true)
            {
                string answer = ReadText(question + " (y/n)");
                if (answer.ToLower() == "y")
                    return true;
                else if (answer.ToLower() == "n")
                    return false;
                else
                    return false;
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
            Console.Clear();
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
                        ChangeStatus(orders);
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
        static void ChangeStatus(List<Order> orders)
        {
            Console.WriteLine("Promjena statusa\nNarudžbe:");
            PrintOrders(orders);
            Order found = FindOrderById(orders);
            if (found == null)
            {
                Console.WriteLine("Narudžba nije nađena!");
                return;
            }

            if (found.Status == OrderStatus.Otkazano)
            {
                Console.WriteLine("Otkazana narudžba ne može se mijenjati.");
                return;
            }

            int choiceStatus = ReadIntegerNumber("Novi status (1 - U obradi, 2 - Poslano, 3 - Dostavljeno, 4 - Otkazano)");
            while (choiceStatus < 1 || choiceStatus > 4)
            {
                Console.WriteLine("Krivi unos");
                choiceStatus = ReadIntegerNumber("Novi status");
            }
            found.ChangeStatus((OrderStatus)(choiceStatus - 1));
        }

        static Order FindOrderById(List<Order> orders)
        {
            int idOrder = ReadIntegerNumber("Unesite id narudžbe");
            if (idOrder == 0)
                return null;
            foreach (var order in orders)
            {
                if (order.Id == idOrder)
                {
                    return order;
                }
            }
            return null;
        }
    }
}

using static dump_domaci_5.Input;
using static dump_domaci_5.ProductMenu;
using static dump_domaci_5.OrderMenu;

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
        
        
    }
}

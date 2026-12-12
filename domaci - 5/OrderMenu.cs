using static dump_domaci_5.Input;
using static dump_domaci_5.ProductMenu;

namespace dump_domaci_5
{
    static class OrderMenu
    {
        public static void ShowOrderMenu(List<Order> orders, List<Customer> customers, List<Product> products)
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
        public static void PrintOrders(List<Order> orders)
        {
            foreach (var order in orders)
            {
                order.Print();
            }
        }
        public static void AddOrder(List<Order> orders, List<Customer> customers, List<Product> products)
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
            if (Confirm("Jeste sigurni da želite dodati narudžbu?"))
            {
                var newOrder = new Order(found, items);
                orders.Add(newOrder);
                Console.WriteLine("Narudžba dodana");
            }
            else
            {
                Console.WriteLine("Narudžba nije dodana");
            }

        }
        public static void PrintCustomers(List<Customer> customers)
        {
            foreach (var customer in customers)
            {
                customer.Print();
            }
        }
        public static Customer FindCustomerById(List<Customer> customers)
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
        public static Product FindProductById(List<Product> products)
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
        public static void ChangeStatus(List<Order> orders)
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
            if (Confirm("Jeste li sigurni da želite urediti status narudžbe?"))
            {
                found.ChangeStatus((OrderStatus)(choiceStatus - 1));
                Console.WriteLine("Status promijenjen");
            }
            else
            {
                Console.WriteLine("Status nije promijenjen");
            }

        }
        public static Order FindOrderById(List<Order> orders)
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

enum OrderStatus { Obrada, Poslano, Dostavljeno, Otkazano }

class Order
{
    private static int lastId = 0;
    public int Id { get; }
    public Customer Customer { get; set; }
    public Dictionary<Product, int> Items { get; set; }
    public DateTime Date { get; private set; }
    public OrderStatus Status { get; set; }
    public Order(Customer customer, Dictionary<Product, int> items)
    {
        foreach (var item in items)
        {
            item.Key.RemoveAmount(item.Value);
        }
        Id = ++lastId;
        Customer = customer;
        Items = items;
        Date = DateTime.Today;
        Status = OrderStatus.Obrada;
    }
    public double TotalPrice()
    {
        double sum = 0;
        foreach (var item in Items)
        {
            sum += item.Key.Price * item.Value;
        }
        return sum;
    }
    public void ChangeStatus(OrderStatus newStatus)
    {
        if (newStatus == OrderStatus.Otkazano)
        {
            foreach (var item in Items)
            {
                item.Key.AddAmount(item.Value);
            }
        }
        Status = newStatus;
    }
    public void Print()
    {
        double totalPrice = TotalPrice();
        string status = Status.ToString();
        Console.WriteLine($"[{Id}] {Customer.FirstName} {Customer.LastName} | {Items.Count} stavke | {totalPrice} EUR | {Date:yyyy-MM-dd} | {status}");
    }
}
enum Category { Elektronika, Periferija, Software, Ostalo }

class Product
{
    private static int lastId = 0;
    public int Id { get; set; }
    public string Name { get; set; }
    public Category CategoryName { get; private set; }
    public double Price { get; private set; }
    public int Available { get; private set; }

    public Product(string name, Category categoryName, double price, int available)
    {
        if (price <= 0) throw new ArgumentException("Cijena mora biti veća od 0");
        if (available < 0) throw new ArgumentException("Količina na stanju ne može biti negativna");
        lastId++;
        Id = lastId;
        Name = name;
        CategoryName = categoryName;
        Price = price;
        Available = available;
    }

    public void Print()
    {
        Console.WriteLine($"[{Id}] {Name} | {CategoryName} | {Price} EUR | na stanju: {Available}");
    }

    public void RemoveAmount(int quantity)
    {
        if (quantity <= 0 || quantity > Available) throw new ArgumentException("Nedovoljno na stanju");
        Available -= quantity;
    }
    public void AddAmount(int quantity)
    {
        if (quantity <= 0) throw new ArgumentException("Kriva količina");
        Available += quantity;
    }
}
enum Category { Elektronika, Periferija, Software, Ostalo }

class Product : Entity
{
    public string Name { get; private set; }
    public Category CategoryName { get; private set; }
    public double Price { get; private set; }
    public int Available { get; private set; }

    public Product(string name, Category categoryName, double price, int available)
    {
        if (price <= 0) throw new ArgumentException("Cijena mora biti veća od 0");
        if (available < 0) throw new ArgumentException("Količina na stanju ne može biti negativna");
        if (name == "") throw new ArgumentException("Ime ne može biti prazno");
        Name = name;
        CategoryName = categoryName;
        Price = price;
        Available = available;
    }

    public override void Print()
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
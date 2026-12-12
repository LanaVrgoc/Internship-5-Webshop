class Customer
{
    private static int lastId = 0;
    public int Id { get; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public Customer(string firstName, string lastName)
    {
        Id = ++lastId;
        FirstName = firstName;
        LastName = lastName;
    }
    public void Print()
    {
        Console.WriteLine($"[{Id}] {FirstName} {LastName}");
    }
}
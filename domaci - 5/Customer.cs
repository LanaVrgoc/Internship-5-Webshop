class Customer : Entity
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }

    public Customer(string firstName, string lastName)
    {
        ValidateName(firstName);
        ValidateName(lastName);
        FirstName = firstName;
        LastName = lastName;
    }

    public void ValidateName(string name)
    {
        if (name == "")
            throw new ArgumentException($"Ime ne smije biti prazno");

        foreach (char c in name)
        {
            if (!char.IsLetter(c))
                throw new ArgumentException($"Ime može sadržavati samo slova");
        }
    }
    public  override void Print()
    {
        Console.WriteLine($"[{Id}] {FirstName} {LastName}");
    }
}
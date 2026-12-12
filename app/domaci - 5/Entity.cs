abstract class Entity
{
    private static int lastId = 0;
    public int Id { get; }

    protected Entity()
    {
        lastId++;
        Id = lastId;
    }
    public abstract void Print();
}
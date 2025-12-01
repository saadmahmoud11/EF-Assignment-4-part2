namespace EF_Assignment_4_part2.DbContexts.Inheritance;

public abstract class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
}

public class Book : Product
{
    public string Author { get; set; }
    public string ISBN { get; set; }
}

public class Electronics : Product
{
    public string Brand { get; set; }
    public int WarrantyMonths { get; set; }
}

namespace EF_Assignment_4_part2.DbContexts.Inheritance;

public abstract class Vehicle
{
    public int Id { get; set; }
    public string Manufacturer { get; set; }
    public string Color { get; set; }
}

public class Car : Vehicle
{
    public int Doors { get; set; }
    public bool IsConvertible { get; set; }
}

public class Bus : Vehicle
{
    public int Capacity { get; set; }
    public bool HasWifi { get; set; }
}
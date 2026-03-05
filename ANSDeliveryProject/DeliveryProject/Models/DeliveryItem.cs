namespace DeliveryProject.Models;

public class DeliveryItem
{
    public string Name { get; }
    public int WeightKg { get; }
    public decimal Price { get; }

    public DeliveryItem(string name, int weightKg, decimal price)
    {
        Name = name;
        WeightKg = weightKg;
        Price = price;
    }

    public override string ToString()
        => $"{Name} — {WeightKg} kg — {Price} zł";
}

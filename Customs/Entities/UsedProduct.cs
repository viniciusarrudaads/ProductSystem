
namespace Customs.Entities;

public class UsedProduct : Product
{
    DateOnly ManufactureDate { get; set; }

    public UsedProduct() { }
    public UsedProduct(string name, decimal price, DateOnly manufactureDate) : base(name, price)
    {
        ManufactureDate = manufactureDate;
    }
    public override void PriceTag()
    {
        Console.WriteLine($"{Name}, ${Price} (Manufacture Date: {ManufactureDate})");
    }
}


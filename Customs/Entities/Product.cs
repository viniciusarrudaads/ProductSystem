
namespace Customs.Entities;

public abstract class Product
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }


    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }


    public virtual void PriceTag()
    {
        Console.WriteLine($"{Name}, ${Price}");
    }
}

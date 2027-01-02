
namespace Customs.Entities;

public class ImportedProduct: Product
{
    public decimal CustomsFee { get; set; }
    

    public ImportedProduct() { }
    public ImportedProduct(string name, decimal price, decimal customsFee) : base(name, price)
    {
        CustomsFee = customsFee;

    }

    public override void PriceTag()
    {
        Console.WriteLine($"{Name}, ${Price} (Customs Fee:{CustomsFee}");
    }
}

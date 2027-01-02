
using Customs.Entities;
namespace Customs;

class Program
{
    static void Main(string[] args)
    {
        int N;
        char productOptions;
        List<Product> productList = new List<Product>();
        UsedProduct usedProduct = new UsedProduct();
        ImportedProduct importedProduct = new ImportedProduct();
        Product product = new Product();

        Console.WriteLine("Enter the number of products: ");
        N = int.Parse(Console.ReadLine());


        for (int i = 0; i < N; i++)
        {

            Console.WriteLine("Used (U), Imported(I) or Normal(N)");
            productOptions = char.Parse(Console.ReadLine());
            switch (productOptions)
            {
                case 'U':
                    Console.WriteLine("#PRODUCT: ");
                    string productName = Console.ReadLine();
                    Console.WriteLine("#PRICE: ");
                    decimal productPrice = decimal.Parse(Console.ReadLine());
                    Console.WriteLine("#MANUFACTURE DATE: ");
                    DateOnly productDate = DateOnly.Parse(Console.ReadLine());
                    usedProduct = new(productName, productPrice, productDate);

                    productList.Add(usedProduct);
                    break;
                case 'I':
                    Console.WriteLine("#PRODUCT: ");
                    productName = Console.ReadLine();
                    Console.WriteLine("#PRICE: ");
                    productPrice = decimal.Parse(Console.ReadLine());
                    Console.WriteLine("#INTEREST FEE: ");
                    decimal interestFee = decimal.Parse(Console.ReadLine());
                    importedProduct = new(productName, productPrice, interestFee);

                     productList.Add(importedProduct);
                    break;
                case 'N':
                    Console.WriteLine("#PRODUCT: ");
                    productName = Console.ReadLine();
                    Console.WriteLine("#PRICE: ");
                    productPrice = decimal.Parse(Console.ReadLine());

                    product = new(productName, productPrice);

                    productList.Add(product);
                    Console.WriteLine();
                    break;

                default:
                    Console.WriteLine("Incorreto!");
                    break;
            }



        }

        foreach (Product products in productList)
        {
            products.PriceTag();

        }

    }


}
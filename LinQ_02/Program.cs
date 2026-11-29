using LINQ.DataSources;
using LINQ.Models;

namespace LinQ_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 10. Calculate the total number of units in stock across all products
            var totalUnitsInStock = Source.ProductList.Sum(p => p.UnitsInStock);
            Console.WriteLine($"Total Units in Stock: {totalUnitsInStock}");


        }
    }
}
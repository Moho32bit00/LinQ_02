using LINQ.DataSources;
using LINQ.Models;

namespace LinQ_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region @10
            //// 10. Calculate the total number of units in stock across all products
            //var totalUnitsInStock = Source.ProductList.Sum(p => p.UnitsInStock);
            //Console.WriteLine($"Total Units in Stock: {totalUnitsInStock}");
            #endregion 


            // 11. Find the CHEAPEST and MOST EXPENSIVE product prices
            var cheapestPrice = Source.ProductList.MinBy(p => p.UnitPrice);
            var mostExpensivePrice = Source.ProductList.MaxBy(p => p.UnitPrice);
            Console.WriteLine($"Cheapest: {cheapestPrice}");
            Console.WriteLine($"Most Expensive: {mostExpensivePrice}");
        }
    }
}
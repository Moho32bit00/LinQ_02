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

            #region @11
            //// 11. Find the CHEAPEST and MOST EXPENSIVE product prices
            //var cheapestPrice = Source.ProductList.MinBy(p => p.UnitPrice);
            //var mostExpensivePrice = Source.ProductList.MaxBy(p => p.UnitPrice);
            //Console.WriteLine($"Cheapest: {cheapestPrice}");
            //Console.WriteLine($"Most Expensive: {mostExpensivePrice}");
            #endregion

            #region @16 
            //// 16. Get the first product whose price is greater than $50
            //var FirstOver50 = Source.ProductList.First(p => p.UnitPrice > 50);
            //Console.WriteLine(FirstOver50.ProductName);
            #endregion

            #region @17
            // 17. Try to get the first product with a price > $500 (returns null instead of throwing)
            //var FirstOver500 = Source.ProductList.FirstOrDefault(p => p.UnitPrice > 500);
            //if (FirstOver500 == null)
            //{
            //    Console.WriteLine("No product found .");
            //}else { Console.WriteLine(FirstOver500); }
            #endregion



            #region @1
            //1.Get top 3 most expensive products
           var Top03 = Source.ProductList.OrderBy(x => x.UnitPrice).Take(3)
            if (Top03 == null)
            {
                Console.WriteLine("top 3 .");
            }
            else { Console.WriteLine(Top03); }
            #endregion



        }
    }
}
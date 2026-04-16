using LINQ.Helpers;
using System.Linq;
using static LINQ.DataSources.Source;
namespace LINQ
{
	internal class Program
	{
		static void Main(string[] args)
		{
			#region 1
			//ProductList.OrderByDescending((p) => p.UnitPrice).Take(3).ToList().ForEach(p => Console.WriteLine(p));
			#endregion

			#region 2
			//int pageSize = 5;
			//int pageNumber = 2;

			//ProductList.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList().ForEach(p => Console.WriteLine(p));
			#endregion

			#region 3
			//ProductList.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25).ToList().ForEach(p => Console.WriteLine(p));
			#endregion

			#region 4
			//Console.WriteLine(ProductList.Where(p => p.Category.Equals("Seafood")).All(p => p.UnitsInStock > 0));
			#endregion

			#region 5
			//int[] ids = { 3, 9, 13, 18 };
			//Console.WriteLine(ids.Contains(9));
			#endregion

			#region 6
			//ProductList.GroupBy(p => p.Category).Select(g => new { category = g.Key, count = g.Count() }).ToList().ForEach(g => Console.WriteLine($"Category: {g.category}, Count: {g.count}"));
			#endregion

			#region 7
			//var result = ProductList.GroupBy(p => p.Category).Select(g => new { category = g.Key, productsNames = g.Select(n => n.ProductName).ToList() }).ToList();
			//result.ForEach(g =>
			//{
			//	Console.WriteLine("\n=========================================================\n");
			//	Console.WriteLine($"Category: {g.category}\n");
			//	g.productsNames.ForEach(p => Console.WriteLine($" - {p}"));
			//});
			#endregion

			#region 8
			//foreach (var item in ProductList.GroupBy(p => p.Category).Where(g => g.Count() > 3))
			//	Console.WriteLine($"{item.Key} : {item.Count()}");
			#endregion

			#region 9
			//var result = from c in CustomerList
			//			 group c by c.Country into CustomersCountry

			//			 select new { country = CustomersCountry.Key, count = CustomersCountry.Count(), TotalOrderValue = CustomersCountry.Sum(c => c.Orders.Sum(o => o.Total)) };
			//foreach (var item in result)
			//{
			//	Console.WriteLine($"\n=========================================================\n");
			//	Console.WriteLine($"Country: {item.country}\nCount: {item.count}\nTotal Order Value: {item.TotalOrderValue}");
			//}
			#endregion

			#region 10
			//Console.WriteLine($"Total number of units in stock: {ProductList.Sum(p => p.UnitsInStock)}");
			#endregion

			#region 11
			//Console.WriteLine("Cheapest Product Price: " + ProductList.Min(p => p.UnitPrice));
			//Console.WriteLine("Most Expensive Product Price: " + ProductList.Max(p => p.UnitPrice));
			#endregion

			#region 12
			//ProductList.Select(p => p.Category).Distinct().ToList().ForEach(Console.WriteLine);
			#endregion

			#region 13
			//int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
			//int[] setB = { 3, 6, 9, 12, 15, 13 };

			//Console.WriteLine("Elements in setA but not in setB:");
			//setA.Except(setB).ToList().ForEach(Console.WriteLine);
			#endregion

			#region 14
			//string[] list1 = { "Germany", "France", "UK", "Spain" };
			//string[] list2 = { "france", "SPAIN", "Italy" };
			//Console.WriteLine("Elements in list1 but not in list2:");
			//list1.Except(list2, new StringCaseInsensitiveComparer()).ToList().ForEach(Console.WriteLine);
			#endregion

			#region 15
			//var res = ProductList.ToDictionary(p => p.ProductID);
			//Console.WriteLine(res[18]);
			#endregion

			#region 16
			//try
			//{
			//	Console.WriteLine(ProductList.First(p => p.UnitPrice > 50));
			//}
			//catch (InvalidOperationException ex)
			//{
			//	Console.WriteLine("Not Found");
			//}
			#endregion

			#region 17
			//Console.WriteLine(ProductList.FirstOrDefault(p => p.UnitPrice > 500)?.ToString() ?? "Not Found");
			#endregion

			#region 18
			//foreach (var item in Enumerable.Range(1, 10))
			//	Console.WriteLine($"7 * {item} = {item * 7}");
			#endregion

			#region 19
			//foreach (var item in Enumerable.Range(1, 30).Where(n => n % 2 == 0))
			//	Console.WriteLine(item);
			#endregion

			#region 20
			//ProductList.Take(3).Select(p => p.ProductName).Concat(CustomerList.Take(3).Select(c => c.CompanyName)).ToList().ForEach(Console.WriteLine);
			#endregion

			#region 21
			//ProductList.Zip(CustomerList, (p, c) => $"{p.ProductName} :: sold to :: {c.CompanyName}").ToList().ForEach(Console.WriteLine);
			#endregion
		}
	}
}

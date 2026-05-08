using Task11.Data;
using Task11.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Task11
{
	internal class Program
	{
		static void Main(string[] args)
		{
			ApplicationDbContext _context = new ApplicationDbContext();
			#region 1-List all customers' first and last names along with their email addresses.
			//var customer = _context.Customers.AsQueryable().Select(c => new
			//{
			//	c.FirstName,
			//	c.LastName,
			//	c.Email
			//}
			//	);
			//foreach (var c in customer)
			//{
			//	Console.WriteLine($" {c.FirstName}  , {c.LastName} ,  {c.Email}");
			//} 
			#endregion

			#region 2- Retrieve all orders processed by a specific staff member (e.g., staff_id = 3). 

			//var Order = _context.Orders.Where(o => o.StaffId == 3);
			//foreach (var item in Order) 
			//{
			//	Console.WriteLine($"{item.OrderId} , {item.CustomerId} , {item.OrderDate}");
			//} 
			#endregion

			#region 3- Get all products that belong to a category named "Mountain Bikes".
			//var products = _context.Products.Where(p=>p.Category.CategoryName == "Mountain Bikes").AsQueryable();
			//foreach (var p in products)
			//	Console.WriteLine($"Product: {p.ProductName} | Price: {p.ListPrice:C}"); 
			#endregion

			#region 4-Count the total number of orders per store. 

			//var orders = _context.Orders.GroupBy(o=>o.StoreId).Select(p=>new
			//{
			//  p.Key ,
			//   TotalOrders = p.Count()
			//}
			//);
			//foreach (var item in orders)
			//{
			//	Console.WriteLine($"Store ID: {item.Key} | Total Orders: {item.TotalOrders}");
			//} 
			#endregion

			#region 5- List all orders that have not been shipped yet (shipped_date is null). 

			//var orders = _context.Orders.Where(o=>o.ShippedDate == null).AsQueryable();
			//foreach (var item in orders) 
			//{
			//	Console.WriteLine($"Order ID: {item.OrderId} | Customer ID: {item.CustomerId} | Order Date: {item.OrderDate}");
			//} 
			#endregion

			#region 6- Display each customer’s full name and the number of orders they have placed. 
			//var customers = _context.Customers.Select(c=>new
			//{
			//  FullName =  c.FirstName + " " + c.LastName,
			//  AllOrdersPlaced = c.Orders.Count()
			//}
			//);

			//foreach (var item in customers)
			//{
			//	Console.WriteLine($"Customer: {item.FullName} | Orders Placed: {item.AllOrdersPlaced}");
			//} 
			#endregion

			#region 7- List all products that have never been ordered (not found in order_items).
			//var products = _context.Products.Where(p => !p.OrderItems.Any());
			//foreach (var item in products) 
			//{
			//	Console.WriteLine($"Product: {item.ProductName} | ID: {item.ProductId}");
			//} 
			#endregion

			#region 8- Display products that have a quantity of less than 5 in any store stock. 
			//var stocks = _context.Stocks.Where(s => s.Quantity < 5).Select(s => new
			//{
			//	s.Product.ProductName,
			//	s.StoreId,
			//	s.Quantity
			//});
			//foreach (var item in stocks)
			//{
			//	Console.WriteLine($"Product: {item.ProductName} | Store ID: {item.StoreId} | Quantity: {item.Quantity}");
			//} 
			#endregion

			#region 9- Retrieve the first product from the products table. 
			//var product = _context.Products.FirstOrDefault();
			//if (product != null)
			//Console.WriteLine($"Product: {product.ProductName} | Price: {product.ListPrice:C} | Year: {product.ModelYear}"); 
			#endregion

			#region 10- Retrieve all products from the products table with a certain model year. 
			//var products = _context.Products.Where(p=>p.ModelYear == 2018).Select(p=>new
			//{
			//   p.ProductName,
			//   p.ModelYear,
			//   p.ListPrice
			//});

			//foreach (var item in products)
			//{
			//  Console.WriteLine($"Product: {item.ProductName} | Year: {item.ModelYear} | Price: {item.ListPrice:C}");
			//} 
			#endregion

			#region 11- Display each product with the number of times it was ordered. 
			//var products = _context.Products.Select(p => new 
			//{
			//  p.ProductName,
			//  TimesOrdered = p.OrderItems.Count()
			//});
			//foreach (var item in products)
			//{
			//  Console.WriteLine($"Product: {item.ProductName} | Times Ordered: {item.TimesOrdered}");
			//} 
			#endregion

			#region 12- Count the number of products in a specific category. 
			//var NumberofProducts = _context.Products.Count(p=>p.CategoryId == 6);
			//Console.WriteLine($"Total Products in Category 6 is : {NumberofProducts}"); 
			#endregion

			#region 13- Calculate the average list price of products. 
			//var AverageListPrice = _context.Products.Average(p=>p.ListPrice);
			//Console.WriteLine($"The Average list price in products is : {AverageListPrice}"); 
			#endregion

			#region 14- Retrieve a specific product from the products table by ID. 
			//var product = _context.Products.Find(1);
			//if (product != null)
			//	Console.WriteLine(product.ProductName); 
			#endregion

			#region 15- List all products that were ordered with a quantity greater than 3 in any order. 
			//var products = _context.Products.Where(p => p.OrderItems.Any(oi => oi.Quantity > 3));
			//foreach (var item in products)
			//{
			//	Console.WriteLine($"Product: {item.ProductName} | Price: {item.ListPrice:C}");
			//} 
			#endregion

			#region 16- Display each staff member’s name and how many orders they processed. 
			//var staffs = _context.Staffs.Select(s=>new
			//{
			//  FullName = s.FirstName + " " + s.LastName,
			//	OrdersProcessed = s.Orders.Count()
			//});
			//foreach (var item in staffs)
			//{
			//	Console.WriteLine($"Staff: {item.FullName} | Orders Processed: {item.OrdersProcessed}");
			//}	 
			#endregion

			#region 17- List active staff members only (active = true) along with their phone numbers. 
			//var staffs = _context.Staffs.Where(s=>s.Active == 1).Select(s=>new
			//{
			//   s.FirstName, 
			//   s.LastName ,
			//   s.Phone
			//});

			//foreach (var item in staffs)
			//{
			//  Console.WriteLine($"Staff: {item.FirstName} {item.LastName} | Phone: {item.Phone}");
			//} 
			#endregion

			#region 18- List all products with their brand name and category name. 
			//var products = _context.Products.Select(p => new
			//{
			//   p.ProductName,
			//   p.Brand.BrandName,
			//   p.Category.CategoryName
			//});
			//foreach (var item in products)
			//{
			//   Console.WriteLine($"Product: {item.ProductName} | Brand: {item.BrandName} | Category: {item.CategoryName}");
			//} 
			#endregion

			#region 19- Retrieve orders that are completed. 
			//var orders = _context.Orders.Where(o=>o.OrderStatus == 3);
			//foreach (var item in orders)
			//{
			//  Console.WriteLine($"Order ID: {item.OrderId} | Customer ID: {item.CustomerId} | Order Date: {item.OrderDate}");
			//} 
			#endregion

			#region 20- List each product with the total quantity sold (sum of quantity from order_items). 
			//var product = _context.Products.Select(p => new
			//{
			//	p.ProductName,
			//	TotalQuantitySold = p.OrderItems.Sum(o => o.Quantity)
			//});
			//foreach (var item in product)
			//	Console.WriteLine($"Product: {item.ProductName} | Total Sold: {item.TotalQuantitySold}"); 
			#endregion


		}
	}
}

using Linq_Task.Data;
using Linq_Task.Models;

namespace Linq_Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext DB = new ApplicationDbContext();
            // 1- List all customers' first and last names along with their email addresses.
            var customers = DB.Customers
                .Select(c => new { c.FirstName, c.LastName, c.Email });
            // 2- Retrieve all orders processed by a specific staff member (e.g., staff_id = 3).
            var ordersByStaff = DB.Orders.Where(o => o.StaffId == 3);
            // 3- Get all products that belong to a category named "Mountain Bikes".
            var mountainBikes = DB.Products
                .Where(p => p.Category.CategoryName == "Mountain Bikes");
            // 4- Count the total number of orders per store.
            var ordersPerStore = DB.Orders
                .GroupBy(o => o.StoreId)
                .Select(g => new { StoreId = g.Key, OrdersCount = g.Count() });
            // 5- List all orders that have not been shipped yet (shipped_date is null).
            var notShippedOrders = DB.Orders
                .Where(o => o.ShippedDate == null);

            // 6- Display each customer’s full name and the number of orders they have placed.
            var customerOrders = DB.Customers
                .Select(c => new
                {
                    FullName = c.FirstName + " " + c.LastName,
                    OrdersCount = c.Orders.Count()
                });

            // 7- List all products that have never been ordered (not found in order_items).
            var productsNeverOrdered = DB.Products
                .Where(p => !DB.OrderItems.Any(oi => oi.ProductId == p.ProductId));

            // 8- Display products that have a quantity of less than 5 in any store stock.
            var lowStockProducts = DB.Stocks
                .Where(s => s.Quantity < 5)
                .Select(s => s.Product);

            // 9- Retrieve the first product from the products table.
            var firstProduct = DB.Products.FirstOrDefault();

            // 10- Retrieve all products from the products table with a certain model year.
            int year = 2020;
            var productsByYear = DB.Products
                .Where(p => p.ModelYear == year);

            // 11- Display each product with the number of times it was ordered.
            var productOrderCount = DB.OrderItems
                .GroupBy(oi => oi.ProductId)
                .Select(g => new
                {
                    Product = g.First().Product,
                    TimesOrdered = g.Count()
                });

            // 12- Count the number of products in a specific category.
            int categoryId = 1;
            var productsCount = DB.Products
                .Count(p => p.CategoryId == categoryId);

            // 13- Calculate the average list price of products.
            var avgPrice = DB.Products.Average(p => p.ListPrice);

            // 14- Retrieve a specific product from the products table by ID.
            int productId = 5;
            var specificProduct = DB.Products
                .FirstOrDefault(p => p.ProductId == productId);

            // 15- List all products that were ordered with a quantity greater than 3 in any order.
            var productsOrderedMoreThan3 = DB.OrderItems
                .Where(oi => oi.Quantity > 3)
                .Select(oi => oi.Product);

            // 16- Display each staff member’s name and how many orders they processed.
            var staffOrders = DB.Staffs
                .Select(s => new
                {
                    StaffName = s.FirstName + " " + s.LastName,
                    OrdersProcessed = s.Orders.Count()
                });

            // 17- List active staff members only (active = true) along with their phone numbers.
            var activeStaff = DB.Staffs
            .Where(s => s.Active == 1) // 1 = active, 0 = not active
         .Select(s => new
          {
          StaffName = s.FirstName + " " + s.LastName,
          Phone = s.Phone
           })
               .ToList();

            // 18- List all products with their brand name and category name.
            var productsWithBrandAndCategory = DB.Products
                .Select(p => new
                {
                    p.ProductName,
                    BrandName = p.Brand.BrandName,
                    CategoryName = p.Category.CategoryName
                });

            // 19- Retrieve orders that are completed.
            var completedOrders = DB.Orders
      .Where(o => o.OrderStatus == OrderStatusEnum.Completed)
      .ToList();



            // 20- List each product with the total quantity sold (sum of quantity from order_items).
            var productTotalSold = DB.OrderItems
                .GroupBy(oi => oi.ProductId)
                .Select(g => new
                {
                    Product = g.First().Product,
                    TotalQuantitySold = g.Sum(x => x.Quantity)
                });





        }
    }
}

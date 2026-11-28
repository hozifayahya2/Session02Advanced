namespace Task_Session_02_Advanced_Delegate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = new()
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
                new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
                new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
                new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
                new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
                new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
                new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
                new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
                new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },

            };
            #region Old Code

            //Search IsElectronicSearch = ProductSearch.IsElectronic;
            //List<Product> electronics = ProductSearch.SearchProducts(catalog, IsElectronicSearch);

            //Console.WriteLine("--- Electronics ---");
            //foreach (var item in electronics)
            //{
            //    Console.WriteLine($"{item.Name} - ${item.Price} (Stock: {item.Stock})");
            //}


            //Search IsCheaperThan50Search = ProductSearch.IsCheaperThan50;
            //List<Product> CheaperThan50 = ProductSearch.SearchProducts(catalog, IsCheaperThan50Search);
            //Console.WriteLine();
            //Console.WriteLine("--- Under $50 --- ");
            //foreach (var item in CheaperThan50)
            //{
            //    Console.WriteLine($"{item.Name} - ${item.Price} (Stock: {item.Stock})");
            //} 
            #endregion

            // Part 1: Using Func delegate to search for products
            // in This case we used Func because the task explicitly requires Func<Product, bool> as the delegate type
            // for the filter condition And Predicate<Product> would technically work the same way here it also takes
            // one Product argument and returns bool
            List<Product> electronics = ProductSearch.SearchProducts(catalog, (Product p) => p.Category == "Electronics");

            Console.WriteLine("--- Electronics ---");
            foreach (var item in electronics)
            {
                Console.WriteLine($"{item.Name} - ${item.Price} (Stock: {item.Stock})");
            }

            List<Product> CheaperThan50 = ProductSearch.SearchProducts(catalog, (Product p) => p.Price < 50);
            Console.WriteLine();
            Console.WriteLine("--- Under $50 --- ");
            foreach (var item in CheaperThan50)
            {
                Console.WriteLine($"{item.Name} - ${item.Price} (Stock: {item.Stock})");
            }


            // Part 2: Using Action delegate to print a report of all products
            // We Use Action delegate Because we want to perform an action on each product in the list and we don't want to return any value
            Console.WriteLine();
            Console.WriteLine("--- Short Report ---");
            ProductSearch.PrintReport(catalog, (Product p) => Console.WriteLine($"{p.Name} - ${p.Price}"));


            Console.WriteLine();
            Console.WriteLine("--- Detailed Report ---");
            ProductSearch.PrintReport(catalog,(Product p ) => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));


            // Part 3: Using Func delegate to transform products into strings
            // We Use Func delegate Because we want to transform each product into a string and return a list of strings
            Console.WriteLine();
            Console.WriteLine("--- Summary List ---");
            List<string> summaryList = ProductSearch.TransformProducts(catalog, (Product p) => $"{p.Name} (${p.Price}) ");
            foreach (var summary in summaryList)
            {
                Console.WriteLine(summary);
            }

            Console.WriteLine();
            Console.WriteLine("--- Price Labels --- ");
            List<string> priceLabels = ProductSearch.TransformProducts(catalog, (Product p) => p.Price > 100 ? "Expensive" : "Affordable");
            for (int i = 0; i < catalog.Count; i++)
            {
                Console.WriteLine($"[{catalog[i].Name}] {priceLabels[i]}");
            }

            // Part 4: Using Predicate delegate to filter products based on stock availability
            // We Use Predicate delegate Because we want to filter the products based on a condition and return
            // a list of products that match the condition
            Console.WriteLine();
            Console.WriteLine("--- Low-Stock Alert --- ");
            List<Product> lowStock = ProductSearch.FilterProducts(catalog, (Product p) => p.Stock < 20);
            foreach (var item in lowStock)
            {
                Console.WriteLine($"[LOW STOCK] {item.Name}: only {item.Stock} left! ");
            }
        }
    }
}

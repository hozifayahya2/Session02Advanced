using System;
using System.Collections.Generic;
using System.Text;

namespace Task_Session_02_Advanced_Delegate
{
    //public delegate bool Search(Product product);
    public static class ProductSearch
    {
        #region Old code
        //public static bool IsElectronic(Product product) => product.Category == "Electronics";
        //public static bool IsCheaperThan50(Product product) => product.Price < 50;
        //public static bool IsInStock(Product product) => product.Stock > 0;
        //public static bool IsClothingUnder100(Product product) => product.Category == "Clothing" && product.Price < 100; 
        #endregion

        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> search)
        {
            List<Product> result = new();
            foreach (var product in products)
            {
                if (search(product))
                    result.Add(product);
            }
            return result;
        }


        public static void PrintReport(List<Product> products, Action<Product> print)
        {
            foreach (var product in products)
            {
                print(product);
            }
        }

        public static List<string> TransformProducts(List<Product> products,Func<Product,string> transform)
        {
            List<string> result = new();
            foreach (var product in products)
                result.Add(transform(product));
            return result;
        }

        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> filter)
        {
            List<Product> result = new();
            foreach (var item in products)
            {
                if(filter(item))
                    result.Add(item);
            }
            return result;
        }
       

     }
}

using Demo.Data;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;
using static System.Net.Mime.MediaTypeNames;

namespace Assignment_Session01_Solution
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Element Operators

            #region Q1- Get first Product out of Stock

            //var FirstOutOfStock=
            //    (from P in ListGenerator.ProductList
            //    where P.UnitsInStock == 0
            //    select P).FirstOrDefault();

            //if (FirstOutOfStock != null)
            //{
            //    Console.WriteLine("First product out of stock:");
            //    Console.WriteLine(FirstOutOfStock);
            //}
            //else
            //{
            //    Console.WriteLine("No out-of-stock products.");
            //}

            #endregion

            #region Q2- Return the first product whose Price > 1000, unless there is no match, in which case null is returned.

            //var FirstProductOver1000 =
            //    (from P in ListGenerator.ProductList
            //     where P.UnitPrice > 1000
            //     select P).FirstOrDefault();

            //if (FirstProductOver1000 != null)
            //    {
            //    Console.WriteLine("First product with price over 1000:");
            //    Console.WriteLine(FirstProductOver1000);
            //}
            //else
            //{
            //    Console.WriteLine("No products found with price over 1000.");
            //}

            #endregion

            #region Q3- Retrieve the second number greater than 5 

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var SecondNumberGreaterThan5 =
            //    (from num in Arr
            //     where num > 5
            //     select num).Skip(1).FirstOrDefault();

            //if (SecondNumberGreaterThan5 != 0)
            //    {
            //    Console.WriteLine("The second number greater than 5 is: " + SecondNumberGreaterThan5);
            //}
            //else
            //{
            //    Console.WriteLine("There is no second number greater than 5.");
            //}

            #endregion

            #endregion

            #region LINQ - Aggregate Operators

            #region Q1- Uses Count to get the number of odd numbers in the array

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var OddNumberCount =
            //    (from num in Arr
            //     where num % 2 != 0
            //     select num).Count();

            //Console.WriteLine("Count of odd numbers: " + OddNumberCount);


            #endregion

            #region Q2- Return a list of customers and how many orders each has.

            //var CustomerOrderCounts =
            //    from C in ListGenerator.CustomerList
            //    select new
            //    {
            //        CustomerName = C.CustomerName,
            //        OrderCount = C.Orders.Count(O => O != null)
            //    };

            //Console.WriteLine("Customers and how many orders each has:");

            //    foreach (var customer in CustomerOrderCounts)
            //    {
            //    Console.WriteLine($"{customer.CustomerName} has {customer.OrderCount} orders.");
            //}


            #endregion

            #region Q3- Return a list of categories and how many products each has

            //var categoryProductCount =
            //    from P in ListGenerator.ProductList
            //    where P.Category != null
            //    group P by P.Category into g
            //    select new
            //    {
            //        Category = g.Key,
            //        ProductsCount = g.Count()
            //    };

            //Console.WriteLine("Categories and how many products each has:");
            //foreach (var item in categoryProductCount)
            //{
            //    Console.WriteLine($"Category: {item.Category}, Products: {item.ProductsCount}");
            //}


            #endregion

            #region Q4- Get the total of the numbers in an array.

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var total = (from n in Arr
            //             select n).Sum();
            //Console.WriteLine("Total of numbers in the array: " + total);


            #endregion

            #region Q5- Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var totalCharacters = (from w in words
            //                       select w.Length).Sum();

            //Console.WriteLine("Total number of characters in all words: " + totalCharacters);


            #endregion

            #region Q6- Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var shortestWordLength = (from w in words
            //                       select w.Length).Min();

            //Console.WriteLine("Length of the shortest word: " + shortestWordLength);

            #endregion

            #region Q7- Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var LongestWordLength = (from w in words
            //                          select w.Length).Max();

            //Console.WriteLine("Length of the Longest word: " + LongestWordLength);

            #endregion

            #region Q8- Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var AverageWordLength = (from w in words
            //                         select w.Length).Average();

            //Console.WriteLine("Average length of the words: " + AverageWordLength);

            #endregion

            #region Q9- Get the total units in stock for each product category.

            //var totalUnitsInStockByCategory =
            //    from P in ListGenerator.ProductList
            //    where P.Category != null
            //    group P by P.Category into g
            //    select new
            //    {
            //        Category = g.Key,
            //        TotalUnitsInStock = g.Sum(p => p.UnitsInStock)
            //    };

            //Console.WriteLine("Total units in stock for each product category:");

            //foreach (var item in totalUnitsInStockByCategory)
            //{
            //    Console.WriteLine($"Category: {item.Category}, Total Units in Stock: {item.TotalUnitsInStock}");
            //}

            #endregion

            #region Q10- Get the cheapest price among each category's products

            //var cheapestPriceByCategory =
            //    from P in ListGenerator.ProductList
            //    where P.Category != null
            //    group P by P.Category into g
            //    select new
            //    {
            //        Category = g.Key,
            //        CheapestPrice = g.Min(p => p.UnitPrice)
            //    };

            //Console.WriteLine("Cheapest price among each category's products:");

            //foreach (var item in cheapestPriceByCategory)
            //{
            //    Console.WriteLine($"Category: {item.Category}, Cheapest Price: {item.CheapestPrice}");
            //}

            #endregion

            #region Q11- Get the products with the cheapest price in each category (Use Let)

            //var productsWithCheapestPriceByCategory =
            //    from P in ListGenerator.ProductList
            //    where P.Category != null
            //    group P by P.Category into g
            //    let CheapestPrice = g.Min(p => p.UnitPrice)
            //    select new
            //    {
            //        Category = g.Key,
            //        CheapestProducts = g.Where(p => p.UnitPrice == CheapestPrice)
            //    };

            //Console.WriteLine("Products with the cheapest price in each category:");

            //foreach (var item in productsWithCheapestPriceByCategory)
            //{
            //    Console.WriteLine($"Category: {item.Category}");
            //    foreach (var product in item.CheapestProducts)
            //    {
            //        Console.WriteLine($"  {product}");
            //    }
            //}


            #endregion

            #region Q12- Get the most expensive price among each category's products.

            //var mostExpensivePriceByCategory =
            //    from P in ListGenerator.ProductList
            //    where P.Category != null
            //    group P by P.Category into g
            //    select new
            //    {
            //        Category = g.Key,
            //        MostExpensivePrice = g.Max(p => p.UnitPrice)
            //    };

            //Console.WriteLine("Most expensive price among each category's products:");

            //foreach (var item in mostExpensivePriceByCategory)
            //{
            //    Console.WriteLine($"Category: {item.Category}, Most Expensive Price: {item.MostExpensivePrice}");
            //}

            #endregion

            #region Q13- Get the products with the most expensive price in each category.

            //var productsWithMostExpensivePriceByCategory =
            //    from P in ListGenerator.ProductList
            //    where P.Category != null
            //    group P by P.Category into g
            //    let MostExpensivePrice = g.Max(p => p.UnitPrice)
            //    select new
            //    {
            //        Category = g.Key,
            //        MostExpensiveProducts = g.Where(p => p.UnitPrice == MostExpensivePrice)
            //    };

            //Console.WriteLine("Products with the most expensive price in each category:");

            //foreach (var item in productsWithMostExpensivePriceByCategory)
            //{
            //    Console.WriteLine($"Category: {item.Category}");
            //    foreach (var product in item.MostExpensiveProducts)
            //    {
            //        Console.WriteLine($"  {product}");
            //    }
            //}




            #endregion

            #region Q14- Get the average price of each category's products.

            //var averagePriceByCategory =
            //    from P in ListGenerator.ProductList
            //    where P.Category != null
            //    group P by P.Category into g
            //    select new
            //    {
            //        Category = g.Key,
            //        AveragePrice = g.Average(p => p.UnitPrice)
            //    };

            //Console.WriteLine("Average price of each category's products:");

            //foreach (var item in averagePriceByCategory)
            //{
            //    Console.WriteLine($"Category: {item.Category}, Average Price: {item.AveragePrice}");
            //}

            #endregion


            #endregion

            #region LINQ - Set Operators

            #region Q1- Find the unique Category names from Product List

            //var uniqueCategories = 
            //    (from P in ListGenerator.ProductList
            //        where P.Category != null
            //        select P.Category).Distinct();

            //Console.WriteLine("Unique Category names from Product List:");

            //foreach (var category in uniqueCategories)
            //{
            //    Console.WriteLine(category);
            //}


            #endregion

            #region Q2- Produce a Sequence containing the unique first letter from both product and customer names.

            //var productFirstLetters =
            //    (from P in ListGenerator.ProductList
            //     where P.ProductName != null && P.ProductName.Length > 0
            //     select P.ProductName[0]).Distinct();

            //var customerFirstLetters =
            //    (from C in ListGenerator.CustomerList
            //     where C.CustomerName != null && C.CustomerName.Length > 0
            //     select C.CustomerName[0]).Distinct();

            //var uniqueFirstLetters = productFirstLetters.Union(customerFirstLetters);

            //Console.WriteLine("Unique first letters from both product and customer names:");

            //foreach (var letter in uniqueFirstLetters)
            //{
            //    Console.WriteLine(letter);
            //}



            #endregion

            #region Q3- Create one sequence that contains the common first letter from both product and customer names.

            //var commonFirstLetters =
            //    (from p in ListGenerator.ProductList
            //     where p.ProductName != null && p.ProductName.Length > 0
            //     select p.ProductName[0])
            //    .Intersect
            //    (from c in ListGenerator.CustomerList
            //     where c.CustomerName != null && c.CustomerName.Length > 0
            //     select c.CustomerName[0]);

            //Console.WriteLine("Common first letters:");
            //foreach (var letter in commonFirstLetters)
            //{
            //    Console.WriteLine(letter);
            //}


            #endregion

            #region Q4- Create one sequence that contains the first letters of product names that are not also first letters of customer names.

            //var productFirstLetters =
            //    (from P in ListGenerator.ProductList
            //     where P.ProductName != null && P.ProductName.Length > 0
            //     select P.ProductName[0]).Distinct();

            //var customerFirstLetters =
            //    (from C in ListGenerator.CustomerList
            //     where C.CustomerName != null && C.CustomerName.Length > 0
            //     select C.CustomerName[0]).Distinct();

            //var productOnlyFirstLetters = productFirstLetters.Except(customerFirstLetters);

            //Console.WriteLine("First letters of product names that are not also first letters of customer names:");

            //foreach (var letter in productOnlyFirstLetters)
            //{
            //    Console.WriteLine(letter);
            //}
            #endregion

            #region Q5- Create one sequence that contains the last Three Characters in each name of all customers and products, including any duplicates

            //var productLastThreeChars =
            //    from P in ListGenerator.ProductList
            //    where P.ProductName != null && P.ProductName.Length >= 3
            //    select P.ProductName.Substring(P.ProductName.Length - 3);

            //var customerLastThreeChars =
            //    from C in ListGenerator.CustomerList
            //    where C.CustomerName != null && C.CustomerName.Length >= 3
            //    select C.CustomerName.Substring(C.CustomerName.Length - 3);

            //var allLastThreeChars = productLastThreeChars.Concat(customerLastThreeChars);

            //Console.WriteLine("Last three characters in each name of all customers and products (including duplicates):");

            //foreach (var str in allLastThreeChars)
            //{
            //    Console.WriteLine(str);
            //}
            #endregion


            #endregion

            #region LINQ - Partitioning Operators

            #region Q1- Get the first 3 orders from customers in Washington

            //var first3OrdersFromWashington =
            //    (from c in ListGenerator.CustomerList
            //     where c.Region == "WA"
            //     from o in c.Orders
            //     select o).Take(3);

            //Console.WriteLine("First 3 orders from customers in Washington:");

            //foreach (var order in first3OrdersFromWashington)
            //{
            //    Console.WriteLine(order);
            //}

            #endregion

            #region Q2- Get all but the first 2 orders from customers in Washington.

            //var ordersExceptFirst2 =
            //     (from c in ListGenerator.CustomerList
            //      where c.Region == "WA"
            //      from o in c.Orders
            //      select o).Skip(2);

            //Console.WriteLine("All but the first 2 orders from customers in Washington:");

            //foreach (var order in ordersExceptFirst2)
            //{
            //    Console.WriteLine(order);
            //}

            #endregion

            #region Q3- Return elements starting from the beginning of the array until a number is hit that is less than its position in the array.

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result =
            //            (from num in numbers.Select((value, index) => new { value, index })
            //             select num).TakeWhile(x => x.value >= x.index);

            //Console.WriteLine("Elements until number < its index:");

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.value);
            //}

            #endregion

            #region Q4-Get the elements of the array starting from the first element divisible by 3.

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result =
            //            (from num in numbers
            //             select num).SkipWhile(x => x % 3 != 0);

            //Console.WriteLine("Elements starting from the first element divisible by 3:");

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion

            #region Q5- Get the elements of the array starting from the first element less than its position.

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result =
            //            (from num in numbers.Select((value, index) => new { value, index })
            //             select num).SkipWhile(x => x.value >= x.index);

            //Console.WriteLine("Elements starting from the first element less than its position:");

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.value);
            //}



            #endregion

            #endregion

            #region LINQ - Quantifiers

            #region Q1- Determine if any of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First) contain the substring 'ei'.

            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var result =
            //    (from word in words
            //     where word.Contains("ei")
            //     select word).Any();

            //Console.WriteLine($"Any word contains 'ei'? {result}");


            #endregion

            #region Q2- Return a grouped list of products only for categories that have at least one product that is out of stock.

            //var result =
            //             from p in ListGenerator.ProductList
            //             group p by p.Category into g
            //             where g.Any(prod => prod.UnitsInStock == 0)
            //             select new
            //             {
            //                 Category = g.Key,
            //                 Products = g
            //             };

            //foreach (var category in result)
            //{
            //    Console.WriteLine($"Category: {category.Category}");

            //    foreach (var product in category.Products)
            //    {
            //        Console.WriteLine($"   {product}");
            //    }
            //}


            #endregion

            #region Q3- Return a grouped list of products only for categories that have all of their products in stock.

            //var result =
            //             from p in ListGenerator.ProductList
            //             group p by p.Category into g
            //             where g.All(prod => prod.UnitsInStock > 0)
            //             select new
            //             {
            //                 Category = g.Key,
            //                 Products = g
            //             };

            //foreach (var category in result)
            //{
            //    Console.WriteLine($"Category: {category.Category}");

            //    foreach (var product in category.Products)
            //    {
            //        Console.WriteLine($"   {product}");
            //    }
            //}

            #endregion

            #endregion

            #region LINQ – Grouping Operators

            #region Q1- Use group by to partition a list of numbers by their remainder when divided by 5

            //List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

            //var groupedByRemainder =
            //    from num in numbers
            //    group num by num % 5 into g
            //    select new
            //    {
            //        Remainder = g.Key,
            //        Numbers = g
            //    };  
            //foreach (var group in groupedByRemainder)
            //{
            //    Console.WriteLine($"Numbers with a remainder of {group.Remainder} when divided by 5:");
            //    foreach (var number in group.Numbers)
            //    {
            //        Console.WriteLine(number);
            //    }
            //}

            #endregion

            #region Q2- Uses group by to partition a list of words by their first letter. Use dictionary_english.txt for Input

            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //var Result =

            //    from word in words
            //    where !string.IsNullOrEmpty(word)
            //    group word by char.ToLower(word[0]) into g
            //    orderby g.Key
            //    select new
            //    {
            //        FirstLetter = g.Key,

            //        Words = g
            //    };
            //foreach (var group in Result)
            //{
            //    Console.WriteLine($"Words that start with the letter '{group.FirstLetter}':");

            //    foreach (var word in group.Words)
            //    {
            //        Console.WriteLine(word);
            //    }

            //    Console.WriteLine("----------------------------------");
            //}




            #endregion

            #region Q3- Consider this Array as an Input

            String[] Arr = { "from", "salt", "earn", " last", "near", "form" };

            var result =
                        from word in Arr
                        let key = String.Concat(word.OrderBy(c => c)) 
                        group word by key into g
                        select g;

            foreach (var group in result)
            {

                foreach (var word in group)
                {
                    Console.WriteLine($"{word}");
                }
                    Console.WriteLine("....");
            }


            #endregion

            #endregion
        }
    }
}

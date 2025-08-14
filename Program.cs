using System;
using System.Linq;
using System.IO;
using Day_01_G03;

class Program
{
    static void Main(string[] args)
    {
        int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

        // ===== Element Operators =====
        #region 1. Get first Product out of Stock
        var firstOutOfStock = ListGenerator.ProductsList.First(p => p.UnitsInStock == 0);
        Console.WriteLine("First out of stock: " + firstOutOfStock);
        #endregion

        #region 2. First product whose Price > 1000 or null
        var expensiveProduct = ListGenerator.ProductsList.FirstOrDefault(p => p.UnitPrice > 1000);
        Console.WriteLine("Expensive product (>1000): " + (expensiveProduct?.ProductName ?? "null"));
        #endregion

        #region 3. Retrieve the second number greater than 5
        var secondNumber = Arr.Where(n => n > 5).Skip(1).First();
        Console.WriteLine("Second number > 5: " + secondNumber);
        #endregion

        // ===== Aggregate Operators =====
        #region 1. Count odd numbers
        var oddCount = Arr.Count(n => n % 2 != 0);
        Console.WriteLine("Odd count: " + oddCount);
        #endregion

        #region 2. Customers and orders count
        var customerOrdersCount = ListGenerator.CustomersList
            .Select(c => new { c.CustomerName, OrdersCount = c.Orders.Length });
        foreach (var c in customerOrdersCount)
            Console.WriteLine($"{c.CustomerName} => {c.OrdersCount}");
        #endregion

        #region 3. Categories and products count
        var categoryProductCount = ListGenerator.ProductsList
            .GroupBy(p => p.Category)
            .Select(g => new { Category = g.Key, Count = g.Count() });
        foreach (var cat in categoryProductCount)
            Console.WriteLine($"{cat.Category} => {cat.Count}");
        #endregion

        #region 4. Total numbers in array
        var total = Arr.Sum();
        Console.WriteLine("Sum of array: " + total);
        #endregion

        #region 5-8. Dictionary stats
        string[] words = File.ReadAllLines("dictionary_english.txt");
        var totalChars = words.Sum(w => w.Length);
        var shortestLength = words.Min(w => w.Length);
        var longestLength = words.Max(w => w.Length);
        var averageLength = words.Average(w => w.Length);

        Console.WriteLine($"Total chars: {totalChars}");
        Console.WriteLine($"Shortest word length: {shortestLength}");
        Console.WriteLine($"Longest word length: {longestLength}");
        Console.WriteLine($"Average word length: {averageLength}");
        #endregion
        // ===== Ordering Operators =====
        #region 1. Sort a list of products by name
        var productsByName = ListGenerator.ProductsList
            .OrderBy(p => p.ProductName);
        foreach (var p in productsByName)
            Console.WriteLine(p);
        #endregion

        #region 2. Case-insensitive sort of words
        string[] wordsArr1 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
        var caseInsensitiveSort = wordsArr1
            .OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
        foreach (var w in caseInsensitiveSort)
            Console.WriteLine(w);
        #endregion

        #region 3. Sort products by units in stock (desc)
        var productsByStockDesc = ListGenerator.ProductsList
            .OrderByDescending(p => p.UnitsInStock);
        foreach (var p in productsByStockDesc)
            Console.WriteLine(p);
        #endregion

        #region 4. Sort digits by length then name
        string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
        var sortedDigits = digits
            .OrderBy(d => d.Length)
            .ThenBy(d => d);
        foreach (var d in sortedDigits)
            Console.WriteLine(d);
        #endregion

        #region 5. Sort by word length then case-insensitive
        var sortedWords1 = wordsArr1
            .OrderBy(w => w.Length)
            .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
        foreach (var w in sortedWords1)
            Console.WriteLine(w);
        #endregion

        #region 6. Sort products by category then unit price desc
        var sortedProductsCategoryPrice = ListGenerator.ProductsList
            .OrderBy(p => p.Category)
            .ThenByDescending(p => p.UnitPrice);
        foreach (var p in sortedProductsCategoryPrice)
            Console.WriteLine(p);
        #endregion

        #region 7. Sort by length then case-insensitive descending
        var sortedWordsDesc = wordsArr1
            .OrderBy(w => w.Length)
            .ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);
        foreach (var w in sortedWordsDesc)
            Console.WriteLine(w);
        #endregion

        #region 8. Digits with 2nd letter 'i' reversed
        var digitsWithI = digits
            .Where(d => d.Length > 1 && d[1] == 'i')
            .Reverse();
        foreach (var d in digitsWithI)
            Console.WriteLine(d);
        #endregion

        // ===== Transformation Operators =====
        #region 1. Names of products
        var productNames = ListGenerator.ProductsList
            .Select(p => p.ProductName);
        foreach (var name in productNames)
            Console.WriteLine(name);
        #endregion

        #region 2. Uppercase & lowercase words
        string[] words2 = { "aPPLE", "BlUeBeRrY", "cHeRry" };
        var upperLower = words2
            .Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
        foreach (var item in upperLower)
            Console.WriteLine(item);
        #endregion

        #region 3. Some properties of products (UnitPrice as Price)
        var productProps = ListGenerator.ProductsList
            .Select(p => new { p.ProductName, Price = p.UnitPrice, p.Category });
        foreach (var p in productProps)
            Console.WriteLine(p);
        #endregion

        #region 4. Check if value matches index
        int[] arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        var matchesIndex = arr2
            .Select((num, index) => new { Num = num, Index = index, Match = num == index });
        foreach (var item in matchesIndex)
            Console.WriteLine(item);
        #endregion

        #region 5. Pairs from A & B where A < B
        int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
        int[] numbersB = { 1, 3, 5, 7, 8 };
        var pairs = from a in numbersA
                    from b in numbersB
                    where a < b
                    select new { a, b };
        foreach (var p in pairs)
            Console.WriteLine(p);
        #endregion

        #region 6. Orders total < 500
        var cheapOrders = ListGenerator.CustomersList
            .SelectMany(c => c.Orders)
            .Where(o => o.Total < 500);
        foreach (var o in cheapOrders)
            Console.WriteLine(o);
        #endregion

        #region 7. Orders in 1998 or later
        var orders1998 = ListGenerator.CustomersList
            .SelectMany(c => c.Orders)
            .Where(o => o.OrderDate.Year >= 1998);
        foreach (var o in orders1998)
            Console.WriteLine(o);
        #endregion

    }
}

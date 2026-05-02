using System;
using System.Collections.Generic;

Repository<Product> products = new();

products.Add(new Product(1, "Phone", 50000));
products.Add(new Product(2, "Mouse", 1500));
products.Add(new Product(3, "Pen", 100));

Console.WriteLine("Все продукты:");
foreach (Product p in products.GetAll())
    Console.WriteLine(p);

Console.WriteLine();

Console.WriteLine("Продукт с Id = 2:");
Console.WriteLine(products.GetById(2));

Console.WriteLine();

Console.WriteLine("Продукты дороже 1000:");
foreach (Product p in products.Find(p => p.Price > 1000))
    Console.WriteLine(p);

Console.WriteLine();

try
{
    products.Add(new Product(1, "Duplicate", 999));
}
catch (InvalidOperationException e)
{
    Console.WriteLine("Ошибка: " + e.Message);
}

Console.WriteLine();

Repository<User> users = new();

users.Add(new User(1, "Alice"));
users.Add(new User(2, "Bob"));

Console.WriteLine("Пользователи:");
foreach (User u in users.GetAll())
    Console.WriteLine(u);

Console.WriteLine();

List<int> nums = new() { 1, 2, 2, 3, 1 };
Console.WriteLine("Distinct int:");
foreach (int n in CollectionUtils.Distinct(nums))
    Console.WriteLine(n);

Console.WriteLine();

List<string> words = new() { "cat", "dog", "apple", "car" };

Console.WriteLine("GroupBy по длине:");
var groups = CollectionUtils.GroupBy(words, w => w.Length);

foreach (var group in groups)
{
    Console.Write(group.Key + ": ");
    foreach (string word in group.Value)
        Console.Write(word + " ");
    Console.WriteLine();
}

Console.WriteLine();

Dictionary<string, int> d1 = new()
{
    { "apple", 2 },
    { "cat", 1 }
};

Dictionary<string, int> d2 = new()
{
    { "apple", 3 },
    { "dog", 5 }
};

Console.WriteLine("Merge:");
var merged = CollectionUtils.Merge(d1, d2, (a, b) => a + b);

foreach (var pair in merged)
    Console.WriteLine(pair.Key + ": " + pair.Value);

Console.WriteLine();

Product maxProduct = CollectionUtils.MaxBy(
    new List<Product>
    {
        new Product(1, "Phone", 50000),
        new Product(2, "Laptop", 90000),
        new Product(3, "Mouse", 1500)
    },
    p => p.Price
);

Console.WriteLine("Самый дорогой продукт:");
Console.WriteLine(maxProduct);

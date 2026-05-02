using System;
using System.Collections.Generic;

public interface IEntity
{
    int Id { get; }
}

public class Repository<T> where T : IEntity
{
    private readonly Dictionary<int, T> _items = new();

    public int Count => _items.Count;

    public void Add(T item)
    {
        if (_items.ContainsKey(item.Id))
            throw new InvalidOperationException("Такой Id уже есть");

        _items[item.Id] = item;
    }

    public bool Remove(int id)
    {
        return _items.Remove(id);
    }

    public T? GetById(int id)
    {
        if (_items.ContainsKey(id))
            return _items[id];

        return default;
    }

    public IReadOnlyList<T> GetAll()
    {
        return new List<T>(_items.Values);
    }

    public IReadOnlyList<T> Find(Predicate<T> predicate)
    {
        List<T> result = new();

        foreach (T item in _items.Values)
            if (predicate(item))
                result.Add(item);

        return result;
    }
}

public class Product : IEntity
{
    public int Id { get; }
    public string Name { get; }
    public int Price { get; }

    public Product(int id, string name, int price)
    {
        Id = id;
        Name = name;
        Price = price;
    }

    public override string ToString()
    {
        return $"{Id}: {Name}, {Price}";
    }
}

public class User : IEntity
{
    public int Id { get; }
    public string Name { get; }

    public User(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public override string ToString()
    {
        return $"{Id}: {Name}";
    }
}

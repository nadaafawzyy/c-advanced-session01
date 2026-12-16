
//### Q1: What is a generic class? Why use generics?

/* A generic class is a class that works with different data types using a type parameter `<T>`.

**Why use generics?**
- Code reusability.
- Type safety.
- Avoid type casting.
- Reduce code duplication.*/

//### Q2: Write a generic class Container<T> with Add and Get methods.

class Container<T>
{
    private T item;

    public void Add(T value)
    {
        item = value;
    }

    public T Get()
    {
        return item;
    }
}

//### Q3: What are multiple type parameters? Write Pair<TKey, TValue>.

//Multiple type parameters allow a generic class to work with more than one data type.


class Pair<TKey, TValue>
{
    public TKey Key { get; set; }
    public TValue Value { get; set; }
}


//### Q4: What is a generic method? Write Swap<T> method.

//A generic method is a method that uses type parameters to work with different data types.


//static void Swap<T>(ref T a, ref T b)
//{
//    T temp = a;
//    a = b;
//    b = temp;
//}


//### Q5: Write a generic method FindMax<T> that finds maximum value.

//static T FindMax<T>(T a, T b) where T : IComparable<T>
//{
//    return a.CompareTo(b) > 0 ? a : b;
//}

//### Q6: What is a generic interface? Write IRepository<T>.

//A generic interface is an interface that uses type parameters to work with different data types.

interface IRepository<T>
{
    void Add(T item);
    T Get(int id);
    void Remove(int id);
}

//### Q7: What is the 'struct' constraint? Write an example.

//The `struct` constraint ensures that T is a non-nullable value type.

//class Test<T> where T : struct
//{
//    public T Value { get; set; }
//}

//### Q8: What is the 'class' constraint? Write an example.

//The `class` constraint ensures that T is a reference type.

//class Test<T> where T : class
//{
//    public T Value { get; set; }
//}

//### Q9: What is the 'new()' constraint? Write an example.

//The `new()` constraint ensures that T has a public parameterless constructor.


//class Test<T> where T : new()
//{
//    public T Create()
//    {
//        return new T();
//    }
//}


//### Q10: What is the interface constraint? Write an example.

//The interface constraint ensures that T implements a specific interface.

//interface IPrintable
//{
//    void Print();
//}

//class Test<T> where T : IPrintable
//{
//    public void Display(T item)
//    {
//        item.Print();
//    }
//}

//### Q11: What is the base class constraint? Write an example.

//The base class constraint ensures that T inherits from a specific base class.


//class Animal
//{
//    public void Eat() { }
//}

//class Test<T> where T : Animal
//{
//    public void MakeEat(T item)
//    {
//        item.Eat();
//    }
//}

//### Q12: How do you apply multiple constraints? Write an example.

//Multiple constraints allow specifying more than one condition for a generic type.

//class Test<T> where T : Animal, IPrintable, new()
//{
//    public T Create()
//    {
//        return new T();
//    }
//}

//### Q13: What does the 'default' keyword do in generics?

//The `default` keyword returns the default value of a type.

//- Value types: 0, false, etc.
//- Reference types: null.

//T value = default(T);

//### Q14: Write a SafeList<T> that returns default when the index is invalid.

class SafeList<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int index)
    {
        if (index < 0 || index >= items.Count)
            return default(T);

        return items[index];
    }
}

//### Q15: What is covariance? Explain the 'out' keyword.

//Covariance allows assigning a more derived type to a less derived type.

//The `out` keyword allows a generic type parameter to be used as a return type.

IEnumerable<string> names = new List<string>();

IEnumerable<object> objects = names;

//### Q16: What is contravariance? Explain the 'in' keyword.

//Contravariance allows assigning a less derived type to a more derived type.

//The `in` keyword allows a generic type parameter to be used as a method parameter.

Action<object> printObject = obj => Console.WriteLine(obj);

Action<string> printString = printObject;

//### Q17: What is the difference between covariance and contravariance?

//-**Covariance(out):**Allows using a more derived type instead of a less derived type.
//- **Contravariance (in):**Allows using a less derived type instead of a more derived type.

//### Q18: How do static members work in generic types?

//Static members belong to each constructed generic type separately.

class Counter<T>
{
    public static int Count = 0;
}


Counter<int>.Count++;
Counter<string>.Count++;

Console.WriteLine(Counter<int>.Count);    // 1
Console.WriteLine(Counter<string>.Count); // 1

//### Q19: How can you inherit from a generic class?

//A class can inherit from a generic class by specifying its type parameter.

class Base<T>
{
    public T Value { get; set; }
}

class Derived : Base<int>
{
}

//### Q20: Complete Exercise - Create a generic Cache<TKey, TValue> with Add, Get, Remove, Contains, and expiration support.

class Cache<TKey, TValue> where TKey : notnull
{
    private class CacheItem
    {
        public TValue Value { get; set; }
        public DateTime Expiration { get; set; }

        public CacheItem(TValue value, TimeSpan duration)
        {
            Value = value;
            Expiration = DateTime.UtcNow.Add(duration);
        }
    }

    private Dictionary<TKey, CacheItem> items = new Dictionary<TKey, CacheItem>();

    public void Add(TKey key, TValue value, TimeSpan duration)
    {
        items[key] = new CacheItem(value, duration);
    }

    public TValue Get(TKey key)
    {
        if (items.ContainsKey(key))
        {
            if (DateTime.UtcNow < items[key].Expiration)
                return items[key].Value;

            items.Remove(key);
        }

        return default(TValue);
    }

    public void Remove(TKey key)
    {
        items.Remove(key);
    }

    public bool Contains(TKey key)
    {
        if (!items.ContainsKey(key))
            return false;

        if (DateTime.UtcNow >= items[key].Expiration)
        {
            items.Remove(key);
            return false;
        }

        return true;
    }
}

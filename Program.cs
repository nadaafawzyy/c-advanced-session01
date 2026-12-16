using System;
using System.Collections.Generic;

internal class Program
{
    static void Main()
    {
        // Q1: What is a generic class? Why use generics?
        // A generic class is a class that works with different data types using <T>.
        // Generics provide code reusability, type safety, and reduce code duplication.

        // Q2: Write a generic class Container<T>.
        Container<int> container = new Container<int>();
        container.Add(100);
        Console.WriteLine(container.Get());

        // Q3: What are multiple type parameters? Write Pair<TKey, TValue>.
        // Multiple type parameters allow a generic class to work with different data types.
        Pair<int, string> pair = new Pair<int, string>
        {
            Key = 1,
            Value = "Nada"
        };

        // Q4: What is a generic method? Write Swap<T> method.
        int x = 10, y = 20;
        Swap(ref x, ref y);

        // Q5: Write a generic method FindMax<T>.
        Console.WriteLine(FindMax(10, 20));

        // Q6: What is a generic interface? Write IRepository<T>.
        // A generic interface uses type parameters to work with different data types.

        // Q7: What is the 'struct' constraint?
        // It ensures T is a non-nullable value type.
        TestStruct<int> structTest = new TestStruct<int>();

        // Q8: What is the 'class' constraint?
        // It ensures T is a reference type.
        TestClass<string> classTest = new TestClass<string>();

        // Q9: What is the 'new()' constraint?
        // It ensures T has a public parameterless constructor.
        TestNew<MyClass> newTest = new TestNew<MyClass>();

        // Q10: What is the interface constraint?
        // It ensures T implements a specific interface.
        TestInterface<MyClass> interfaceTest = new TestInterface<MyClass>();

        // Q11: What is the base class constraint?
        // It ensures T inherits from a specific base class.
        TestBase<Dog> baseTest = new TestBase<Dog>();

        // Q12: How do you apply multiple constraints?
        // Multiple constraints can be applied using a comma-separated list.
        TestMultiple<MyClass> multipleTest = new TestMultiple<MyClass>();

        // Q13: What does the 'default' keyword do in generics?
        // It returns the default value of T.
        // Examples: 0 for int and null for reference types.

        // Q14: Write a SafeList<T>.
        SafeList<int> safeList = new SafeList<int>();
        safeList.Add(10);
        safeList.Add(20);
        Console.WriteLine(safeList.Get(5));

        // Q15: What is covariance? Explain the 'out' keyword.
        // Covariance allows assigning a more derived type to a less derived type.
        // The 'out' keyword allows T to be used as a return type.
        IEnumerable<string> names = new List<string>();
        IEnumerable<object> objects = names;

        // Q16: What is contravariance? Explain the 'in' keyword.
        // Contravariance allows assigning a less derived type to a more derived type.
        // The 'in' keyword allows T to be used as a method parameter.
        Action<object> printObject = obj => Console.WriteLine(obj);
        Action<string> printString = printObject;

        // Q17: Difference between covariance and contravariance.
        // Covariance uses 'out' and works with more derived types.
        // Contravariance uses 'in' and works with less derived types.

        // Q18: How do static members work in generic types?
        // Each constructed generic type has its own static members.
        Counter<int>.Count++;
        Counter<string>.Count++;

        // Q19: How can you inherit from a generic class?
        // A class can inherit from a generic class by specifying its type.
        Derived derived = new Derived();

        // Q20: Create a generic Cache<TKey, TValue>.
        Cache<string, int> cache = new Cache<string, int>();

        cache.Add("Age", 26, TimeSpan.FromSeconds(30));

        Console.WriteLine(cache.Get("Age"));
        Console.WriteLine(cache.Contains("Age"));

        cache.Remove("Age");
        Console.WriteLine(cache.Contains("Age"));
    }

    // Q4
    static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    // Q5
    static T FindMax<T>(T a, T b) where T : IComparable<T>
    {
        return a.CompareTo(b) > 0 ? a : b;
    }
}

// Q2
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

// Q3
class Pair<TKey, TValue>
{
    public TKey Key { get; set; }
    public TValue Value { get; set; }
}

// Q6
interface IRepository<T>
{
    void Add(T item);
    T Get(int id);
    void Remove(int id);
}

// Q7
class TestStruct<T> where T : struct
{
}

// Q8
class TestClass<T> where T : class
{
}

// Q9
class TestNew<T> where T : new()
{
    public T Create()
    {
        return new T();
    }
}

class MyClass : IPrintable
{
    public void Print()
    {
        Console.WriteLine("Printing...");
    }
}

// Q10
interface IPrintable
{
    void Print();
}

class TestInterface<T> where T : IPrintable
{
}

// Q11
class Animal
{
    public void Eat()
    {
        Console.WriteLine("Eating...");
    }
}

class Dog : Animal
{
}

class TestBase<T> where T : Animal
{
}

// Q12
class TestMultiple<T> where T : MyClass, IPrintable, new()
{
}

// Q14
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

// Q18
class Counter<T>
{
    public static int Count = 0;
}

// Q19
class Base<T>
{
    public T Value { get; set; }
}

class Derived : Base<int>
{
}

// Q20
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
        if (Contains(key))
            return items[key].Value;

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

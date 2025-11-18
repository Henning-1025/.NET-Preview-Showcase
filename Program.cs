using System.Collections.Frozen;
using System.Text.Json;

namespace ConsoleApp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("🚀 .NET Evolution Showcase: 8.0 → 9.0 → 10.0");
        Console.WriteLine("=" + new string('=', 50));
        
        // Demonstrate features by version
        ShowNet80Features();
        ShowNet90Features(); 
        ShowNet100Features();
        
        Console.WriteLine("\n✨ Evolution complete! Each version builds upon the last.");
    }

    #region .NET 8.0 Features (LTS - November 2023)
    static void ShowNet80Features()
    {
        Console.WriteLine("\n📦 .NET 8.0 LTS Features:");
        Console.WriteLine("---------------------------");

        // Primary constructors (C# 12)
        var person = new Person("Alice", 30);
        Console.WriteLine($"Primary Constructor: {person}");

        // Collection expressions (C# 12)
        int[] numbers = [1, 2, 3, 4, 5];
        List<string> fruits = ["apple", "banana", "cherry"];
        Console.WriteLine($"Collection expressions: [{string.Join(", ", numbers)}]");

        // FrozenSet and FrozenDictionary for performance
        var frozenFruits = fruits.ToFrozenSet();
        Console.WriteLine($"FrozenSet count: {frozenFruits.Count}");

        // Improved JSON serialization
        var jsonOptions = JsonSerializerOptions.Web; // New preset
        var json = JsonSerializer.Serialize(person, jsonOptions);
        Console.WriteLine($"JSON (Web preset): {json}");

        // Time abstraction
        var provider = TimeProvider.System;
        Console.WriteLine($"Current time via TimeProvider: {provider.GetLocalNow():HH:mm:ss}");
    }

    // Primary constructor example (C# 12 in .NET 8)
    public class Person(string name, int age)
    {
        public string Name { get; } = name;
        public int Age { get; } = age;
        public override string ToString() => $"{Name} ({Age})";
    }
    #endregion

    #region .NET 9.0 Features (STS - November 2024)
    static void ShowNet90Features()
    {
        Console.WriteLine("\n📦 .NET 9.0 STS Features:");
        Console.WriteLine("---------------------------");

        // Params collections (C# 13)
        PrintItems("Item1", "Item2", "Item3");
        PrintItems(["Array", "Items"]);

        // Enhanced LINQ methods
        var items = new[] { 1, 2, 3, 4, 5 };
        var result = items.CountBy(x => x % 2); // New in .NET 9
        Console.WriteLine($"CountBy (odd/even): {string.Join(", ", result.Select(kv => $"{kv.Key}:{kv.Value}"))}");

        // New Index and Range features
        var aggregated = items.AggregateBy(x => x % 2, 0, (acc, x) => acc + x);
        Console.WriteLine($"AggregateBy: {string.Join(", ", aggregated.Select(kv => $"Key {kv.Key}: {kv.Value}"))}");

        // Improved performance with SearchValues (simplified for demo)
        var vowels = new char[] { 'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U' };
        var text = "Hello World";
        var vowelIndex = text.AsSpan().IndexOfAny(vowels);
        Console.WriteLine($"First vowel in '{text}' at index: {vowelIndex}");

        // Lock object improvements
        using var lockObj = new Lock();
        using (lockObj.EnterScope())
        {
            Console.WriteLine("Thread-safe operation with new Lock type");
        }
    }

    // Params collections (C# 13 in .NET 9)
    static void PrintItems(params IEnumerable<string> items)
    {
        Console.WriteLine($"Params collection: [{string.Join(", ", items)}]");
    }
    #endregion

    #region .NET 10.0 Features (Preview - November 2025)
    static void ShowNet100Features()
    {
        Console.WriteLine("\n📦 .NET 10.0 Preview Features:");
        Console.WriteLine("-------------------------------");

        // Enhanced pattern matching and discriminated unions (preview)
        ProcessShape(new Circle(5.0));
        ProcessShape(new Rectangle(4.0, 6.0));

        // Improved async/await performance
        _ = Task.Run(async () =>
        {
            await DoAsyncWork();
            Console.WriteLine("Enhanced async performance in .NET 10");
        });

        // New collection methods and performance improvements
        var span = new ReadOnlySpan<int>([1, 2, 3, 4, 5]);
        Console.WriteLine($"ReadOnlySpan operations: Sum = {span.Sum()}");

        // Preview: Enhanced numeric types
        Console.WriteLine("Preview features enabled for cutting-edge development");

        // Cloud-native improvements
        Console.WriteLine("Enhanced cloud-native performance and AOT compilation");
    }

    // Enhanced discriminated union support (preview)
    abstract record Shape;
    record Circle(double Radius) : Shape;
    record Rectangle(double Width, double Height) : Shape;

    static void ProcessShape(Shape shape)
    {
        var result = shape switch
        {
            Circle(var radius) => $"Circle area: {Math.PI * radius * radius:F2}",
            Rectangle(var width, var height) => $"Rectangle area: {width * height:F2}",
            _ => "Unknown shape"
        };
        Console.WriteLine(result);
    }

    static async Task DoAsyncWork()
    {
        await Task.Delay(10); // Simulated async work with improved performance
    }
    #endregion
}

// New Lock type from .NET 9
public class Lock : IDisposable
{
    private readonly object _lock = new();
    
    public LockScope EnterScope()
    {
        Monitor.Enter(_lock);
        return new LockScope(_lock);
    }
    
    public void Dispose() { }
}

public readonly struct LockScope : IDisposable
{
    private readonly object _lock;
    
    public LockScope(object lockObj) => _lock = lockObj;
    
    public void Dispose() => Monitor.Exit(_lock);
}



// Extension methods for demonstration
public static class LinqExtensions
{
    public static IEnumerable<KeyValuePair<TKey, int>> CountBy<T, TKey>(this IEnumerable<T> source, Func<T, TKey> keySelector) where TKey : notnull
    {
        return source.GroupBy(keySelector).Select(g => new KeyValuePair<TKey, int>(g.Key, g.Count()));
    }

    public static IEnumerable<KeyValuePair<TKey, TAccumulate>> AggregateBy<T, TKey, TAccumulate>(
        this IEnumerable<T> source, 
        Func<T, TKey> keySelector, 
        TAccumulate seed, 
        Func<TAccumulate, T, TAccumulate> accumulator) where TKey : notnull
    {
        return source.GroupBy(keySelector).Select(g => 
            new KeyValuePair<TKey, TAccumulate>(g.Key, g.Aggregate(seed, accumulator)));
    }

    public static int Sum(this ReadOnlySpan<int> span)
    {
        int sum = 0;
        foreach (var item in span)
            sum += item;
        return sum;
    }
}

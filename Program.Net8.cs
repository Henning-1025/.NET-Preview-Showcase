using System.Collections.Frozen;
using System.Text.Json;

namespace ConsoleApp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("📦 .NET 8.0 LTS Features Showcase");
        Console.WriteLine("==================================");

        // Primary constructors (C# 12)
        var person = new Person("Alice", 30);
        Console.WriteLine($"✅ Primary Constructor: {person}");

        // Collection expressions (C# 12)
        int[] numbers = [1, 2, 3, 4, 5];
        List<string> fruits = ["apple", "banana", "cherry"];
        Console.WriteLine($"✅ Collection expressions: [{string.Join(", ", numbers)}]");

        // FrozenSet and FrozenDictionary for performance
        var frozenFruits = fruits.ToFrozenSet();
        Console.WriteLine($"✅ FrozenSet count: {frozenFruits.Count}");

        // Improved JSON serialization
        var jsonOptions = new JsonSerializerOptions 
        { 
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };
        var json = JsonSerializer.Serialize(person, jsonOptions);
        Console.WriteLine($"✅ JSON (camelCase): {json}");

        // Time abstraction
        var provider = TimeProvider.System;
        Console.WriteLine($"✅ TimeProvider: {provider.GetLocalNow():HH:mm:ss}");

        // Regex improvements
        Console.WriteLine($"✅ .NET 8.0 LTS - Production Ready!");
    }

    // Primary constructor example (C# 12 in .NET 8)
    public class Person(string name, int age)
    {
        public string Name { get; } = name;
        public int Age { get; } = age;
        public override string ToString() => $"{Name} ({Age})";
    }
}
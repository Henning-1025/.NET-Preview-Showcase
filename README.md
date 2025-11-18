# 🚀 .NET Evolution Showcase: 8.0 → 9.0 → 10.0

This project demonstrates the evolution of .NET from version 8.0 to 10.0, showcasing key features and improvements introduced in each version.

## 📋 Project Structure

```
ConsoleApp/
├── ConsoleApp.csproj          # .NET 10.0 (Preview) - Full showcase
├── ConsoleApp.Net8.csproj     # .NET 8.0 (LTS) - Compatible features only  
├── ConsoleApp.Net9.csproj     # .NET 9.0 (STS) - Modern features
├── Program.cs                 # Complete evolution showcase
├── Program.Net8.cs            # .NET 8.0 compatible version
├── run-all-versions.sh        # Build and test script
└── .gitignore                 # Standard .NET gitignore
```

## 🎯 .NET Versions Overview

### .NET 8.0 LTS (Long Term Support) - November 2023
- **Support**: 3 years (until November 2026)
- **Use case**: Production applications requiring stability
- **Key features**: Primary constructors, collection expressions, FrozenCollections

### .NET 9.0 STS (Standard Term Support) - November 2024  
- **Support**: 18 months (until May 2026)
- **Use case**: Applications wanting latest stable features
- **Key features**: Params collections, enhanced LINQ, performance improvements

### .NET 10.0 Preview - November 2025
- **Support**: Preview (final release November 2025)
- **Use case**: Experimental and cutting-edge development
- **Key features**: Enhanced pattern matching, cloud-native improvements, AOT enhancements

## 🚀 Running the Showcase

### Run Full Showcase (.NET 10.0):
```bash
dotnet run
```

### Run Version-Specific Examples:
```bash
# .NET 8.0 LTS compatible features
dotnet run --project ConsoleApp.Net8.csproj

# .NET 9.0 STS features  
dotnet run --project ConsoleApp.Net9.csproj

# .NET 10.0 Preview features
dotnet run --project ConsoleApp.csproj
```

### Test All Versions:
```bash
./run-all-versions.sh
```

## 📦 Featured Technologies by Version

### .NET 8.0 Features Demonstrated:
- ✅ **Primary Constructors** (C# 12) - Simplified class definitions
- ✅ **Collection Expressions** (C# 12) - `[1, 2, 3]` syntax
- ✅ **FrozenCollections** - Immutable, optimized collections
- ✅ **TimeProvider** - Testable time abstraction
- ✅ **JSON Improvements** - Enhanced serialization options

### .NET 9.0 Features Demonstrated:
- ✅ **Params Collections** (C# 13) - Enhanced parameter flexibility
- ✅ **LINQ Enhancements** - `CountBy()`, `AggregateBy()` methods
- ✅ **Lock Improvements** - New `Lock` type for better performance
- ✅ **Span Enhancements** - Better performance for memory operations
- ✅ **SearchValues** - Optimized string searching

### .NET 10.0 Preview Features:
- 🚧 **Enhanced Pattern Matching** - Improved discriminated unions
- 🚧 **Async Performance** - Better async/await optimizations  
- 🚧 **Cloud-Native Improvements** - Enhanced AOT and deployment
- 🚧 **Numeric Enhancements** - New numeric type features
- 🚧 **Performance Optimizations** - Runtime and compiler improvements

## 🛠 Development Environment

### Prerequisites:
- Multiple .NET SDKs installed:
  - .NET 8.0 SDK (LTS)
  - .NET 9.0 SDK (STS) 
  - .NET 10.0 SDK (Preview)

### Verify Installation:
```bash
dotnet --list-sdks
# Should show:
# 8.0.120 [/usr/share/dotnet/sdk]
# 9.0.110 [/usr/share/dotnet/sdk]  
# 10.0.100-rc.2.25502.107 [/usr/share/dotnet/sdk]
```

### Build All Versions:
```bash
dotnet build ConsoleApp.Net8.csproj   # .NET 8.0
dotnet build ConsoleApp.Net9.csproj   # .NET 9.0  
dotnet build ConsoleApp.csproj        # .NET 10.0
```

## 📈 Performance & Compatibility Notes

### Version Selection Guidelines:
- **Production Apps**: Use .NET 8.0 LTS for maximum stability
- **Modern Apps**: Use .NET 9.0 STS for latest stable features
- **Experimental**: Use .NET 10.0 Preview for cutting-edge development

### Language Version Requirements:
- .NET 8.0: C# 12.0
- .NET 9.0: C# 13.0  
- .NET 10.0: C# 13.0 + Preview features

### Migration Path:
1. Start with .NET 8.0 LTS for production stability
2. Upgrade to .NET 9.0 STS when ready for new features
3. Experiment with .NET 10.0 Preview for future planning

## 🔗 Additional Resources

- [.NET 8.0 Release Notes](https://github.com/dotnet/core/releases/tag/v8.0.0)
- [.NET 9.0 Release Notes](https://github.com/dotnet/core/releases/tag/v9.0.0)  
- [.NET 10.0 Preview](https://github.com/dotnet/core/blob/main/release-notes/10.0/README.md)
- [C# Language Features](https://docs.microsoft.com/en-us/dotnet/csharp/whats-new/)

---

*This showcase demonstrates the continuous evolution of the .NET platform, highlighting how each version builds upon the previous while maintaining backward compatibility.*
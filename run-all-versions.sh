#!/bin/bash

echo "🚀 Building and running across all .NET versions..."
echo "=================================================="

echo ""
echo "📦 Building with .NET 8.0 LTS:"
dotnet build ConsoleApp.Net8.csproj
if [ $? -eq 0 ]; then
    echo "✅ .NET 8.0 build successful"
else
    echo "❌ .NET 8.0 build failed"
fi

echo ""
echo "📦 Building with .NET 9.0 STS:"
dotnet build ConsoleApp.Net9.csproj
if [ $? -eq 0 ]; then
    echo "✅ .NET 9.0 build successful"
else
    echo "❌ .NET 9.0 build failed"
fi

echo ""
echo "📦 Building with .NET 10.0 Preview:"
dotnet build ConsoleApp.csproj
if [ $? -eq 0 ]; then
    echo "✅ .NET 10.0 build successful"
else
    echo "❌ .NET 10.0 build failed"
fi

echo ""
echo "🎯 Running the full showcase with .NET 10.0:"
echo "============================================="
dotnet run --project ConsoleApp.csproj

echo ""
echo "📊 Version Summary:"
echo "- .NET 8.0: Long Term Support (LTS) - Production ready"
echo "- .NET 9.0: Standard Term Support (STS) - Latest features" 
echo "- .NET 10.0: Preview - Cutting edge development"
# Gilded Rose Refactoring Kata — C# / xUnit

My solution to the [Gilded Rose Refactoring Kata](https://github.com/emilybache/GildedRose-Refactoring-Kata) using C# and xUnit.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

## Project Structure

```
GildedRose-Refactoring-Kata/
├── GildedRose.sln
├── GildedRose/                  # Production code
│   ├── Item.cs                      # Untouched legacy class
│   ├── GildedRose.cs                # Entry point — delegates to updaters
│   └── Updaters/
│       ├── IItemUpdater.cs          # Shared contract
│       ├── NormalItemUpdater.cs
│       ├── AgedBrieUpdater.cs
│       ├── BackstagePassUpdater.cs
│       ├── SulfurasUpdater.cs
│       ├── ConjuredItemUpdater.cs
│       └── ItemUpdaterFactory.cs    # Routes items to the right updater
└── GildedRoseKata.Tests/            # xUnit test suite
    └── GildedRoseTest.cs
    └── ApprovalTest.cs
```

## How to Build and Run Tests

```bash
# Clone the repository
git clone https://github.com/HichamZerzour/gilded-rose-refactor.git
cd GildedRose-Refactoring-Kata

# Restore dependencies
dotnet restore

# Build
dotnet build

# Run all tests
dotnet test
```

Expected output:

```
Starting test execution, please wait...
  GildedRoseTests test net10.0 succeeded (0,4s)

Test summary: total: 20, failed: 0, succeeded: 20, skipped: 0, duration: 0,4s
```

## Design Decisions

### Strategy Pattern + Factory

The original `UpdateQuality()` method was a deeply nested block of conditionals that identified item types by string name comparisons. It was hard to read, impossible to extend safely, and had no tests.

The refactored solution applies the **Strategy Pattern**: each item type gets its own updater class implementing a shared `IItemUpdater` interface. An `ItemUpdaterFactory` maps item names to the correct updater, so `UpdateQuality()` becomes a clean three-line loop:

```csharp
foreach (var item in Items)
{
    ItemUpdaterFactory.For(item).Update(item);
}
```

This satisfies the **Open/Closed Principle**: adding a new item type requires only a new class and one factory entry — nothing existing changes.

### Tests First

Tests were written before refactoring to lock down existing behavior and provide a safety net. The Conjured item tests were written alongside the implementation as they cover new functionality.

### Conjured Items

The `ConjuredItemUpdater` degrades quality at twice the rate of a normal item (2/day before sell date, 4/day after). It follows the same structure as `NormalItemUpdater`, making the relationship between the two explicit.

### Item.cs Constraint

The `Item` class was not modified, as per the kata requirements.

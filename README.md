# MSFD Binary Search Catalog App

## Overview

This .NET Console application demonstrates the **Binary Search** algorithm by efficiently locating a target value within a **sorted** integer array. The project also compares the performance of Binary Search against Linear Search, highlighting the efficiency of divide-and-conquer algorithms when working with large datasets.

## Features

✅ Binary Search algorithm implementation  
✅ Linear Search algorithm for performance comparison  
✅ Searches a sorted integer array for a target value  
✅ Handles edge cases such as empty arrays and missing values  
✅ Performance benchmarking using `System.Diagnostics.Stopwatch`  
✅ Clean, beginner-friendly console application structure

## Getting Started

1. **Clone the repository**

   ```bash
   git clone https://github.com/boricua007/MSFD_BinarySearch_CatalogApp.git
   cd MSFD_BinarySearch_CatalogApp
   ```

2. **Restore packages**

   ```bash
   dotnet restore
   ```

3. **Run the application**

   ```bash
   dotnet run
   ```

## Project Structure

```text
MSFD_BinarySearch_CatalogApp/
|
|- Program.cs                  # Application entry point and test cases
|- Search.cs                   # Binary Search and Linear Search implementations
|- README.md
|- MSFD_BinarySearch_CatalogApp.csproj
```

## Algorithm Comparison

| Algorithm | Search Type | Requires Sorted Data | Best Case | Average Case | Worst Case | Space |
|-----------|-------------|----------------------|-----------|--------------|------------|-------|
| Binary Search | Divide and Conquer | Yes | O(1) | O(log n) | O(log n) | O(1) |
| Linear Search | Sequential | No | O(1) | O(n) | O(n) | O(1) |

## Application Workflow

| Step | Description |
|------|-------------|
| 1 | Search a sorted array using Binary Search |
| 2 | Verify the algorithm using a sample dataset |
| 3 | Test edge cases (empty array, duplicate values, missing target) |
| 4 | Compare Binary Search and Linear Search performance |
| 5 | Display the search results and execution times |

## Key Components

### Program Class

- Creates sample datasets
- Executes Binary Search against a sorted array
- Tests algorithm edge cases
- Benchmarks Binary Search and Linear Search using `Stopwatch`
- Displays search results and execution times

### Search Class

- Implements the Binary Search algorithm
- Implements the Linear Search algorithm
- Returns the index of the matching element
- Returns `-1` when the target value is not found

## Edge Case Testing

The application validates several common search scenarios:

- Empty array
- Duplicate values
- Target value not found
- Large sorted dataset performance

Example output:

```text
User ID 506 found at index 4.

Empty array test: -1
Duplicate values test: 2
Target not found test: -1

Binary Search Time: 0 ms
Linear Search Time: 2 ms
```

## Key Concepts Demonstrated

- Binary Search algorithm
- Linear Search algorithm
- Divide and Conquer strategy
- Arrays
- Loops
- Conditional statements
- Static methods
- Classes
- Console application development
- Performance benchmarking with `Stopwatch`
- Algorithm analysis
- Time and space complexity

## About

.NET 10 Console application built for the Microsoft Full Stack Developer course as part of the Full-Stack Certification track. This project demonstrates the Binary Search algorithm, compares its performance to Linear Search, and reinforces algorithm design, performance analysis, and computational complexity using C#.

## Author

**Daisy Viruet-Allen (boricua007)**  
GitHub: https://github.com/boricua007


using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        // Step 3: Test Binary Search with a Real-World Dataset
        int[] userIds = { 101, 203, 304, 405, 506, 607, 708, 809, 910 };
        int targetUserId = 506;

        // Call the BinarySearch method from the Search class
        int index = Search.BinarySearch(userIds, targetUserId);

        if (index != -1)
        {
            Console.WriteLine($"User ID {targetUserId} found at index {index}.");
        }
        else
        {
            Console.WriteLine($"User ID {targetUserId} not found in the array.");
        }

        Console.WriteLine();



        // Step 4: Handle Edge Cases
        int[] emptyArray = { };
        int[] duplicatesArray = { 101, 203, 304, 405, 506, 506, 607 };
        int targetNotFound = 999;

        // int emptyIndex = Search.BinarySearch(emptyArray, targetUserId);
        // Console.WriteLine(emptyIndex == -1 ? "User ID not found in empty array." : $"User ID found at index {emptyIndex} in empty array.");

        // int duplicateIndex = Search.BinarySearch(duplicatesArray, 506);
        // Console.WriteLine(duplicateIndex != -1 ? $"User ID 506 found at index {duplicateIndex} in duplicates array."  : "User ID 506 not found in duplicates array.");

        // int notFoundIndex = Search.BinarySearch(userIds, targetNotFound);
        // Console.WriteLine(notFoundIndex == -1 ? $"User ID {targetNotFound} not found in the array." : $"User ID {targetNotFound} found at index {notFoundIndex}.");

        Console.WriteLine($"Empty array test: {Search.BinarySearch(emptyArray, 101)}");
        Console.WriteLine($"Duplicate values test: {Search.BinarySearch(duplicatesArray, 304)}");
        Console.WriteLine($"Target not found test: {Search.BinarySearch(userIds, targetNotFound)}");

        Console.WriteLine();



        // Step 5: Compare Binary Search vs. Linear Search
        int[] largeDataset = new int[1_000_000];

        for (int i = 0; i < largeDataset.Length; i++)
        {
            largeDataset[i] = i + 1; // Fill the array with values from 1 to 1,000,000
        }

        int largeTarget = 999_999;

        Stopwatch stopwatch = new Stopwatch();

        // Measure Performance of Binary Search
        stopwatch.Start();
        Search.BinarySearch(largeDataset, largeTarget);
        stopwatch.Stop();

        Console.WriteLine($"Binary Search Time: {stopwatch.ElapsedMilliseconds} ms");


        // Measure Linear Search performance
        stopwatch.Restart();
        Search.LinearSearch(largeDataset, largeTarget);
        stopwatch.Stop();

        Console.WriteLine($"Linear Search Time: {stopwatch.ElapsedMilliseconds} ms");


    }
}

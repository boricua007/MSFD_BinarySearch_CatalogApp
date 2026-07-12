public class Search
{
    // Step 2: Implement the Binary Search Algorithm
    public static int BinarySearch(int[] array, int targetUserId)
    {
        int left = 0;
        int right = array.Length - 1;   // Index of the last element in the array

        // Perform binary search using iterative approach
        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            // Check if the target is present at mid
            if (array[mid] == targetUserId)
            {
                return mid; // Target found, return index
            }

            // If target is greater, ignore left half
            if (array[mid] < targetUserId)
            {
                left = mid + 1;
            }
            // If target is smaller, ignore right half
            else
            {
                right = mid - 1;
            }
        }

        // Target not found
        return -1;
    }



    // Step 5: Implement the Linear Search Algorithm
    public static int LinearSearch(int[] array, int target)
    {
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] == target)
                return i;
        }

        return -1;
    }
}
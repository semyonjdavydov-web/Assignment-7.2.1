// Assignment 7.2.1
// Implement Merge Sort on an unsorted array of numbers.
// Take the array input from the user.

// Problem: Take numbers from the user and sort them from lowest to highest using Merge Sort.

// Methodology: Use Merge Sort to divide the array into smaller sections.
// Find the middle of each section and recursively divide it into a left and right side.
// Then use the Merge method to put the sections back together in sorted order.


// Ask the user how many numbers they want to enter

Console.Write("How many numbers do you want to enter? ");

int size = Convert.ToInt32(Console.ReadLine());

// Create an array using the size entered by the user

int[] numbers = new int[size];

// Ask the user to enter each number and store it in the array

for (int i = 0; i < numbers.Length; i++)
{
    Console.Write("Enter number: ");

    numbers[i] = Convert.ToInt32(Console.ReadLine());
}

// Call Merge Sort using the first and last positions of the array

MergeSort(numbers, 0, numbers.Length - 1);

// Print the sorted array

Console.WriteLine("Sorted Array:");

for (int i = 0; i < numbers.Length; i++)
{
    Console.Write(numbers[i] + " ");
}


// Create Merge Sort method to divide the array into smaller sections

static void MergeSort(int[] numbers, int left, int right)
{
    // Continue dividing as long as the section has more than one number

    if (left < right)
    {
        // Find the middle position of the current section

        int middle = left + (right - left) / 2;

        // Use recursion to sort the left half

        MergeSort(numbers, left, middle);

        // Use recursion to sort the right half

        MergeSort(numbers, middle + 1, right);

        // Merge the two sorted halves back together

        Merge(numbers, left, middle, right);
    }
}


// Create Merge method to put the left and right sides back together in sorted order

static void Merge(int[] numbers, int left, int middle, int right)
{
    // Find the size of the left and right sections

    int leftSize = middle - left + 1;
    int rightSize = right - middle;

    // Create temporary arrays to hold the left and right sections

    int[] leftArray = new int[leftSize];
    int[] rightArray = new int[rightSize];

    // Copy the left section into the left temporary array

    for (int i = 0; i < leftSize; i++)
    {
        leftArray[i] = numbers[left + i];
    }

    // Copy the right section into the right temporary array

    for (int j = 0; j < rightSize; j++)
    {
        rightArray[j] = numbers[middle + 1 + j];
    }

    // Create counters starting at the beginning of the left and right arrays

    int leftIndex = 0;
    int rightIndex = 0;

    // Start at the current left position in the original array

    int current = left;

    // Compare the numbers from the left and right arrays

    while (leftIndex < leftSize && rightIndex < rightSize)
    {
        // If the left number is smaller, put it into the original array

        if (leftArray[leftIndex] <= rightArray[rightIndex])
        {
            numbers[current] = leftArray[leftIndex];

            leftIndex++;
        }
        else
        {
            // Otherwise put the right number into the original array

            numbers[current] = rightArray[rightIndex];

            rightIndex++;
        }

        // Move to the next position in the original array

        current++;
    }

    // Copy any numbers remaining in the left array

    while (leftIndex < leftSize)
    {
        numbers[current] = leftArray[leftIndex];

        leftIndex++;
        current++;
    }

    // Copy any numbers remaining in the right array

    while (rightIndex < rightSize)
    {
        numbers[current] = rightArray[rightIndex];

        rightIndex++;
        current++;
    }
}
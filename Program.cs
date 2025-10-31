
        // Create an array to hold 10 numbers
        int[] numbers = new int[10];
        Random random = new Random();

        //pick 10 random numbers between 1 and 100 and store them in the array
        for (int i = 0; i < 10; i++)
        {
            numbers[i] = random.Next(1, 101);
        }

        // Show all numbers
        Console.WriteLine("Numbers in the array:");
        for (int i = 0; i < 10; i++)
        {
            Console.Write(numbers[i] + " ");
        }
        Console.WriteLine(); // Move to a new line

        // Find the sum using a foreach loop
        int sum = 0;
        foreach (int n in numbers)
        {
            sum += n;
        }

        // Find the average
        double mean = (double)sum / 10;

        // Sort the array to find the median
        Array.Sort(numbers);

        // Find the median (average of middle two numbers)
        double median = (numbers[4] + numbers[5]) / 2.0;

        // Find the mode
        int mode = numbers[0];
        int modeCount = 1;

for (int i = 0; i < 10; i++)
{
    int count = 0;
    for (int j = 0; j < 10; j++)
    {
        if (numbers[j] == numbers[i])
        {
            count++;
        }
    }

    if (count > modeCount)
    {
        modeCount = count;
        mode = numbers[i];
    }
}

Console.WriteLine();
        // Show sorted numbers
        Console.WriteLine("Sorted numbers:");
        for (int i = 0; i < 10; i++)
        {
            Console.Write(numbers[i] + " ");
        }
Console.WriteLine();


// Show results
Console.WriteLine();
        Console.WriteLine("Results:");
        Console.WriteLine("Sum = " + sum);
        Console.WriteLine("Mean = " + mean);
        Console.WriteLine("Median = " + median);
        Console.WriteLine("Mode = " + mode);

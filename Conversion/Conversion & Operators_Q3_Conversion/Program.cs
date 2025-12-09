using System;

class Program
{
    static void Main()
    {
        TestAllParts();
    }

    static void Part1()
    {
        Console.WriteLine("=== Part 1: BMI Calculator (Metric) ===");

        Console.Write("Enter your height in meters: ");
        string? heightInput = Console.ReadLine();

        Console.Write("Enter your weight in kilograms: ");
        string? weightInput = Console.ReadLine();

        if (double.TryParse(heightInput, out double height) &&
            double.TryParse(weightInput, out double weight) &&
            height > 0 && weight > 0)
        {
            double bmi = weight / (height * height);
            Console.WriteLine($"Your BMI is {bmi:F1}");

            string category = GetBmiCategory(bmi);
            Console.WriteLine($"You are {category}");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter valid positive numbers.");
        }
    }

    static void Part2()
    {
        Console.WriteLine("\n=== Part 2: BMI Calculator (Imperial) ===");

        Console.Write("Enter your height in feet: ");
        string? feetInput = Console.ReadLine();

        Console.Write("Enter your height in inches: ");
        string? inchesInput = Console.ReadLine();

        Console.Write("Enter your weight in pounds: ");
        string? weightInput = Console.ReadLine();

        if (int.TryParse(feetInput, out int feet) &&
            int.TryParse(inchesInput, out int inches) &&
            double.TryParse(weightInput, out double weight) &&
            feet >= 0 && inches >= 0 && weight > 0)
        {
            int totalInches = (feet * 12) + inches;

            double bmi = (weight * 703) / (totalInches * totalInches);
            Console.WriteLine($"Your BMI is {bmi:F1}");

            string category = GetBmiCategory(bmi);
            Console.WriteLine($"You are {category}");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter valid numbers.");
        }
    }

    static void Part3()
    {
        Console.WriteLine("\n=== Part 3: Score Conversion ===");

        int playerScore = 100;
        Console.WriteLine($"Player's Score: {playerScore}");

        double scoreAsDouble = (double)playerScore;
        Console.WriteLine($"Player's Score with one decimal place: {scoreAsDouble:F1}");

        double scoreConverted = Convert.ToDouble(playerScore);
        Console.WriteLine($"Using Convert: {scoreConverted:F1}");

        Console.Write("\nEnter a score (integer): ");
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int customScore))
        {
            double customScoreDouble = customScore;
            Console.WriteLine($"Score as double: {customScoreDouble:F1}");
        }
    }

    static void Part4()
    {
        Console.WriteLine("\n=== Part 4: Health Percentage Conversion ===");

        double playerHealth = 0.75;
        Console.WriteLine($"Player's Health: {playerHealth}");

        int healthPercentage = (int)(playerHealth * 100);
        Console.WriteLine($"Player's Health as a percentage: {healthPercentage}%");

        double[] healthValues = { 0.5, 1.0, 0.25, 0.875 };
        foreach (double health in healthValues)
        {
            int percentage = (int)(health * 100);
            Console.WriteLine($"Health: {health:F3} -> {percentage}%");
        }

        Console.WriteLine("\nWith rounding:");
        double health2 = 0.755;
        int percentageRounded = (int)Math.Round(health2 * 100);
        Console.WriteLine($"Health: {health2} -> {percentageRounded}%");
    }

    static void Part5()
    {
        Console.WriteLine("\n=== Part 5: Coins Conversion ===");

        double playerCoins = 123.45;
        Console.WriteLine($"Player's Coins: {playerCoins}");

        int coinsAsInteger = (int)playerCoins;
        Console.WriteLine($"Player's Coins as an integer: {coinsAsInteger}");

        int coinsFloor = (int)Math.Floor(playerCoins);
        Console.WriteLine($"Using Math.Floor: {coinsFloor}");

        Console.WriteLine("\nDifferent rounding methods:");
        double coins = 123.78;
        Console.WriteLine($"Original: {coins}");
        Console.WriteLine($"Cast to int: {(int)coins}"); 
        Console.WriteLine($"Math.Floor: {Math.Floor(coins)}"); 
        Console.WriteLine($"Math.Ceiling: {Math.Ceiling(coins)}"); 
        Console.WriteLine($"Math.Round: {Math.Round(coins)}"); 
    }

    static void Part6()
    {
        Console.WriteLine("\n=== Part 6: Boolean to String Conversion ===");

        bool playerProgress = true;
        Console.WriteLine($"Player's Progress: {playerProgress}");

        string progressString = playerProgress ? "Completed" : "Incomplete";
        Console.WriteLine($"Player's Progress as a string: {progressString}");

        bool[] progressValues = { true, false, true, false };
        foreach (bool progress in progressValues)
        {
            string status;
            if (progress)
            {
                status = "Completed";
            }
            else
            {
                status = "Incomplete";
            }
            Console.WriteLine($"Progress: {progress} -> {status}");
        }

        Console.WriteLine("\nUsing switch expression:");
        foreach (bool progress in progressValues)
        {
            string status = progress switch
            {
                true => "Completed",
                false => "Incomplete"
            };
            Console.WriteLine($"Progress: {progress} -> {status}");
        }
    }

    static string GetBmiCategory(double bmi)
    {
        if (bmi < 18.5)
            return "Underweight";
        else if (bmi < 25)
            return "Normal";
        else if (bmi < 30)
            return "Overweight";
        else
            return "Obese";
    }

    static void TestAllParts()
    {
        Console.WriteLine("Testing all parts sequentially:\n");

        // Test Part 1 with sample data
        Console.WriteLine("--- Testing Part 1 ---");
        double testHeight = 1.75;
        double testWeight = 68;
        double testBmi = testWeight / (testHeight * testHeight);
        Console.WriteLine($"Height: {testHeight}m, Weight: {testWeight}kg");
        Console.WriteLine($"BMI: {testBmi:F1}");
        Console.WriteLine($"Category: {GetBmiCategory(testBmi)}");

        // Test Part 2 with sample data
        Console.WriteLine("\n--- Testing Part 2 ---");
        int feet = 5;
        int inches = 9;
        double pounds = 150;
        int totalInches = (feet * 12) + inches;
        double imperialBmi = (pounds * 703) / (totalInches * totalInches);
        Console.WriteLine($"Height: {feet}ft {inches}in, Weight: {pounds}lbs");
        Console.WriteLine($"BMI: {imperialBmi:F1}");
        Console.WriteLine($"Category: {GetBmiCategory(imperialBmi)}");

        // Test Part 3
        Console.WriteLine("\n--- Testing Part 3 ---");
        int score = 100;
        double scoreDouble = score;
        Console.WriteLine($"Integer score: {score}");
        Console.WriteLine($"Double score: {scoreDouble:F1}");

        // Test Part 4
        Console.WriteLine("\n--- Testing Part 4 ---");
        double health = 0.75;
        int healthPercent = (int)(health * 100);
        Console.WriteLine($"Health: {health}");
        Console.WriteLine($"Percentage: {healthPercent}%");

        // Test Part 5
        Console.WriteLine("\n--- Testing Part 5 ---");
        double coins = 123.45;
        int coinsInt = (int)coins;
        Console.WriteLine($"Double coins: {coins}");
        Console.WriteLine($"Integer coins: {coinsInt}");

        // Test Part 6
        Console.WriteLine("\n--- Testing Part 6 ---");
        bool progress = true;
        string progressStr = progress ? "Completed" : "Incomplete";
        Console.WriteLine($"Boolean progress: {progress}");
        Console.WriteLine($"String progress: {progressStr}");

        Console.WriteLine("\nAll tests completed!");
    }
}
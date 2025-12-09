
class Program
{
    static void Main()
    {
        Console.WriteLine("=== Exception Handling in C# ===\n");

        // Part 1: Division with exception handling
        Console.WriteLine("Part 1: Division of Two Numbers");
        Console.WriteLine("---------------------------------");
        DivideNumbers();

        Console.WriteLine("\nPress Enter to continue to Part 2...");
        Console.ReadLine();

        // Part 2: String to integer conversion
        Console.WriteLine("\nPart 2: String to Integer Conversion");
        Console.WriteLine("--------------------------------------");
        ConvertStringToInt();

        Console.WriteLine("\nPress Enter to continue to Part 3...");
        Console.ReadLine();

        // Part 3: Division method with exception handling
        Console.WriteLine("\nPart 3: Division Method with Exception Handling");
        Console.WriteLine("------------------------------------------------");
        TestDivisionMethod();

        Console.WriteLine("\nPress Enter to continue to Part 4...");
        Console.ReadLine();

        // Part 4: String to uppercase with null handling
        Console.WriteLine("\nPart 4: String to Uppercase with Null Handling");
        Console.WriteLine("------------------------------------------------");
        TestUppercaseMethod();

        Console.WriteLine("\nProgram completed. Press Enter to exit...");
        Console.ReadLine();
    }

    // ===== PART 1 =====
    static void DivideNumbers()
    {
        try
        {
            Console.Write("Enter the first number: ");
            string? input1 = Console.ReadLine();

            Console.Write("Enter the second number: ");
            string? input2 = Console.ReadLine();

            if (!double.TryParse(input1, out double num1))
            {
                throw new FormatException($"Invalid input: '{input1}' is not a valid number.");
            }

            if (!double.TryParse(input2, out double num2))
            {
                throw new FormatException($"Invalid input: '{input2}' is not a valid number.");
            }

            if (num2 == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero.");
            }

            double result = num1 / num2;
            Console.WriteLine($"Result: {num1} ÷ {num2} = {result:F2}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Format Error: {ex.Message}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"Division Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected Error: {ex.Message}");
        }
    }

    // ===== PART 2 =====
    static void ConvertStringToInt()
    {
        try
        {
            Console.Write("Enter a number to convert to integer: ");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int number))
            {
                throw new FormatException($"Cannot convert '{input}' to an integer. Please enter a valid integer.");
            }

            Console.WriteLine($"Successfully converted to integer: {number}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected Error: {ex.Message}");
        }
    }

    // ===== PART 3 =====
    static double DivideTwoNumbers(double numerator, double denominator)
    {
        if (denominator == 0)
        {
            throw new DivideByZeroException("Denominator cannot be zero.");
        }
        return numerator / denominator;
    }

    static void TestDivisionMethod()
    {
        try
        {
            Console.Write("Enter numerator: ");
            string? input1 = Console.ReadLine();

            Console.Write("Enter denominator: ");
            string? input2 = Console.ReadLine();

            if (!double.TryParse(input1, out double num1))
            {
                Console.WriteLine($"Invalid input for numerator: '{input1}'");
                return;
            }

            if (!double.TryParse(input2, out double num2))
            {
                Console.WriteLine($"Invalid input for denominator: '{input2}'");
                return;
            }

            double result = DivideTwoNumbers(num1, num2);
            Console.WriteLine($"Result of division: {num1} ÷ {num2} = {result:F2}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"Division Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected Error: {ex.Message}");
        }
    }

    // ===== PART 4 =====
    static string ConvertToUppercase(string input)
    {
        if (input == null)
        {
            throw new NullReferenceException("Input string cannot be null.");
        }

        return input.ToUpper();
    }

    static void TestUppercaseMethod()
    {
        Console.WriteLine("Testing ConvertToUppercase method:");
        Console.WriteLine("----------------------------------");

        // Test 1: Normal string
        Console.WriteLine("Test 1: Normal string");
        try
        {
            string result1 = ConvertToUppercase("hello world");
            Console.WriteLine($"Input: 'hello world' -> Result: '{result1}'");
        }
        catch (NullReferenceException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        // Test 2: Empty string
        Console.WriteLine("\nTest 2: Empty string");
        try
        {
            string result2 = ConvertToUppercase("");
            Console.WriteLine($"Input: '' (empty) -> Result: '{result2}'");
        }
        catch (NullReferenceException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        // Test 3: Null string (this will throw an exception)
        Console.WriteLine("\nTest 3: Null string");
        try
        {
            string? nullString = null;
            string result3 = ConvertToUppercase(nullString!);
            Console.WriteLine($"Input: null -> Result: '{result3}'");
        }
        catch (NullReferenceException ex)
        {
            Console.WriteLine($"Null Reference Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected Error: {ex.Message}");
        }

        // Test 4: User input
        Console.WriteLine("\nTest 4: User input");
        try
        {
            Console.Write("Enter a string to convert to uppercase: ");
            string? userInput = Console.ReadLine();

            if (userInput == null)
            {
                Console.WriteLine("No input received (null).");
                return;
            }

            string result4 = ConvertToUppercase(userInput);
            Console.WriteLine($"Result: '{result4}'");
        }
        catch (NullReferenceException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
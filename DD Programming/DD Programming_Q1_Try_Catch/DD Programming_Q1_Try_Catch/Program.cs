
class ExceptionHandlingProgram
{
    static void Main()
    {
        Console.WriteLine("=== Question 1: Division with Exception Handling ===");
        HandleDivision();
        Console.WriteLine();

        Console.WriteLine("=== Question 2: String to Integer Conversion ===");
        ConvertStringToInteger();
        Console.WriteLine();

        Console.WriteLine("=== Question 3: File Operations ===");
        OpenFile();
        Console.WriteLine();

        Console.WriteLine("=== Question 4: User Input Handling ===");
        ReadUserInput();
        Console.WriteLine();

        Console.WriteLine("=== Question 5: Calculation with Exception Handling ===");
        PerformCalculation();
    }

    // Question 1: Division with Exception Handling
    static void HandleDivision()
    {
        try
        {
            int numerator = 10;
            int denominator = 0;
            int result = numerator / denominator;
            Console.WriteLine($"Result: {result}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"DivideByZeroException caught: {ex.Message}");
        }
        catch (ArithmeticException ex)
        {
            Console.WriteLine($"ArithmeticException caught: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Division operation attempted.");
        }
    }

    // Question 2: String to Integer Conversion
    static void ConvertStringToInteger()
    {
        string input = "abc";

        try
        {
            int number = Convert.ToInt32(input);
            Console.WriteLine($"Converted number: {number}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"FormatException caught: {ex.Message}");
            Console.WriteLine("Cannot convert 'abc' to an integer.");
        }
        catch (OverflowException ex)
        {
            Console.WriteLine($"OverflowException caught: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Conversion attempt completed.");
        }
    }

    // Question 3: File Operations
    static void OpenFile()
    {
        string filePath = "non_existent_file.txt";

        try
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                string content = reader.ReadToEnd();
                Console.WriteLine($"File content: {content}");
            }
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"FileNotFoundException caught: {ex.Message}");
            Console.WriteLine($"The file '{filePath}' was not found.");
        }
        catch (DirectoryNotFoundException ex)
        {
            Console.WriteLine($"DirectoryNotFoundException caught: {ex.Message}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"IOException caught: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("File operation attempt completed.");
        }
    }

    // Question 4: User Input Handling
    static void ReadUserInput()
    {
        try
        {
            Console.Write("Enter an integer: ");
            string? input = Console.ReadLine();

            // Handle null input
            if (string.IsNullOrEmpty(input))
            {
                throw new FormatException("No input provided. Please enter a valid integer.");
            }

            if (int.TryParse(input, out int number))
            {
                Console.WriteLine($"You entered: {number}");
            }
            else
            {
                throw new FormatException("Invalid input. Please enter a valid integer.");
            }
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"FormatException caught: {ex.Message}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"IOException caught: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"General Exception caught: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("User input handling completed.");
        }
    }

    // Question 5: Calculation with Exception Handling
    static void PerformCalculation()
    {
        try
        {
            Console.WriteLine("Performing a complex calculation...");

            int maxValue = int.MaxValue;
            int overflowResult = checked(maxValue + 1); 
            Console.WriteLine($"Calculation result: {overflowResult}");
        }
        catch (OverflowException ex)
        {
            Console.WriteLine($"OverflowException caught: {ex.Message}");
            Console.WriteLine("Calculation resulted in an overflow.");
        }
        catch (ArithmeticException ex)
        {
            Console.WriteLine($"ArithmeticException caught: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Calculation attempt completed.");
        }

        // Another example with different exception
        Console.WriteLine("\nAnother calculation example:");
        try
        {
            object? nullObj = null;

            // Check for null before dereferencing
            if (nullObj is null)
            {
                // Option 1: Handle null case directly
                Console.WriteLine("Cannot perform calculation on null object.");
                throw new NullReferenceException("Object reference not set to an instance of an object.");
            }
            else
            {
                // Option 2: Safe dereferencing
                string? result = nullObj.ToString();
                if (result is not null)
                {
                    Console.WriteLine($"Result: {result}");
                }
                else
                {
                    Console.WriteLine("Result is null.");
                }
            }
        }
        catch (NullReferenceException ex)
        {
            Console.WriteLine($"NullReferenceException caught: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception caught: {ex.Message}");
        }
    }
}
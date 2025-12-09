using System;

Console.WriteLine("\n=== Math Class Examples ===\n");

// Part 1: Minimum of two numbers
Console.WriteLine("Part 1: Minimum of Two Numbers");
Console.Write("Enter the first number: ");
int num1a = Convert.ToInt32(Console.ReadLine());
Console.Write("Enter the second number: ");
int num1b = Convert.ToInt32(Console.ReadLine());
int minResult = Math.Min(num1a, num1b);
Console.WriteLine($"The minimum of {num1a} and {num1b} is {minResult}");

// Part 2: Maximum of two numbers
Console.WriteLine("\nPart 2: Maximum of Two Numbers");
Console.Write("Enter the first number: ");
int num2a = Convert.ToInt32(Console.ReadLine());
Console.Write("Enter the second number: ");
int num2b = Convert.ToInt32(Console.ReadLine());
int maxResult = Math.Max(num2a, num2b);
Console.WriteLine($"The maximum of {num2a} and {num2b} is {maxResult}");

// Part 3: Square root
Console.WriteLine("\nPart 3: Square Root");
Console.Write("Enter a number: ");
double num3 = Convert.ToDouble(Console.ReadLine());
double sqrtResult = Math.Sqrt(num3);
Console.WriteLine($"The square root of {num3} is {sqrtResult}");

// Part 4: Absolute value
Console.WriteLine("\nPart 4: Absolute Value");
Console.Write("Enter a number: ");
double num4 = Convert.ToDouble(Console.ReadLine());
double absResult = Math.Abs(num4);
Console.WriteLine($"The absolute value of {num4} is {absResult}");

// Part 5: Power
Console.WriteLine("\nPart 5: Power Calculation");
Console.Write("Enter the base number: ");
double baseNum = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter the exponent: ");
double exponent = Convert.ToDouble(Console.ReadLine());
double powResult = Math.Pow(baseNum, exponent);
Console.WriteLine($"{baseNum} raised to the power of {exponent} is {powResult}");

// Part 6: Rounding
Console.WriteLine("\nPart 6: Rounding to Nearest Integer");
Console.Write("Enter a number: ");
double num6 = Convert.ToDouble(Console.ReadLine());
double roundResult = Math.Round(num6);
Console.WriteLine($"{num6} rounded to the nearest integer is {roundResult}");

// Part 7: Ceiling
Console.WriteLine("\nPart 7: Ceiling (Smallest integer ≥ number)");
Console.Write("Enter a number: ");
double num7 = Convert.ToDouble(Console.ReadLine());
double ceilingResult = Math.Ceiling(num7);
Console.WriteLine($"The smallest integer greater than or equal to {num7} is {ceilingResult}");

// Part 8: Floor
Console.WriteLine("\nPart 8: Floor (Largest integer ≤ number)");
Console.Write("Enter a number: ");
double num8 = Convert.ToDouble(Console.ReadLine());
double floorResult = Math.Floor(num8);
Console.WriteLine($"The largest integer less than or equal to {num8} is {floorResult}");

// Part 9: Exponential
Console.WriteLine("\nPart 9: Exponential (e^x)");
Console.Write("Enter a number: ");
double num9 = Convert.ToDouble(Console.ReadLine());
double expResult = Math.Exp(num9);
Console.WriteLine($"e raised to the power of {num9} is {expResult}");

// Part 10: Natural Logarithm
Console.WriteLine("\nPart 10: Natural Logarithm");
Console.Write("Enter a number: ");
double num10 = Convert.ToDouble(Console.ReadLine());
double logResult = Math.Log(num10);
Console.WriteLine($"The natural logarithm of {num10} is {logResult}");

// Part 11: Random number (Note: Math class doesn't have Random method for this)
Console.WriteLine("\nPart 11: Random Number between 1 and 100");
Random random = new Random();
int randomNumber = random.Next(1, 101); 
Console.WriteLine($"A random number between 1 and 100 is {randomNumber}");

// Alternative using Math class with Random object
Console.WriteLine("\nAlternative using Math with Random:");
double randomDouble = random.NextDouble() * 100; 
int randomInt = (int)Math.Floor(randomDouble) + 1; 
Console.WriteLine($"Random number using Math.Floor: {randomInt}");

// Additional Math examples
Console.WriteLine("\n=== Additional Math Examples ===");

// Trigonometric functions
Console.WriteLine("\nTrigonometric Functions:");
double angle = 45; // in degrees
double radians = angle * Math.PI / 180;
Console.WriteLine($"Sin({angle}°) = {Math.Sin(radians):F4}");
Console.WriteLine($"Cos({angle}°) = {Math.Cos(radians):F4}");
Console.WriteLine($"Tan({angle}°) = {Math.Tan(radians):F4}");

// Math constants
Console.WriteLine("\nMath Constants:");
Console.WriteLine($"PI = {Math.PI}");
Console.WriteLine($"E = {Math.E}");

// Sign function
Console.WriteLine("\nSign Function:");
Console.Write("Enter a number to check its sign: ");
double signNum = Convert.ToDouble(Console.ReadLine());
int sign = Math.Sign(signNum);
Console.WriteLine($"Sign of {signNum} is {sign} (Negative: -1, Zero: 0, Positive: 1)");

// Truncate (remove decimal part)
Console.WriteLine("\nTruncate Function:");
Console.Write("Enter a decimal number: ");
double truncNum = Convert.ToDouble(Console.ReadLine());
double truncResult = Math.Truncate(truncNum);
Console.WriteLine($"Truncated value of {truncNum} is {truncResult}");

// Multiple random numbers
Console.WriteLine("\nMultiple Random Numbers:");
Console.Write("How many random numbers do you want? ");
int count = Convert.ToInt32(Console.ReadLine());
Random rng = new Random();
Console.Write("Random numbers: ");
for (int i = 0; i < count; i++)
{
    Console.Write(rng.Next(1, 101) + " ");
}
Console.WriteLine();

// Complete calculation example
Console.WriteLine("\n=== Complete Calculation Example ===");
Console.WriteLine("Calculating the distance between two points (x1,y1) and (x2,y2)");
Console.Write("Enter x1: ");
double x1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter y1: ");
double y1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter x2: ");
double x2 = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter y2: ");
double y2 = Convert.ToDouble(Console.ReadLine());

// Distance formula: sqrt((x2-x1)^2 + (y2-y1)^2)
double distance = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
Console.WriteLine($"Distance between ({x1},{y1}) and ({x2},{y2}) is {distance:F2}");

// Rounding with different modes
Console.WriteLine("\n=== Rounding Examples ===");
double value = 3.5;
Console.WriteLine($"Value: {value}");
Console.WriteLine($"Math.Round({value}) = {Math.Round(value)}");
Console.WriteLine($"Math.Round({value}, MidpointRounding.AwayFromZero) = {Math.Round(value, MidpointRounding.AwayFromZero)}");
Console.WriteLine($"Math.Round({value}, MidpointRounding.ToEven) = {Math.Round(value, MidpointRounding.ToEven)}");
Console.WriteLine($"Math.Ceiling({value}) = {Math.Ceiling(value)}");
Console.WriteLine($"Math.Floor({value}) = {Math.Floor(value)}");
Console.WriteLine($"Math.Truncate({value}) = {Math.Truncate(value)}");
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("===== DATE AND TIME OPERATIONS =====");

        RunAllParts();
    }

    static void RunAllParts()
    {
        Console.WriteLine("Running all date/time operations...\n");

        // Part 1 with test data
        Console.WriteLine("=== Part 1: Add/Subtract Days ===");
        DateTime testDate = new DateTime(2020, 10, 12);
        int testDays = 5;
        Console.WriteLine($"Test Date: {testDate:dd/MM/yyyy}");
        Console.WriteLine($"Days to add/subtract: {testDays}");
        Console.WriteLine($"Date after {testDays} days: {testDate.AddDays(testDays):dd/MM/yyyy}");
        Console.WriteLine($"Date before {testDays} days: {testDate.AddDays(-testDays):dd/MM/yyyy}");

        // Part 2 with test data
        Console.WriteLine("\n=== Part 2: Calculate Age ===");
        DateTime dob = new DateTime(1990, 10, 12);
        DateTime today = new DateTime(2020, 12, 3);


        int years = today.Year - dob.Year;
        int months = today.Month - dob.Month;
        int days = today.Day - dob.Day;

   
        if (days < 0)
        {
            months--;

            DateTime previousMonth = today.AddMonths(-1);
            days += DateTime.DaysInMonth(previousMonth.Year, previousMonth.Month);
        }

        if (months < 0)
        {
            years--;
            months += 12;
        }

        Console.WriteLine($"Date of Birth: {dob:dd/MM/yyyy}");
        Console.WriteLine($"Today's Date: {today:dd/MM/yyyy}");
        Console.WriteLine($"Age: {years} years, {months} months, {days} days");

        // Part 3 with test data
        Console.WriteLine("\n=== Part 3: Date Difference ===");
        DateTime date1 = new DateTime(2020, 10, 12);
        DateTime date2 = new DateTime(2020, 10, 16);
        TimeSpan diff = date2 - date1;
        Console.WriteLine($"First Date: {date1:dd/MM/yyyy}");
        Console.WriteLine($"Second Date: {date2:dd/MM/yyyy}");
        Console.WriteLine($"Difference: {diff.Days} days");

        // Part 4 with test data
        Console.WriteLine("\n=== Part 4: Convert Days ===");
        int totalDays = 1329;
        int years4 = totalDays / 365;
        int remainingDays = totalDays % 365;
        int weeks = remainingDays / 7;
        int days4 = remainingDays % 7;
        Console.WriteLine($"Total days: {totalDays}");
        Console.WriteLine($"Years: {years4}");
        Console.WriteLine($"Weeks: {weeks}");
        Console.WriteLine($"Days: {days4}");

        // Part 5 with test data
        Console.WriteLine("\n=== Part 5: Day Name ===");
        int dayNumber = 4;
        string[] daysOfWeek = { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
        Console.WriteLine($"Day number: {dayNumber}");
        Console.WriteLine($"Day name: {daysOfWeek[dayNumber - 1]}");

        // Part 6
        Console.WriteLine("\n=== Part 6: Current Date ===");
        DateTime currentDate = DateTime.Today;
        Console.WriteLine($"Current date: {currentDate:dd/MM/yyyy}");

        // Part 7
        Console.WriteLine("\n=== Part 7: Current Date and Time ===");
        DateTime currentDateTime = DateTime.Now;
        Console.WriteLine($"Current date and time: {currentDateTime:dd/MM/yyyy HH:mm:ss}");

        Console.WriteLine("\n===== ALL TESTS COMPLETED =====");
    }

    static void Part1()
    {
        Console.WriteLine("\n=== Part 1: Add/Subtract Days ===");

        Console.Write("Enter the date (dd/mm/yyyy): ");
        string? dateInput = Console.ReadLine();

        Console.Write("Enter the number of days to add or subtract: ");
        string? daysInput = Console.ReadLine();

        if (DateTime.TryParse(dateInput, out DateTime date) &&
            int.TryParse(daysInput, out int days))
        {
            DateTime dateAfter = date.AddDays(days);
            DateTime dateBefore = date.AddDays(-days);

            Console.WriteLine($"\nOriginal date: {date:dd/MM/yyyy}");
            Console.WriteLine($"Date after {days} days: {dateAfter:dd/MM/yyyy}");
            Console.WriteLine($"Date before {days} days: {dateBefore:dd/MM/yyyy}");
        }
        else
        {
            Console.WriteLine("Invalid input.");
        }
    }

    static void Part2()
    {
        Console.WriteLine("\n=== Part 2: Calculate Age ===");

        Console.Write("Enter your date of birth (dd/mm/yyyy): ");
        string? dobInput = Console.ReadLine();

        if (DateTime.TryParse(dobInput, out DateTime dob))
        {
            DateTime today = DateTime.Today;

            int years = today.Year - dob.Year;
            int months = today.Month - dob.Month;
            int days = today.Day - dob.Day;

            if (days < 0)
            {
                months--;
                DateTime previousMonth = today.AddMonths(-1);
                days += DateTime.DaysInMonth(previousMonth.Year, previousMonth.Month);
            }

            if (months < 0)
            {
                years--;
                months += 12;
            }

            Console.WriteLine($"\nDate of Birth: {dob:dd/MM/yyyy}");
            Console.WriteLine($"Today's Date: {today:dd/MM/yyyy}");
            Console.WriteLine($"You are {years} years, {months} months, {days} days old");
        }
        else
        {
            Console.WriteLine("Invalid date format.");
        }
    }

    static void Part3()
    {
        Console.WriteLine("\n=== Part 3: Difference Between Two Dates ===");

        Console.Write("Enter the first date (dd/mm/yyyy): ");
        string? date1Input = Console.ReadLine();

        Console.Write("Enter the second date (dd/mm/yyyy): ");
        string? date2Input = Console.ReadLine();

        if (DateTime.TryParse(date1Input, out DateTime date1) &&
            DateTime.TryParse(date2Input, out DateTime date2))
        {
            if (date2 < date1)
            {
                DateTime temp = date1;
                date1 = date2;
                date2 = temp;
            }

            TimeSpan difference = date2 - date1;

            Console.WriteLine($"\nFirst Date: {date1:dd/MM/yyyy}");
            Console.WriteLine($"Second Date: {date2:dd/MM/yyyy}");
            Console.WriteLine($"\nThe difference between two dates is: {difference.Days} days");
        }
        else
        {
            Console.WriteLine("Invalid date format.");
        }
    }

    static void Part4()
    {
        Console.WriteLine("\n=== Part 4: Convert Days to Years, Weeks, Days ===");

        Console.Write("Enter the number of days: ");
        string? daysInput = Console.ReadLine();

        if (int.TryParse(daysInput, out int totalDays) && totalDays >= 0)
        {
            int years = totalDays / 365;
            int remainingDays = totalDays % 365;
            int weeks = remainingDays / 7;
            int days = remainingDays % 7;

            Console.WriteLine($"\nTotal days: {totalDays}");
            Console.WriteLine($"Years: {years}");
            Console.WriteLine($"Weeks: {weeks}");
            Console.WriteLine($"Days: {days}");
        }
        else
        {
            Console.WriteLine("Invalid input.");
        }
    }

    static void Part5()
    {
        Console.WriteLine("\n=== Part 5: Day Name of Week ===");

        Console.Write("Enter the number of day (1-7): ");
        string? dayNumberInput = Console.ReadLine();

        if (int.TryParse(dayNumberInput, out int dayNumber) && dayNumber >= 1 && dayNumber <= 7)
        {
            string[] daysOfWeek = { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
            Console.WriteLine($"\nDay {dayNumber} is: {daysOfWeek[dayNumber - 1]}");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a number between 1 and 7.");
        }
    }

    static void Part6()
    {
        Console.WriteLine("\n=== Part 6: Current Date ===");

        DateTime currentDate = DateTime.Today;
        Console.WriteLine($"The current date is: {currentDate:dd/MM/yyyy}");
    }

    static void Part7()
    {
        Console.WriteLine("\n=== Part 7: Current Date and Time ===");

        DateTime currentDateTime = DateTime.Now;
        Console.WriteLine($"The current date and time is: {currentDateTime:dd/MM/yyyy HH:mm:ss}");
    }
}
using System;
using System.Globalization;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Select a program to run:");
        Console.WriteLine("1. Telephone Directory");
        Console.WriteLine("2. Library Loan");
        Console.Write("Enter your choice (1 or 2): ");
        string? choice = Console.ReadLine();

        if (choice == "1")
        {
            RunTelephoneDirectory();
        }
        else if (choice == "2")
        {
            RunLibraryLoan();
        }
        else
        {
            Console.WriteLine("Invalid choice. Please run the program again.");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    static void RunTelephoneDirectory()
    {
        Console.WriteLine("\n=== TELEPHONE DIRECTORY ===\n");

        // Step 1: Define the file path for PhoneDirectory.csv
        string filePath = "PhoneDirectory.csv";

        // Step 2: Check if the file exists, if not, create it and add header
        if (!File.Exists(filePath))
        {
            using (StreamWriter sw = File.CreateText(filePath))
            {
                sw.WriteLine("Name,Phone Number");
            }
        }

        // Step 3: Prompt the user to enter names and phone numbers
        int recordCount = 0;

        Console.WriteLine("Enter contact information (enter 'Exit' as name to stop):\n");

        while (true)
        {
            Console.Write("Enter name (or 'Exit' to quit): ");
            string? inputName = Console.ReadLine();


            if (string.IsNullOrWhiteSpace(inputName) || inputName.ToLower() == "exit")
                break;

            Console.Write("Enter phone number: ");
            string? inputPhoneNumber = Console.ReadLine();


            if (string.IsNullOrWhiteSpace(inputPhoneNumber))
            {
                Console.WriteLine("Phone number cannot be empty. Contact not saved.\n");
                continue;
            }

            // Step 4: Append the input to the CSV file
            using (StreamWriter sw = File.AppendText(filePath))
            {
                sw.WriteLine($"{inputName},{inputPhoneNumber}");
            }

            recordCount++;
            Console.WriteLine("Contact added successfully!\n");
        }

        // Step 5: Display the number of records appended to the file
        Console.WriteLine($"\nNumber of records appended: {recordCount}");

        // Step 6: Explain file properties
        Console.WriteLine("\n=== FILE PROPERTIES ===");
        Console.WriteLine("Difference between 'Copy Always' and 'Copy if Newer':");
        Console.WriteLine("- 'Copy Always': The file is always copied from the project folder to the output directory");
        Console.WriteLine("  every time you build the project, overwriting any existing file in the output directory.");
        Console.WriteLine("- 'Copy if Newer': The file is only copied if it's newer than the file in the output directory");
        Console.WriteLine("  or if the file doesn't exist in the output directory.");
        Console.WriteLine("\nTo set these properties in Visual Studio:");
        Console.WriteLine("1. Right-click on the file in Solution Explorer");
        Console.WriteLine("2. Select 'Properties'");
        Console.WriteLine("3. Set 'Copy to Output Directory' to your preferred option");
    }

    static void RunLibraryLoan()
    {
        Console.WriteLine("\n=== LIBRARY LOAN ===\n");

        string inputFile = "loaninfo.csv";
        string outputFile = "overdueinfo.csv";


        try
        {

            if (!File.Exists(inputFile))
            {
                Console.WriteLine($"Error: File '{inputFile}' not found.");
                Console.WriteLine("Please create loaninfo.csv with the following format:");
                Console.WriteLine("Book ID,Borrower ID,Date Borrowed,Date Returned");
                Console.WriteLine("Example: 123456,789012,15/3/2023,25/3/2023");
                return;
            }

            string[] lines = File.ReadAllLines(inputFile);


            using (StreamWriter sw = new StreamWriter(outputFile))
            {

                Console.WriteLine("{0,-10} {1,-12} {2,-15} {3,-15} {4,-12} {5,-13} {6,-8}",
                    "Book ID", "Borrower ID", "Date Borrowed", "Date Returned", "Days Loaned", "Days Overdue", "Fine");
                Console.WriteLine(new string('-', 90));


                sw.WriteLine("Book ID,Borrower ID,Days Overdue,Fine");

                int totalRecords = 0;
                int overdueRecords = 0;

       
                for (int i = 1; i < lines.Length; i++)
                {
     
                    if (string.IsNullOrWhiteSpace(lines[i]))
                        continue;

        
                    string[] parts = lines[i].Split(',');

 
                    if (parts.Length < 4)
                    {
                        Console.WriteLine($"Skipping invalid line {i}: {lines[i]}");
                        continue;
                    }

                    string bookID = parts[0].Trim();
                    string borrowerID = parts[1].Trim();

                    if (!DateTime.TryParseExact(parts[2].Trim(), "d/M/yyyy",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateBorrowed))
                    {
                        Console.WriteLine($"Skipping line {i}: Invalid Date Borrowed format: {parts[2]}");
                        continue;
                    }

                    if (!DateTime.TryParseExact(parts[3].Trim(), "d/M/yyyy",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateReturned))
                    {
                        Console.WriteLine($"Skipping line {i}: Invalid Date Returned format: {parts[3]}");
                        continue;
                    }

       
                    if (dateReturned < dateBorrowed)
                    {
                        Console.WriteLine($"Skipping line {i}: Return date {dateReturned:yyyy-MM-dd} is before borrow date {dateBorrowed:yyyy-MM-dd}");
                        continue;
                    }

      
                    int daysLoaned = (int)(dateReturned - dateBorrowed).TotalDays;

      
                    int daysOverdue = Math.Max(daysLoaned - 14, 0);
                    double fine = daysOverdue * 0.5;

         
                    Console.WriteLine($"{bookID,-10} {borrowerID,-12} {dateBorrowed.ToString("yyyy-MM-dd"),-15} {dateReturned.ToString("yyyy-MM-dd"),-15} {daysLoaned,-12} {daysOverdue,-13} ${fine,-8:F2}");

    
                    if (daysOverdue > 0)
                    {
                        sw.WriteLine($"{bookID},{borrowerID},{daysOverdue},${fine:F2}");
                        overdueRecords++;
                    }

                    totalRecords++;
                }

                Console.WriteLine(new string('-', 90));
                Console.WriteLine($"\nTotal records processed: {totalRecords}");
                Console.WriteLine($"Overdue records found: {overdueRecords}");
                Console.WriteLine($"Output saved to: {outputFile}");

                if (totalRecords == 0)
                {
                    Console.WriteLine("Warning: No records were processed. Check the CSV file format.");
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"An error occurred: {e.Message}");
            Console.WriteLine(e.StackTrace);
        }
    }
}
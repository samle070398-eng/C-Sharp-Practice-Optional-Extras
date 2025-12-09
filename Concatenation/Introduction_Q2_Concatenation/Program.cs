
Console.WriteLine("\n=== Complete Player Profile System ===");


string? firstName;
do
{
    Console.Write("Enter first name: ");
    firstName = Console.ReadLine();
} while (string.IsNullOrWhiteSpace(firstName));

string? lastName;
do
{
    Console.Write("Enter last name: ");
    lastName = Console.ReadLine();
} while (string.IsNullOrWhiteSpace(lastName));


Console.Write("Enter clan name (optional, press Enter to skip): ");
string? clanName = Console.ReadLine();
if (string.IsNullOrWhiteSpace(clanName))
{
    clanName = "NoClan";
}


int playerNumber;
while (true)
{
    Console.Write("Enter player number (1-9999): ");
    string? numberInput = Console.ReadLine();

    if (int.TryParse(numberInput, out playerNumber) && playerNumber >= 1 && playerNumber <= 9999)
    {
        break;
    }
    Console.WriteLine("Invalid input. Please enter a number between 1 and 9999.");
}


string profile1 = firstName + " " + lastName + " [" + clanName + "] #" + playerNumber;
string profile2 = $"{firstName} {lastName} [{clanName}] #{playerNumber}";

Console.WriteLine("\n=== Player Profile Created ===");
Console.WriteLine("Profile: " + profile1);
Console.WriteLine($"Alternative format: {firstName} \"{clanName}\" {lastName} #{playerNumber}");


Console.WriteLine("\n=== Additional Info ===");
string username = firstName.ToLower() + "." + lastName.ToLower();
Console.WriteLine("Username: " + username);
Console.WriteLine("Name in uppercase: " + profile1.ToUpper());
Console.WriteLine("Total characters in profile: " + profile1.Length);


Console.WriteLine("\n=== String Methods ===");
if (!string.IsNullOrEmpty(firstName))
{
    Console.WriteLine($"First name starts with: {firstName[0]}");
    Console.WriteLine($"First name contains 'a': {firstName.Contains('a', StringComparison.OrdinalIgnoreCase)}");
}
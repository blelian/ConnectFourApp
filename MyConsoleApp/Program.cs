// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
Console.WriteLine($"The current time is: {DateTime.Now}");

// Calculate days until next Christmas
DateTime today = DateTime.Today;
int year = today.Month == 12 && today.Day > 25 ? today.Year + 1 : today.Year;
DateTime nextChristmas = new DateTime(year, 12, 25);
int daysUntilChristmas = (nextChristmas - today).Days;

// Output the number of days until Christmas
Console.WriteLine($"There are {daysUntilChristmas} days until the next Christmas!");

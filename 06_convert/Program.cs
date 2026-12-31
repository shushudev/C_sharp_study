// See https://aka.ms/new-console-template for more information
Console.Write("Enter your age: ");
string ageInput = Console.ReadLine();
int age = Convert.ToInt32(ageInput);
int nextYear = age + 1;
Console.WriteLine($"Next year you'll be {nextYear}");

int age2 = int.Parse("25");
decimal price = decimal.Parse("19.99");
double average = double.Parse("87.5");

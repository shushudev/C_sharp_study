// See https://aka.ms/new-console-template for more information
Console.WriteLine("Enter your bill details: \n");
Console.Write("Bill amount:    ");
deximal billAmount = Convert.ToDecimal(Console.ReadLine());
Console.Write("Tip percentage");
decimal tipPercentage = Convert.ToDecimal(Console.ReadLine()) * 100;

Console.WriteLine("\nBill details:");
Console.WriteLine($"  Bill amount:   ${billAmount}");
Console.WriteLine($"  Tip percentage: {tipPercentage}%");

decimal tipAmount = billAmount * (tipPercentage / 100);
decimal totalAmount = billAmount + tipAmount;

Console.WriteLine($"\nTip amount:   ${tipAmount}");
Console.WriteLine($"Total amount: ${totalAmount}");

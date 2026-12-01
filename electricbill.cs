using System;

int customerId, unitConsumed;
string customerName;
double chargesPerUnit, totalAmount, surcharge = 0;

Console.Write("Enter Customer ID: ");
customerId = int.Parse(Console.ReadLine()!);

Console.Write("Enter Customer Name: ");
customerName = Console.ReadLine()!;

Console.Write("Enter Unit Consumed: ");
unitConsumed = int.Parse(Console.ReadLine()!);

if (unitConsumed <= 300)
{
    chargesPerUnit = 175;
}
else if (unitConsumed < 600)
{
    chargesPerUnit = 200;
}
else if (unitConsumed < 800)
{
    chargesPerUnit = 300;
}
else
{
    chargesPerUnit = 400;
}

totalAmount = unitConsumed * chargesPerUnit;

if (totalAmount > 500)
{
    surcharge = 0.2 * totalAmount;
}

totalAmount += surcharge;

if (totalAmount < 200)
{
    totalAmount = 200;
}

Console.WriteLine($"\nCustomer ID: {customerId}");
Console.WriteLine($"Customer Name: {customerName}");
Console.WriteLine($"Units Consumed: {unitConsumed}");
Console.WriteLine($"Charges per Unit: {chargesPerUnit:F2} Ksh");
Console.WriteLine($"Total Amount to Pay: {totalAmount:F2} Ksh");
using AverageLibrary;

AverageCalculator calc = new();

double avg2 = calc.Average(10, 20);
double avg3 = calc.Average(10, 20, 30);

Console.WriteLine($"Average of 2 numbers: {avg2}");
Console.WriteLine($"Average of 3 numbers: {avg3}");


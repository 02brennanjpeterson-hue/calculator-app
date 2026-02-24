using System;

namespace Calculator 
{
class Program
{
static void Main(string[] args)
{
Console.WriteLine("=== Simple Calculator ===");

Console.Write("Enter first number: ");
double num1 = double.Parse(Console.ReadLine());

Console.Write("Enter operator (+,-,*,/): ");
string op = Console.ReadLine();

Console.Write("Enter second number: ");
double num2 = double.Parse(Console.ReadLine());

double result = 0;

switch (op)
{
case "+":
result = num1 + num2;
break;
case "-":
result = num1 - num2;
break;
case "*":
result = num1 * num2;
break;
case "/":
if (num2 !=0)
result = num1 / num2;
else
{
Console.WriteLine("Error: Division by zero!");
return;
}
break;
default:
Console.WriteLine("Error: Invalid operator!");
return;
}

Console.WriteLine($"Result: {num1} {op} {num2} = {result}");
}
}
}

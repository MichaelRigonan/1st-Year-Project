using System;

namespace SimpleCalculator
{
	class Program
	{
		static void Main()
		{
			int a = 1, b = 2;
			Addition(a, b);
			Difference(a, b);
			Quotient(a, b);
			Product(a, b);
		}
		static void Addition(int a, int b)
		{
			Console.WriteLine($"{a} + {b} = {a + b}");
		}
		static void Difference(int a, int b)
		{
			Console.WriteLine($"{a} + {b} = {a - b}");
		}
		static void Quotient(float a, float b)
		{
			Console.WriteLine($"{a} / {b} = {a / b}");

			if (a == 0)
				Console.WriteLine($"Syntax Error");
		}
		static void Product(int a, int b)
		{
			Console.WriteLine($"{a} * {b} = {a * b}");
		}
	}
}
using System;

namespace ConsoloApp
    
{
    class Program
    {
        static void Main(string[] args)
        {
            double ReadDouble(string prompt) //this asks the user for a number and makes sure its valid
            {
                while (true)
                {
                    Console.Write(prompt);
                    string input = Console.ReadLine();
                    // Try to parse input to double
                    if (double.TryParse(input, out double value))
                    {
                        return value;
                    }
                    Console.WriteLine("Invalid number. Please enter a valid numeric value.");
                }
            }

            // 1) multiply input by 50 and print result
            // double for the decimals and big numbers
            double num1 = ReadDouble("1) Enter a number to multiply by 50: ");
            double result1 = num1 * 50.0;
            Console.WriteLine($"Result (multiplied by 50): {result1}");
            Console.WriteLine(); 

            // 2) add 25 to input and print result
            double num2 = ReadDouble("2) Enter a number to add 25 to: ");
            double result2 = num2 + 25.0; // add 25
            Console.WriteLine($"Result (added 25): {result2}");
            Console.WriteLine();

            // 3) divide input by 12.5 and print result
            double num3 = ReadDouble("3) Enter a number to divide by 12.5: ");
            double result3 = num3 / 12.5;
            Console.WriteLine($"Result (divided by 12.5): {result3}");
            Console.WriteLine();

            // 4) check if > 50 and print true/false
            double num4 = ReadDouble("4) Enter a number to check if it's greater than 50: ");
            bool isGreaterThan50 = num4 > 50.0; 
            Console.WriteLine($"Is the number greater than 50? {isGreaterThan50}");
            Console.WriteLine();

            // 5) divide by 7 and print remainder
            double num5 = ReadDouble("5) Enter a number to divide by 7 and get the remainder: ");
            double remainder = num5 % 7.0; 
            Console.WriteLine($"Remainder when divided by 7: {remainder}");
            Console.WriteLine();

            Console.WriteLine("6) Comments are included in the code to explain each line/block.");
            Console.WriteLine();

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}

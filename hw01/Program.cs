using System;

class Program
{
    static void Main()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== BMI CALCULATOR BY SURAPAT PHOSRIKHAM ===");
        //Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("Enter your weight (kg): ");
        //Console.ResetColor();
        double weight = Convert.ToDouble(Console.ReadLine());

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("Enter your height (cm): ");
        //Console.ResetColor();
        double heightCm = Convert.ToDouble(Console.ReadLine());

        double heightM = heightCm / 100;
        double bmi = weight / (heightM * heightM);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nYour BMI is: {bmi:F2}");
       // Console.ResetColor();

        // แปลผล
        Console.Write("Result: ");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine(InterpretBMI(bmi));
       // Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("\nPress any key to exit...");
       // Console.ResetColor();

        Console.ReadKey();
    }

    static string InterpretBMI(double bmi)
    {
        if (bmi < 18.5) return "Underweight";
        else if (bmi < 25) return "Normal weight";
        else if (bmi < 30) return "Overweight";
        else return "Obesity";
    }
}

using System;

namespace Average
{
    // CHANGED #1: Capitalized the class name to follow C# convention
    class Program
    {
        static void Main(string[] args)
        {
            int gradecounter = 1;
            int total = 0;
            while (gradecounter <= 5)
            {
                Console.Write("Enter the Grade: ");
                int grade = Convert.ToInt32(Console.ReadLine());
                total = total + grade;
                gradecounter = gradecounter + 1;
            }
            // CHANGED #2: Format the average to 2 decimal places
            Console.WriteLine($"The average of the class is: {(total / 5.0):F2}");
            Console.Read();
        }
    }
}




using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB3_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float[] scores = new float[5];
            char[] grades = new char[5];

            Console.WriteLine("Enter 5 percentage scores:");

            for (int i = 0; i < scores.Length; i++)
            {
                Console.Write($"Score #{i + 1}: ");
                scores[i] = float.Parse(Console.ReadLine());

                if (scores[i] >= 90)
                    grades[i] = 'A';
                else if (scores[i] >= 80)
                    grades[i] = 'B';
                else if (scores[i] >= 70)
                    grades[i] = 'C';
                else if (scores[i] >= 60)
                    grades[i] = 'D';
                else
                    grades[i] = 'F';
            }

            Console.WriteLine("\nResults and Feedback:");

            for (int i = 0; i < grades.Length; i++)
            {
                Console.WriteLine($"\nScore #{i + 1}: {scores[i]}% - Grade: {grades[i]}");

                switch (grades[i])
                {
                    case 'A':
                        Console.WriteLine("Excellent! Keep up the great work.");
                        break;
                    case 'B':
                        Console.WriteLine("Good job! You're doing well.");
                        break;
                    case 'C':
                        Console.WriteLine("Fair effort. There's room to improve.");
                        break;
                    case 'D':
                        Console.WriteLine("You passed, but try to study more.");
                        break;
                    case 'F':
                        Console.WriteLine("Don't give up! Focus and try again.");
                        break;
                    default:
                        Console.WriteLine("Invalid grade.");
                        break;

                }

            }
        }
    }
    
}

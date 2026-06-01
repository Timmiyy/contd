
﻿        //using System;
       // using System.Text.RegularExpressions;

//         class Program
//         {
//             static void Main()
//             {
//         Console.WriteLine("StudentGrade Calculator");
//         Console.Write("Enter first name:");
//         string firstName = Console.ReadLine();
//         Console.WriteLine("Enter last name:");
//         string lastName = Console.ReadLine();
//         while (!Regex.IsMatch(firstName, @"^[a-zA-Z\s]+$") || !Regex.IsMatch(lastName, @"^[a-zA-Z\s]+$"))
//         {
//             Console.WriteLine("Invalid name. Only letters and spaces are allowed:");
//             Console.WriteLine("Enter first name:");
//             firstName = Console.ReadLine();
//             Console.WriteLine("Enter last name:");
//             lastName = Console.ReadLine();
//         }

//         Console.WriteLine("Enter the student's grade (0-100):");
//         double grade;
//         while (!double.TryParse(Console.ReadLine(), out grade) || grade < 0 || grade > 100)
//         {   
//             Console.WriteLine("Invalid input. Please enter a number between 0 and 100:");
//         }
//         string letterGrade = StudentGrade(grade);
//         Console.WriteLine("\nResult:");
//         Console.WriteLine("Student Name: " + firstName + " " + lastName);
//         Console.WriteLine("Grade: " + letterGrade);
//     }

//     static string StudentGrade(double grade)
//     {
//         if (grade >= 70)
//             return "A";
//         else if (grade >= 60)
//             return "B";
//         else if (grade >= 50)
//             return "C";
//         else if (grade >= 40)
//             return "D";
//         else
//             return "F";
//     }
// }



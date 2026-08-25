using System;


namespace CalculationAndValidation
{
    internal class Program
    {

        static void Main(string[] args)
        {
            GetStudentName();

            double quiz1 = GetStudentScore("Quiz 1");
            double quiz2 = GetStudentScore("Quiz 2");
            double quiz3 = GetStudentScore("Quiz 3");
            double Exam = GetStudentScore("Exam");

            double average = CalQuizAverage(quiz1, quiz2, quiz3);
            Console.WriteLine($"Quiz average score is: {average:f2}");

            double FinalGrade = CalFinalGrade(average, Exam);

            char letter = GetLetterGrade(FinalGrade);
            Console.WriteLine($"Your Final Grade is {FinalGrade:f2}. You Get {letter}");

            bool passing = isPassing(letter);
            if (passing == true)
            {
                Console.WriteLine("You've Passed");
            }
            else
            {
                Console.WriteLine("You failed");
            }
        }
        static string GetStudentName()
        {
            while (true)
            {
                Console.Write("Enter your name: ");
                string name = Console.ReadLine();

                if (!string.IsNullOrEmpty(name))
                {
                    return name;
                }
                Console.WriteLine("Invalid name. Please Try Again");

            }
        }
        static double GetStudentScore(string TestName)
        {
            while (true)
            {
                Console.Write($"Enter {TestName} Score: ");
                string input = Console.ReadLine();
                double score;

                if (double.TryParse(input, out score))
                {
                    if (IsValidScore(score))
                    {
                        return score;
                    }

                    Console.WriteLine("Score must be 0 - 100");
                }
                else
                {
                    Console.WriteLine("Invalid Score Input. Try Again");
                }

            }
        }
        static bool IsValidScore(double score)
        {
            return score >= 0 && score <= 100;
        }

        static double CalQuizAverage(double quiz1, double quiz2, double quiz3)
        {
            double average = (quiz1 + quiz2 + quiz3) / 3;

            return average;
        }
        static double CalFinalGrade(double quizAverage, double examScore)
        {
            double finalGrade = (quizAverage * 0.40) + (examScore * 0.60);
            return finalGrade;
        }

        static char GetLetterGrade(double FinalGrade)
        {
            switch (FinalGrade)
            {
                case >= 90:
                    return 'A';

                case >= 80:
                    return 'B';

                case >= 70:
                    return 'C';

                case >= 60:
                    return 'D';

                default:
                    return 'F';
            }
        }

        static bool isPassing(char letter)
        { 
            if (letter == 'A' || letter == 'B' || letter == 'C')
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}

using System;

namespace QuizGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // =========================
            // الأسئلة والإجابات
            // =========================
            string[] questions = new string[3] {
                "1. What is the capital of Egypt?",
                "2. Who is known as the father of computers?",
                "3. What is the result of 5 * 6?"
            };

            string[] answers = new string[3] {
                "cairo",
                "charles babbage",
                "30"
            };

            int correctAns = 0;

            // =========================
            // ترحيب
            // =========================
            Console.WriteLine("====================================");
            Console.WriteLine("      Welcome to the Quiz Game!     ");
            Console.WriteLine("====================================");
            Console.WriteLine("Please answer the following questions:");
            Console.WriteLine();

            // =========================
            // عرض الأسئلة
            // =========================
            for (int i = 0; i < questions.Length; i++)
            {
                Console.WriteLine(questions[i]);
                string userAnswer = Console.ReadLine();

                try
                {
                    bool result = isTheAnswerCorrect(userAnswer, answers[i]);

                    if (result)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("✔ Correct Answer!");
                        Console.ResetColor();
                        correctAns++;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"✘ Incorrect! The correct answer is: {answers[i]}");
                        Console.ResetColor();
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"⚠ {ex.Message}");
                    Console.ResetColor();
                }

                Console.WriteLine("------------------------------------");
            }

            // =========================
            // النتيجة النهائية
            // =========================
            Console.WriteLine("Quiz Completed!");
            Console.WriteLine($"You answered {correctAns} out of {questions.Length} correctly.");
            Console.WriteLine("====================================");
        }

        // =========================
        // التحقق من الإجابة
        // =========================
        private static bool isTheAnswerCorrect(string userInput, string correctAnswer)
        {
            if (string.IsNullOrWhiteSpace(userInput))
            {
                throw new Exception("Answer cannot be empty.");
            }

            return userInput.ToLower().Trim() == correctAnswer.ToLower();
        }
    }
}

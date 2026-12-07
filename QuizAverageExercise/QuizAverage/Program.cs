using System;

namespace QuizAverage;

internal static class Program
{
    private static void Main()
    {
        int[] quizScores = { 80, 91, 100, 100 };
        decimal average = QuizCalculator.CalculateAverage(quizScores);

        Console.WriteLine($"Quiz scores: {string.Join(", ", quizScores)}");
        Console.WriteLine($"Average: {average:0.##}");
    }
}

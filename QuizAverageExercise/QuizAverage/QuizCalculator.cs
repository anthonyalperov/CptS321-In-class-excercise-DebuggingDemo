using System;

namespace QuizAverage;

public static class QuizCalculator
{
    public static decimal CalculateAverage(int[] quizScores)
    {
        ArgumentNullException.ThrowIfNull(quizScores);
        if (quizScores.Length == 0)
        {
            throw new ArgumentException("Enter at least one quiz score.", nameof(quizScores));
        }

        int total = 0;
        foreach (int score in quizScores)
        {
            total += score;
        }

        int numberOfScores = quizScores.Length;
        decimal average = total / numberOfScores;
        return average;
    }
}

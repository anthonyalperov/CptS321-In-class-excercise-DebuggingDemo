using NUnit.Framework;
using QuizAverage;

namespace QuizAverage.Tests;

public class QuizCalculatorTests
{
    [Test]
    public void CalculateAverage_ReturnsWholeNumberAverage()
    {
        int[] scores = { 80, 100 };

        decimal average = QuizCalculator.CalculateAverage(scores);

        Assert.That(average, Is.EqualTo(90m));
    }

    [Test]
    public void CalculateAverage_KeepsFractionalPart()
    {
        int[] scores = { 80, 91, 100, 100 };

        decimal average = QuizCalculator.CalculateAverage(scores);

        Assert.That(average, Is.EqualTo(92.75m));
    }
}

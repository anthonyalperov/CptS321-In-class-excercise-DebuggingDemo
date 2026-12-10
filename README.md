# CptS 321 Debugging Exercise — Quiz Average Calculator

A student takes a class with weekly quizzes and wants to track how their average changes as new scores come in. To practice C#, the student built a console app that takes a set of quiz scores and prints the average.

You’ll start with the existing C# project and a sample set of scores. Your goal is to trace how the app calculates the average and verify that it displays the correct result, including any fractional part.

## Run the starter project

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (the projects target `net10.0`). Check with `dotnet --list-sdks`.

1. Clone or download this repository.
2. Open `QuizAverageExercise/QuizAverageExercise.sln` in your IDE and start it with the debugger attached:
   - **Visual Studio:** Choose *Open a project or solution*, select the `.sln`, then press **F5** (or click the green **Start** button).
   - **JetBrains Rider:** Open the `.sln` from Rider, then click the **Debug** (bug) icon, or press **Ctrl + D** on macOS or **Shift + F9** on Windows/Linux.
3. The console should print the quiz scores and their average.

## What we’ll try in class

1. Run the app with the sample scores `[80, 91, 100, 100]`. Compare the output with the average you calculate by hand, then try to find and fix the bug.
2. Write a testable hypothesis about what caused the result. Remove scores one at a time and look for a smaller input that still produces the same failure.
3. Set a breakpoint at the average calculation in `QuizCalculator.cs`. Step through the code and check whether the values match your prediction, using **Locals** or **Watch** in Visual Studio or the **Threads & Variables** tab in Rider.
4. Verify your fix by rerunning the original scores, your smaller failing input, and a set of scores with a whole-number average. Then run both NUnit tests (**Test Explorer** in Visual Studio, **Unit Tests** in Rider).

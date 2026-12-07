# CptS 321 Debugging Exercise — Quiz Average Calculator

A student takes a class with weekly quizzes and wants to track how their average changes as new scores come in. To practice C#, the student built a console app that takes a set of quiz scores and prints the average.

You’ll start with the existing C# project and a sample set of scores. Your goal is to trace how the app calculates the average and verify that it displays the correct result, including any fractional part.

## Run the starter project in Microsoft Visual Studio

1. Clone or download this repository.
2. Open the `.sln` or `.csproj` file in your IDE:
   - **Visual Studio:** Choose *Open a project or solution*, then select the `.sln` or `.csproj` file and press **F5** (or click **Start**) to run with the debugger attached.
   - **JetBrains Rider:** Open the `.sln` or `.csproj` file directly from Rider, then click **Debug** (or press **Shift + F9** / **Ctrl + D** depending on your keymap) to run with the debugger attached.
3. Click the green **Start** button or press **F5** to run the app with the debugger attached.

## What we’ll try in class

1. Run the app with the sample scores `[80, 91, 100, 100]`. Compare the output with the average you calculate by hand, then try to find and fix the bug.
2. Write a testable hypothesis about what caused the result. Remove scores one at a time and look for a smaller input that still produces the same failure.
3. Set a breakpoint at the average calculation in Visual Studio. Step through the code and use **Locals** or **Watch** to check whether the values match your prediction.
4. Verify your fix by rerunning the original scores, your smaller failing input, and a set of scores with a whole-number average.

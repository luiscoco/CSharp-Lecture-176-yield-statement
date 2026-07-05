using Yield.Shared;

Console.WriteLine("Prompt 7 - Custom projection with yield");
Console.WriteLine();

// yield can transform one sequence into another.
// This resembles LINQ Select, projection can be lazy, and the caller receives values one at a time.
foreach (var label in TaskSamples.ReportingTasks().SelectTaskLabels(Console.WriteLine))
{
    Console.WriteLine(label);
}

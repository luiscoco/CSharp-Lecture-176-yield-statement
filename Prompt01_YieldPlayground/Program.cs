using Yield.Shared;

Console.WriteLine("Prompt 1 - Yield Playground");
Console.WriteLine();

// yield return provides one item at a time.
// The iterator does not need to build a full List<T> first.
// foreach asks for the next item.
// Execution resumes after each yield return.
// yield is useful for lazy sequences.
foreach (var task in YieldExamples.GenerateSampleTasks(Console.WriteLine))
{
    Console.WriteLine($"foreach received: {task}");
}

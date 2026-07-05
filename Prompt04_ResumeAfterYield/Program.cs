using Yield.Shared;

Console.WriteLine("Prompt 4 - Execution resumes after yield return");
Console.WriteLine();

// yield return pauses the iterator and remembers the current location.
// foreach requests the next item, and execution continues after the previous yield return.
// The compiler builds the iterator state machine behind the scenes.
foreach (var task in YieldExamples.GenerateTasksInStages(Console.WriteLine))
{
    Console.WriteLine($"foreach loop is processing: {task.Title}");
}

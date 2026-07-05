using Yield.Shared;

Console.WriteLine("Prompt 12 - yield and resource cleanup");
Console.WriteLine();

// Iterator methods may hold resources during enumeration.
// finally can run when the enumerator is disposed, and foreach disposes the enumerator.
foreach (var task in YieldExamples.ReadTasksFromFakeResource(Console.WriteLine))
{
    Console.WriteLine($"Consumed only the first item: {task.Title}");
    break;
}

Console.WriteLine("Enumeration stopped early, but cleanup still ran.");

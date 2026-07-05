using Yield.Shared;

Console.WriteLine("Prompt 10 - yield and multiple enumeration");
Console.WriteLine();

// IEnumerable<T> represents a sequence, not necessarily stored data.
var sequence = YieldExamples.GenerateTasks(log: Console.WriteLine);

Console.WriteLine("First enumeration:");
foreach (var task in sequence)
{
    Console.WriteLine($"First pass received: {task.Title}");
}

Console.WriteLine();
Console.WriteLine("Second enumeration:");
foreach (var task in sequence)
{
    // Each enumeration may re-run the iterator and repeat work.
    Console.WriteLine($"Second pass received: {task.Title}");
}

Console.WriteLine("Materializing with ToList can be useful when you want to avoid repeated work.");

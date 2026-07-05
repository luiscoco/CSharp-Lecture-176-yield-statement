using Yield.Shared;

Console.WriteLine("Prompt 11 - yield and ToList materialization");
Console.WriteLine();

Console.WriteLine("Lazy sequence enumerated twice:");
var openTasks = YieldExamples.GetOpenTasks(log: Console.WriteLine);
foreach (var task in openTasks)
{
    Console.WriteLine($"First lazy pass: {task.Title}");
}

foreach (var task in openTasks)
{
    Console.WriteLine($"Second lazy pass: {task.Title}");
}

Console.WriteLine();
Console.WriteLine("Materialized list enumerated twice:");

// ToList forces immediate execution and stores the results in memory.
// Materialization can avoid repeated work but can increase memory usage.
var materializedOpenTasks = YieldExamples.GetOpenTasks(log: Console.WriteLine).ToList();

foreach (var task in materializedOpenTasks)
{
    Console.WriteLine($"First list pass: {task.Title}");
}

foreach (var task in materializedOpenTasks)
{
    Console.WriteLine($"Second list pass: {task.Title}");
}

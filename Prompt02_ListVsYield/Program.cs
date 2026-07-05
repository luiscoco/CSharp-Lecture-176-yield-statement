using Yield.Shared;

Console.WriteLine("Prompt 2 - List<T> return vs yield return");
Console.WriteLine();

Console.WriteLine("List<T> version:");
var listTasks = YieldExamples.GetTasksAsList(Console.WriteLine);
foreach (var task in listTasks)
{
    Console.WriteLine($"foreach received from List<T>: {task}");
}

Console.WriteLine();
Console.WriteLine("yield return version:");

// yield return produces values lazily and can make custom iteration easier.
// It is not automatically better; List<T> is still fine when a materialized collection is needed.
foreach (var task in YieldExamples.GetTasksWithYield(Console.WriteLine))
{
    Console.WriteLine($"foreach received from yield: {task}");
}

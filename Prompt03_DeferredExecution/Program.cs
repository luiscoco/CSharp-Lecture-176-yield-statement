using Yield.Shared;

Console.WriteLine("Prompt 3 - Deferred execution with yield");
Console.WriteLine();

var tasks = TaskSamples.ReportingTasks();

Console.WriteLine("Calling GetHighPriorityTasks now.");
var highPriorityTasks = YieldExamples.GetHighPriorityTasks(tasks, Console.WriteLine);

// Iterator methods are lazy. Calling the method does not necessarily execute the body immediately.
Console.WriteLine("sequence created, not executed yet");
Console.WriteLine();

Console.WriteLine("Enumerating with foreach now:");
foreach (var task in highPriorityTasks)
{
    // Each next item is produced on demand, similar to deferred execution in LINQ.
    Console.WriteLine($"foreach received: {task}");
}

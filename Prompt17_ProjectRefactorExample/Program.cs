using Yield.Shared;

Console.WriteLine("Prompt 17 - real project refactor outcome");
Console.WriteLine();

Console.WriteLine("No existing C# project code was present in this workspace to safely refactor.");
Console.WriteLine("This folder contains an isolated teaching example instead.");
Console.WriteLine();

Console.WriteLine("Original style: build a temporary List<TaskItem>, then return it as IEnumerable<TaskItem>.");
IEnumerable<TaskItem> OriginalOpenReportTasks(IEnumerable<TaskItem> tasks)
{
    var results = new List<TaskItem>();

    foreach (var task in tasks)
    {
        if (!task.IsCompleted && task.Priority != TaskPriority.Low)
        {
            results.Add(task);
        }
    }

    return results;
}

var source = TaskSamples.ReportingTasks();
Console.WriteLine("Original result:");
foreach (var task in OriginalOpenReportTasks(source))
{
    Console.WriteLine(task);
}

Console.WriteLine();
Console.WriteLine("Refactored yield result:");

// yield is appropriate here because the method only filters and returns an IEnumerable<T>.
// It preserves behavior for foreach callers while avoiding a temporary list.
// Lazy generation and deferred execution also mean repeated enumeration can repeat work.
// Use ToList when Count, indexing, immediate execution, or a stable snapshot is required.
foreach (var task in YieldExamples.RefactoredOpenReportTasks(source))
{
    Console.WriteLine(task);
}

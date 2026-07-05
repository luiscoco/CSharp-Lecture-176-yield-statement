using Yield.Shared;

Console.WriteLine("Prompt 6 - Custom filtering with yield");
Console.WriteLine();

var tasks = TaskSamples.ReportingTasks();

// yield helps build custom sequence operators.
// Each operator can be lazy, filters can be chained, and no full intermediate list is required unless ToList is called.
var urgentOverdueTasks = tasks
    .WhereTaskIsUrgent(Console.WriteLine)
    .WhereTaskIsOverdue(Console.WriteLine);

foreach (var task in urgentOverdueTasks)
{
    Console.WriteLine($"Urgent and overdue: {task}");
}

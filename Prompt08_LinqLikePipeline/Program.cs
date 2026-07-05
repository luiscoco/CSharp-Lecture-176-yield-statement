using Yield.Shared;

Console.WriteLine("Prompt 8 - Small LINQ-like pipeline with yield");
Console.WriteLine();

var tasks = TaskSamples.ReportingTasks();

// Each iterator is lazy. Data flows one item at a time.
// Intermediate lists are not required; calling ToList would force materialization.
var reportRows = tasks
    .FilterIncomplete(Console.WriteLine)
    .FilterHighPriority(Console.WriteLine)
    .SelectReportRows(Console.WriteLine);

foreach (var row in reportRows)
{
    Console.WriteLine($"REPORT: {row}");
}

using Prompt20_FinalReview;
using Yield.Shared;

Console.WriteLine("Prompt 20 - Final review: yield code quality");
Console.WriteLine();

Console.WriteLine("Concise review:");
foreach (var finding in YieldCodeQualityReview.ReviewYieldExamples())
{
    Console.WriteLine($"- {finding.Check}: {finding.Result}. {finding.TeachingNote}");
}

Console.WriteLine();
Console.WriteLine("Corrected lazy filter code in action:");
foreach (var task in YieldCodeQualityReview.CorrectedLazyOpenTaskFilter(TaskSamples.ReportingTasks()))
{
    Console.WriteLine($"Lazy open task: {task.Title}");
}

Console.WriteLine();
Console.WriteLine("Corrected materialized snapshot code in action:");
var snapshot = YieldCodeQualityReview.CorrectedSnapshotForRepeatedUse(TaskSamples.ReportingTasks());
Console.WriteLine($"Snapshot count: {snapshot.Count}");
Console.WriteLine($"First snapshot item by index: {snapshot[0].Title}");

Console.WriteLine();
Console.WriteLine("Corrected yield break code in action:");
foreach (var task in YieldCodeQualityReview.CorrectedStopAtArchiveMarker(TaskSamples.TasksWithArchiveMarker()))
{
    Console.WriteLine($"Before archive marker: {task.Title}");
}

Console.WriteLine();
Console.WriteLine("Corrected resource cleanup code in action:");
foreach (var task in YieldCodeQualityReview.CorrectedResourceIterator(Console.WriteLine))
{
    Console.WriteLine($"Read one task: {task.Title}");
    break;
}

Console.WriteLine();
Console.WriteLine("Naming improvements:");
Console.WriteLine("- Prefer names that describe sequence behavior: GenerateSampleTasks, FilterIncomplete, SelectReportRows.");
Console.WriteLine("- Use Get... when returning existing data, Generate... when producing new data, and Select/Filter for pipeline operators.");

Console.WriteLine();
Console.WriteLine("Udemy teaching notes:");
foreach (var note in YieldCodeQualityReview.TeachingNotes())
{
    Console.WriteLine($"- {note}");
}

Console.WriteLine();
Console.WriteLine("Plain-English explanation:");
Console.WriteLine("yield return lets a C# method produce a sequence one element at a time.");
Console.WriteLine("The method pauses after each element, remembers where it was, and continues when the caller asks for the next item.");
Console.WriteLine("Use it for lazy pipelines, but use List<T> when you need stored data, Count, indexing, or a stable snapshot.");

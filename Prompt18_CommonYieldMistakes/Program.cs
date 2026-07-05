using Yield.Shared;

Console.WriteLine("Prompt 18 - Common yield mistakes");
Console.WriteLine();

Console.WriteLine("1. Mistake: thinking the iterator executes when the method is called.");
var lazySequence = YieldExamples.GetHighPriorityTasks(TaskSamples.ReportingTasks(), Console.WriteLine);
Console.WriteLine("Correct: enumerate the sequence to execute it.");
foreach (var task in lazySequence.Take(1))
{
    Console.WriteLine(task);
}

Console.WriteLine();
Console.WriteLine("2. Mistake: re-enumerating and accidentally repeating work.");
var generatedCount = 0;
var repeated = YieldExamples.GenerateTasks(() => generatedCount++);
_ = repeated.Count();
_ = repeated.Count();
Console.WriteLine($"Correct: materialize if reuse is intended. Repeated work count: {generatedCount}");

Console.WriteLine();
Console.WriteLine("3. Mistake: using yield when a List<T> is clearer.");
Console.WriteLine("Correct: return List<T> when the caller needs Count, indexing, or a stable collection.");

Console.WriteLine();
Console.WriteLine("4. Mistake: depending on side effects inside lazy iterators.");
Console.WriteLine("Correct: keep iterators focused on sequence generation, or document the side effect clearly.");

Console.WriteLine();
Console.WriteLine("5. Mistake: expecting exceptions at method call time.");
IEnumerable<TaskItem> exceptionSequence = YieldExamples.ThrowDuringEnumeration();
try
{
    foreach (var task in exceptionSequence)
    {
        Console.WriteLine(task);
    }
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Correct: exception was observed during enumeration: {ex.Message}");
}

Console.WriteLine();
Console.WriteLine("6. Mistake: holding resources open without cleanup.");
foreach (var task in YieldExamples.ReadTasksFromFakeResource(Console.WriteLine).Take(1))
{
    Console.WriteLine(task.Title);
}

Console.WriteLine();
Console.WriteLine("7. Mistake: using yield where random access is required.");
Console.WriteLine("Correct: materialize with ToList if index-based access is part of the operation.");

Console.WriteLine();
Console.WriteLine("8. Mistake: using yield in invalid places such as catch or finally.");
Console.WriteLine("Correct: see YieldRestrictions.cs for commented invalid examples.");

Console.WriteLine();
Console.WriteLine("9. Mistake: materializing too late when a stable snapshot is needed.");
Console.WriteLine("Correct: call ToList at the boundary where the snapshot should be captured.");

Console.WriteLine();
Console.WriteLine("10. Mistake: returning IEnumerable<T> when the operation should clearly be immediate.");
Console.WriteLine("Correct: use List<T>, IReadOnlyList<T>, or a specific result type for immediate operations.");

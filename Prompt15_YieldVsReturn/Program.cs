using Yield.Shared;

Console.WriteLine("Prompt 15 - yield return vs return");
Console.WriteLine();

Console.WriteLine("Normal return method:");
List<TaskItem> returnedTasks = YieldExamples.GetTasksWithReturn();
foreach (var task in returnedTasks)
{
    Console.WriteLine($"List item: {task.Title}");
}

Console.WriteLine();
Console.WriteLine("yield return method:");

// return exits the method and returns one final value.
// yield return provides one element and pauses the iterator.
// yield break ends the iterator.
// Iterator methods cannot use normal return with a value.
// Choose return when you already have the full result; choose yield for lazy sequence generation.
foreach (var task in YieldExamples.GetTasksWithYieldForReturnComparison())
{
    Console.WriteLine($"Yielded item: {task.Title}");
}

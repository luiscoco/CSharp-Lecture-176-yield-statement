using Yield.Shared;

Console.WriteLine("Prompt 5 - yield break");
Console.WriteLine();

var tasks = TaskSamples.TasksWithArchiveMarker();

// yield break ends the iterator early. It is different from returning a value.
// After yield break, foreach stops receiving items.
foreach (var task in YieldExamples.GetTasksUntilArchiveMarker(tasks, Console.WriteLine))
{
    Console.WriteLine($"foreach received: {task}");
}

Console.WriteLine("No tasks after the archive marker were produced.");

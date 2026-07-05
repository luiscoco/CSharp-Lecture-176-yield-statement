using System.Collections;
using System.Runtime.CompilerServices;

namespace Yield.Shared;

public static class YieldExamples
{
    public static IEnumerable<TaskItem> GenerateSampleTasks(Action<string>? log = null)
    {
        // yield return provides one item at a time.
        // The iterator does not need to build a full List<T> first.
        var today = DateOnly.FromDateTime(DateTime.Today);

        log?.Invoke("Preparing sample task 1");
        yield return new TaskItem(1, "Review intake queue", TaskPriority.High, false, today);

        // foreach asks for the next item, then execution resumes after this yield return.
        log?.Invoke("Preparing sample task 2");
        yield return new TaskItem(2, "Send status report", TaskPriority.Medium, false, today.AddDays(1));

        log?.Invoke("Preparing sample task 3");
        yield return new TaskItem(3, "Close completed tickets", TaskPriority.Low, true, today.AddDays(-1));

        log?.Invoke("Preparing sample task 4");
        yield return new TaskItem(4, "Handle customer escalation", TaskPriority.Critical, false, today);

        log?.Invoke("Preparing sample task 5");
        yield return new TaskItem(5, "Prepare weekly dashboard", TaskPriority.High, false, today.AddDays(2));
    }

    public static List<TaskItem> GetTasksAsList(Action<string>? log = null)
    {
        // List<T> builds the whole collection before returning.
        log?.Invoke("GetTasksAsList: creating the full list now.");
        var tasks = new List<TaskItem>();

        foreach (var task in TaskSamples.ReportingTasks().Take(4))
        {
            log?.Invoke($"GetTasksAsList: adding {task.Title}");
            tasks.Add(task);
        }

        log?.Invoke("GetTasksAsList: returning the completed list.");
        return tasks;
    }

    public static IEnumerable<TaskItem> GetTasksWithYield(Action<string>? log = null)
    {
        // yield return produces values lazily and can reduce memory usage for large sequences.
        foreach (var task in TaskSamples.ReportingTasks().Take(4))
        {
            log?.Invoke($"GetTasksWithYield: about to yield {task.Title}");
            yield return task;
        }
    }

    public static IEnumerable<TaskItem> GetHighPriorityTasks(IEnumerable<TaskItem> tasks, Action<string>? log = null)
    {
        // Iterator methods are lazy: execution starts when enumeration begins.
        log?.Invoke("GetHighPriorityTasks: iterator body started.");

        foreach (var task in tasks)
        {
            log?.Invoke($"GetHighPriorityTasks: checking {task.Title}");
            if (task.Priority is TaskPriority.High or TaskPriority.Critical)
            {
                log?.Invoke($"GetHighPriorityTasks: yielding {task.Title}");
                yield return task;
            }
        }
    }

    public static IEnumerable<TaskItem> GenerateTasksInStages(Action<string>? log = null)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        log?.Invoke("Preparing task 1");
        log?.Invoke("Yielding task 1");
        yield return new TaskItem(1, "Collect task data", TaskPriority.Medium, false, today);
        log?.Invoke("Resumed after task 1");

        log?.Invoke("Preparing task 2");
        log?.Invoke("Yielding task 2");
        yield return new TaskItem(2, "Validate task data", TaskPriority.High, false, today.AddDays(1));
        log?.Invoke("Resumed after task 2");

        log?.Invoke("Preparing task 3");
        log?.Invoke("Yielding task 3");
        yield return new TaskItem(3, "Publish task report", TaskPriority.Low, false, today.AddDays(2));
        log?.Invoke("Resumed after task 3");
    }

    public static IEnumerable<TaskItem> GetTasksUntilArchiveMarker(IEnumerable<TaskItem> tasks, Action<string>? log = null)
    {
        foreach (var task in tasks)
        {
            if (task.IsArchiveMarker)
            {
                log?.Invoke($"Archive marker found at task {task.Id}; yield break stops the iterator.");
                yield break;
            }

            log?.Invoke($"Yielding active task {task.Id}");
            yield return task;
        }
    }

    public static IEnumerable<TaskItem> WhereTaskIsUrgent(this IEnumerable<TaskItem> tasks, Action<string>? log = null)
    {
        // Custom sequence operators can be lazy and chained without intermediate lists.
        foreach (var task in tasks)
        {
            log?.Invoke($"Urgent filter checking {task.Title}");
            if (!task.IsCompleted && task.Priority is TaskPriority.High or TaskPriority.Critical)
            {
                yield return task;
            }
        }
    }

    public static IEnumerable<TaskItem> WhereTaskIsOverdue(this IEnumerable<TaskItem> tasks, Action<string>? log = null)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        foreach (var task in tasks)
        {
            log?.Invoke($"Overdue filter checking {task.Title}");
            if (!task.IsCompleted && task.DueDate < today)
            {
                yield return task;
            }
        }
    }

    public static IEnumerable<string> SelectTaskLabels(this IEnumerable<TaskItem> tasks, Action<string>? log = null)
    {
        // yield can transform one sequence into another; this resembles LINQ Select.
        foreach (var task in tasks)
        {
            log?.Invoke($"Creating label for task {task.Id}");
            yield return $"Task {task.Id}: {task.Title} | Priority: {task.Priority} | Status: {task.Status}";
        }
    }

    public static IEnumerable<TaskItem> FilterIncomplete(this IEnumerable<TaskItem> tasks, Action<string>? log = null)
    {
        foreach (var task in tasks)
        {
            log?.Invoke($"FilterIncomplete sees {task.Id}");
            if (!task.IsCompleted)
            {
                yield return task;
            }
        }
    }

    public static IEnumerable<TaskItem> FilterHighPriority(this IEnumerable<TaskItem> tasks, Action<string>? log = null)
    {
        foreach (var task in tasks)
        {
            log?.Invoke($"FilterHighPriority sees {task.Id}");
            if (task.Priority is TaskPriority.High or TaskPriority.Critical)
            {
                yield return task;
            }
        }
    }

    public static IEnumerable<string> SelectReportRows(this IEnumerable<TaskItem> tasks, Action<string>? log = null)
    {
        foreach (var task in tasks)
        {
            log?.Invoke($"SelectReportRows formats {task.Id}");
            yield return $"{task.Id,-3} {task.Priority,-8} {task.Status,-9} {task.Title}";
        }
    }

    public static IEnumerable<TaskItem> GenerateTinyTasks()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        yield return new TaskItem(1, "First generated task", TaskPriority.Low, false, today);
        yield return new TaskItem(2, "Second generated task", TaskPriority.Medium, false, today.AddDays(1));
        yield return new TaskItem(3, "Third generated task", TaskPriority.High, false, today.AddDays(2));
    }

    public static IEnumerator<TaskItem> GetTaskEnumerator()
    {
        // Valid iterator return type: IEnumerator<T>.
        foreach (var task in GenerateTinyTasks())
        {
            yield return task;
        }
    }

    public static IEnumerable<TaskItem> GenerateTasks(Action? onGenerated = null, Action<string>? log = null)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        for (var id = 1; id <= 3; id++)
        {
            onGenerated?.Invoke();
            log?.Invoke($"GenerateTasks: producing task {id}");
            yield return new TaskItem(id, $"Generated task {id}", TaskPriority.Medium, false, today.AddDays(id));
        }
    }

    public static IEnumerable<TaskItem> GetOpenTasks(Action? onChecked = null, Action<string>? log = null)
    {
        foreach (var task in TaskSamples.ReportingTasks())
        {
            onChecked?.Invoke();
            log?.Invoke($"GetOpenTasks: checking {task.Id}");
            if (!task.IsCompleted)
            {
                yield return task;
            }
        }
    }

    public static IEnumerable<TaskItem> ReadTasksFromFakeResource(Action<string>? log = null, Action? onCleanup = null)
    {
        log?.Invoke("Opening fake task resource.");

        try
        {
            foreach (var task in GenerateSampleTasks())
            {
                log?.Invoke($"Reading {task.Title}");
                yield return task;
            }
        }
        finally
        {
            // finally runs when the enumerator is disposed, including early foreach exits.
            log?.Invoke("Closing fake task resource.");
            onCleanup?.Invoke();
        }
    }

    public static async IAsyncEnumerable<TaskItem> StreamImportedTasksAsync(
        TimeSpan delay,
        Action? onYield = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // IAsyncEnumerable<T> represents an asynchronous stream.
        // async iterators can use await and yield return.
        foreach (var task in GenerateSampleTasks())
        {
            await Task.Delay(delay, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            onYield?.Invoke();
            yield return task;
        }
    }

    public static List<TaskItem> GetTasksWithReturn()
    {
        // return exits the method and returns one final value.
        return TaskSamples.ReportingTasks();
    }

    public static IEnumerable<TaskItem> GetTasksWithYieldForReturnComparison()
    {
        foreach (var task in TaskSamples.ReportingTasks())
        {
            // yield return provides one element and pauses the iterator.
            yield return task;
        }
    }

    public static IEnumerable<int> GenerateLargeSequenceWithYield(int count, Action? onGenerated = null)
    {
        for (var number = 1; number <= count; number++)
        {
            onGenerated?.Invoke();
            yield return number;
        }
    }

    public static List<int> BuildLargeList(int count, Action? onGenerated = null)
    {
        var numbers = new List<int>(capacity: count);

        for (var number = 1; number <= count; number++)
        {
            onGenerated?.Invoke();
            numbers.Add(number);
        }

        return numbers;
    }

    public static IEnumerable<TaskItem> RefactoredOpenReportTasks(IEnumerable<TaskItem> tasks)
    {
        // Lazy generation: the filter runs only when the caller enumerates.
        // Deferred execution means repeated enumeration can repeat this work.
        // Call ToList when the caller needs a stable snapshot or repeated reuse.
        foreach (var task in tasks)
        {
            if (!task.IsCompleted && task.Priority != TaskPriority.Low)
            {
                yield return task;
            }
        }
    }

    public static IEnumerable<TaskItem> ThrowDuringEnumeration()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        yield return new TaskItem(1, "This item is returned before the exception", TaskPriority.Low, false, today);
        throw new InvalidOperationException("Iterator exception happens during enumeration.");
    }
}

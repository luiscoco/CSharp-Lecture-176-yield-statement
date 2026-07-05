using Yield.Shared;

namespace Prompt20_FinalReview;

public sealed record ReviewFinding(string Check, string Result, string TeachingNote);

public static class YieldCodeQualityReview
{
    public static IEnumerable<ReviewFinding> ReviewYieldExamples()
    {
        // This file is practice code for reviewing yield examples like a senior C# instructor.
        // Each yield return below produces one review finding at a time.
        yield return new ReviewFinding(
            "Lazy sequence generation",
            "Pass",
            "yield return creates an iterator that produces values when enumerated.");

        yield return new ReviewFinding(
            "Iterator-compatible return types",
            "Pass",
            "Iterator methods should return IEnumerable<T>, IEnumerator<T>, IAsyncEnumerable<T>, or compatible types.");

        yield return new ReviewFinding(
            "yield break",
            "Pass",
            "yield break clearly ends an iterator early when a stop condition is reached.");

        yield return new ReviewFinding(
            "Deferred execution",
            "Pass",
            "Calling an iterator usually creates a sequence; enumeration starts the work.");

        yield return new ReviewFinding(
            "Repeated enumeration risk",
            "Teaching point",
            "Enumerating the same IEnumerable<T> twice can repeat generation, filtering, logging, or database calls.");

        yield return new ReviewFinding(
            "Resource cleanup",
            "Pass",
            "Iterator methods that hold resources should use try/finally or another disposal-safe design.");

        yield return new ReviewFinding(
            "Materialization",
            "Teaching point",
            "ToList forces execution and stores results; use it intentionally at snapshot boundaries.");

        yield return new ReviewFinding(
            "Async streams",
            "Pass",
            "IAsyncEnumerable<T> is appropriate when values arrive over time and can be consumed with await foreach.");
    }

    public static IEnumerable<TaskItem> CorrectedLazyOpenTaskFilter(IEnumerable<TaskItem> tasks)
    {
        // Corrected code:
        // Use yield when the method naturally filters a sequence and callers can consume items lazily.
        // No full intermediate list is required unless the caller explicitly calls ToList.
        foreach (var task in tasks)
        {
            if (!task.IsCompleted)
            {
                yield return task;
            }
        }
    }

    public static IReadOnlyList<TaskItem> CorrectedSnapshotForRepeatedUse(IEnumerable<TaskItem> tasks)
    {
        // Corrected code:
        // Use ToList when the operation should be immediate and reused without repeating iterator work.
        return tasks
            .Where(task => !task.IsCompleted)
            .ToList();
    }

    public static IEnumerable<TaskItem> CorrectedStopAtArchiveMarker(IEnumerable<TaskItem> tasks)
    {
        foreach (var task in tasks)
        {
            if (task.IsArchiveMarker)
            {
                // Corrected code:
                // yield break communicates "the sequence is finished" without returning a value.
                yield break;
            }

            yield return task;
        }
    }

    public static IEnumerable<TaskItem> CorrectedResourceIterator(Action<string> log)
    {
        log("Open fake resource.");

        try
        {
            foreach (var task in TaskSamples.ReportingTasks())
            {
                yield return task;
            }
        }
        finally
        {
            // foreach disposes the enumerator, so this also runs when enumeration stops early.
            log("Close fake resource.");
        }
    }

    public static IEnumerable<string> TeachingNotes()
    {
        yield return "yield return produces one element and pauses the iterator.";
        yield return "foreach calls MoveNext behind the scenes to ask for another element.";
        yield return "The compiler generates the iterator state machine.";
        yield return "Use yield for lazy generation, filters, projections, and pipelines.";
        yield return "Use List<T> or ToList when callers need Count, indexing, repeated reuse, or a stable snapshot.";
        yield return "Avoid hidden side effects inside lazy iterators unless the lesson is explicitly about deferred side effects.";
    }

    /*
    Instructor review examples that must stay commented so the project builds:

    public static IEnumerable<TaskItem> InvalidReturnValueInIterator()
    {
        // Invalid: iterator methods cannot return a normal value.
        return TaskSamples.ReportingTasks();
    }

    public static IEnumerable<TaskItem> InvalidYieldInFinally()
    {
        try
        {
            yield return TaskSamples.ReportingTasks()[0];
        }
        finally
        {
            // Invalid: yield return cannot appear inside finally.
            yield return TaskSamples.ReportingTasks()[1];
        }
    }

    public static TaskItem InvalidYieldReturnType()
    {
        // Invalid: yield requires an iterator-compatible return type.
        yield return TaskSamples.ReportingTasks()[0];
    }
    */
}

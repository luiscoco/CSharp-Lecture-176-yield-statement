using System.Collections;

namespace Yield.Shared;

public static class YieldRestrictions
{
    public static IEnumerable<TaskItem> ValidEnumerableIterator()
    {
        yield return TaskSamples.ReportingTasks()[0];
    }

    public static IEnumerator<TaskItem> ValidEnumeratorIterator()
    {
        yield return TaskSamples.ReportingTasks()[1];
    }

    public static IEnumerable<TaskItem> ValidYieldBreakIterator(bool stopImmediately)
    {
        if (stopImmediately)
        {
            yield break;
        }

        yield return TaskSamples.ReportingTasks()[2];
    }

    public static IEnumerable ValidNonGenericEnumerableIterator()
    {
        yield return "Non-generic IEnumerable is also iterator-compatible.";
    }

    /*
    Invalid examples kept commented so the project builds:

    public static IEnumerable<TaskItem> InvalidYieldInCatch()
    {
        try
        {
            throw new InvalidOperationException();
        }
        catch
        {
            // Invalid: yield return is not allowed inside a catch block.
            yield return TaskSamples.ReportingTasks()[0];
        }
    }

    public static IEnumerable<TaskItem> InvalidYieldInFinally()
    {
        try
        {
            yield return TaskSamples.ReportingTasks()[0];
        }
        finally
        {
            // Invalid: yield return is not allowed inside a finally block.
            yield return TaskSamples.ReportingTasks()[1];
        }
    }

    public static IEnumerable<TaskItem> InvalidNormalReturnValue()
    {
        // Invalid: iterator methods cannot return a normal value.
        return TaskSamples.ReportingTasks();
    }

    public static TaskItem InvalidReturnType()
    {
        // Invalid: yield return requires IEnumerable/IEnumerator-compatible return types.
        yield return TaskSamples.ReportingTasks()[0];
    }
    */
}

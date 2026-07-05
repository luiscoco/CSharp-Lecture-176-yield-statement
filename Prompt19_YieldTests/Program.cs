using Yield.Shared;

var tests = new (string Name, Func<Task> Body)[]
{
    ("GenerateSampleTasks yields expected count", GenerateSampleTasksYieldsExpectedCount),
    ("GetHighPriorityTasks yields only high-priority tasks", GetHighPriorityTasksYieldsOnlyHighPriorityTasks),
    ("GetTasksUntilArchiveMarker stops at marker", GetTasksUntilArchiveMarkerStopsAtMarker),
    ("Custom filter pipeline returns expected tasks", CustomFilterPipelineReturnsExpectedTasks),
    ("Multiple enumeration repeats generation", MultipleEnumerationRepeatsGeneration),
    ("ToList materialization avoids repeated generation", ToListMaterializationAvoidsRepeatedGeneration),
    ("Resource cleanup runs when enumeration stops early", ResourceCleanupRunsWhenEnumerationStopsEarly),
    ("Async stream yields expected count", AsyncStreamYieldsExpectedCount),
    ("Async stream supports cancellation", AsyncStreamSupportsCancellation),
    ("Iterator exceptions occur during enumeration", IteratorExceptionsOccurDuringEnumeration)
};

var passed = 0;

foreach (var test in tests)
{
    try
    {
        await test.Body();
        passed++;
        Console.WriteLine($"PASS: {test.Name}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"FAIL: {test.Name}");
        Console.WriteLine(ex.Message);
        Environment.ExitCode = 1;
    }
}

Console.WriteLine();
Console.WriteLine($"{passed}/{tests.Length} tests passed.");

static Task GenerateSampleTasksYieldsExpectedCount()
{
    var tasks = YieldExamples.GenerateSampleTasks().ToList();
    AssertEqual(5, tasks.Count);
    return Task.CompletedTask;
}

static Task GetHighPriorityTasksYieldsOnlyHighPriorityTasks()
{
    var results = YieldExamples.GetHighPriorityTasks(TaskSamples.ReportingTasks()).ToList();
    AssertTrue(results.Count > 0, "Expected at least one high-priority task.");
    AssertTrue(results.All(task => task.Priority is TaskPriority.High or TaskPriority.Critical), "Expected only high or critical tasks.");
    return Task.CompletedTask;
}

static Task GetTasksUntilArchiveMarkerStopsAtMarker()
{
    var results = YieldExamples.GetTasksUntilArchiveMarker(TaskSamples.TasksWithArchiveMarker()).ToList();
    AssertEqual(2, results.Count);
    AssertTrue(results.All(task => !task.IsArchiveMarker), "Archive marker must not be yielded.");
    return Task.CompletedTask;
}

static Task CustomFilterPipelineReturnsExpectedTasks()
{
    var results = TaskSamples.ReportingTasks()
        .FilterIncomplete()
        .FilterHighPriority()
        .ToList();

    AssertTrue(results.Count > 0, "Expected pipeline results.");
    AssertTrue(results.All(task => !task.IsCompleted), "Expected incomplete tasks only.");
    AssertTrue(results.All(task => task.Priority is TaskPriority.High or TaskPriority.Critical), "Expected high-priority tasks only.");
    return Task.CompletedTask;
}

static Task MultipleEnumerationRepeatsGeneration()
{
    var generatedCount = 0;
    var sequence = YieldExamples.GenerateTasks(() => generatedCount++);

    _ = sequence.ToList();
    _ = sequence.ToList();

    AssertEqual(6, generatedCount);
    return Task.CompletedTask;
}

static Task ToListMaterializationAvoidsRepeatedGeneration()
{
    var checkedCount = 0;
    var materialized = YieldExamples.GetOpenTasks(() => checkedCount++).ToList();

    _ = materialized.ToList();
    _ = materialized.ToList();

    AssertEqual(TaskSamples.ReportingTasks().Count, checkedCount);
    return Task.CompletedTask;
}

static Task ResourceCleanupRunsWhenEnumerationStopsEarly()
{
    var cleanupCount = 0;

    foreach (var _ in YieldExamples.ReadTasksFromFakeResource(onCleanup: () => cleanupCount++))
    {
        break;
    }

    AssertEqual(1, cleanupCount);
    return Task.CompletedTask;
}

static async Task AsyncStreamYieldsExpectedCount()
{
    var count = 0;

    await foreach (var _ in YieldExamples.StreamImportedTasksAsync(TimeSpan.Zero))
    {
        count++;
    }

    AssertEqual(5, count);
}

static async Task AsyncStreamSupportsCancellation()
{
    using var cts = new CancellationTokenSource();
    var count = 0;

    try
    {
        await foreach (var _ in YieldExamples.StreamImportedTasksAsync(TimeSpan.FromMilliseconds(1), cancellationToken: cts.Token))
        {
            count++;
            cts.Cancel();
        }

        throw new Exception("Expected OperationCanceledException.");
    }
    catch (OperationCanceledException)
    {
        AssertEqual(1, count);
    }
}

static Task IteratorExceptionsOccurDuringEnumeration()
{
    var sequence = YieldExamples.ThrowDuringEnumeration();
    using var enumerator = sequence.GetEnumerator();

    AssertTrue(enumerator.MoveNext(), "Expected first item before exception.");
    AssertThrows<InvalidOperationException>(() => enumerator.MoveNext());
    return Task.CompletedTask;
}

static void AssertEqual<T>(T expected, T actual)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new Exception($"Expected {expected}, got {actual}.");
    }
}

static void AssertTrue(bool condition, string message)
{
    if (!condition)
    {
        throw new Exception(message);
    }
}

static void AssertThrows<TException>(Action action)
    where TException : Exception
{
    try
    {
        action();
    }
    catch (TException)
    {
        return;
    }

    throw new Exception($"Expected exception {typeof(TException).Name}.");
}

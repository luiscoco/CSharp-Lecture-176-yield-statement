using Yield.Shared;

Console.WriteLine("Prompt 14 - async streams with IAsyncEnumerable<T>");
Console.WriteLine();

using var cts = new CancellationTokenSource();

// IAsyncEnumerable<T> represents an asynchronous stream.
// async iterators can use await and yield return.
// await foreach consumes values as they arrive.
await foreach (var task in YieldExamples.StreamImportedTasksAsync(
                   TimeSpan.FromMilliseconds(150),
                   cancellationToken: cts.Token))
{
    Console.WriteLine($"Imported: {task}");
}

Console.WriteLine("Unlike Task<List<T>>, the caller did not wait for a full list before receiving values.");

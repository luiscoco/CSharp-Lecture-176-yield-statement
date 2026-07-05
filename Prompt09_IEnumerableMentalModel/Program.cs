using Yield.Shared;

Console.WriteLine("Prompt 9 - IEnumerable/IEnumerator mental model");
Console.WriteLine();

// IEnumerable<T> represents something that can be enumerated.
IEnumerable<TaskItem> sequence = YieldExamples.GenerateTinyTasks();

// IEnumerator<T> represents the active iteration.
using IEnumerator<TaskItem> enumerator = sequence.GetEnumerator();

// MoveNext asks for the next item. Current gives the current item.
while (enumerator.MoveNext())
{
    Console.WriteLine($"Current: {enumerator.Current}");
}

// yield lets the compiler generate the enumerator implementation for us.

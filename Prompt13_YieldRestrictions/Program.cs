using Yield.Shared;

Console.WriteLine("Prompt 13 - yield restrictions and compiler errors");
Console.WriteLine();

Console.WriteLine("Valid IEnumerable<T> iterator:");
foreach (var task in YieldRestrictions.ValidEnumerableIterator())
{
    Console.WriteLine(task);
}

Console.WriteLine();
Console.WriteLine("Valid IEnumerator<T> iterator:");
using var enumerator = YieldRestrictions.ValidEnumeratorIterator();
while (enumerator.MoveNext())
{
    Console.WriteLine(enumerator.Current);
}

Console.WriteLine();
Console.WriteLine("Valid yield break iterator returns no items:");
foreach (var task in YieldRestrictions.ValidYieldBreakIterator(stopImmediately: true))
{
    Console.WriteLine(task);
}

Console.WriteLine("Open Yield.Shared/YieldRestrictions.cs to see invalid examples kept as comments.");

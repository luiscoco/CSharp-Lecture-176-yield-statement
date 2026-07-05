using Yield.Shared;

Console.WriteLine("Prompt 16 - yield performance and memory teaching note");
Console.WriteLine();

const int safeCount = 10_000;

var yieldGeneratedCount = 0;
var firstFiveFromYield = YieldExamples
    .GenerateLargeSequenceWithYield(safeCount, () => yieldGeneratedCount++)
    .Take(5)
    .ToList();

Console.WriteLine($"yield version returned: {string.Join(", ", firstFiveFromYield)}");
Console.WriteLine($"yield version generated only {yieldGeneratedCount} numbers.");

var listGeneratedCount = 0;
var firstFiveFromList = YieldExamples
    .BuildLargeList(safeCount, () => listGeneratedCount++)
    .Take(5)
    .ToList();

Console.WriteLine($"List<T> version returned: {string.Join(", ", firstFiveFromList)}");
Console.WriteLine($"List<T> version generated all {listGeneratedCount} numbers.");

// yield can avoid allocating a full collection when the caller may not need all results.
// yield still has overhead because the compiler creates an iterator state machine.
// List<T> can be better when random access, Count, or repeated enumeration is needed.
// Performance should be measured for real workloads.

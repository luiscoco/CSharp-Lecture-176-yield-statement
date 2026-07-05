# Yield Statement Practice

This workspace contains separate runnable folders for the yield statement practice prompts.

## Folder Map

- `Yield.Shared`: shared `TaskItem`, sample data, iterator examples, async stream examples, restrictions, and helpers.
- `Prompt01_YieldPlayground`: beginner `yield return` playground.
- `Prompt02_ListVsYield`: `List<T>` return compared with `yield return`.
- `Prompt03_DeferredExecution`: deferred execution demo.
- `Prompt04_ResumeAfterYield`: execution resumes after each `yield return`.
- `Prompt05_YieldBreak`: `yield break` stop condition demo.
- `Prompt06_CustomFiltering`: custom lazy filters.
- `Prompt07_CustomProjection`: custom lazy projection.
- `Prompt08_LinqLikePipeline`: small LINQ-like pipeline.
- `Prompt09_IEnumerableMentalModel`: `IEnumerable<T>` and `IEnumerator<T>` mental model.
- `Prompt10_MultipleEnumeration`: repeated enumeration repeats iterator work.
- `Prompt11_ToListMaterialization`: lazy enumeration compared with `ToList`.
- `Prompt12_ResourceCleanup`: iterator cleanup with `finally`.
- `Prompt13_YieldRestrictions`: valid examples plus invalid examples commented out.
- `Prompt14_AsyncStreams`: `async IAsyncEnumerable<T>` with `await foreach`.
- `Prompt15_YieldVsReturn`: direct comparison of `return` and `yield return`.
- `Prompt16_PerformanceAndMemory`: safe memory/performance teaching note.
- `Prompt17_ProjectRefactorExample`: isolated refactor example because no existing project code was present.
- `Prompt18_CommonYieldMistakes`: common mistakes and corrected guidance.
- `Prompt19_YieldTests`: lightweight in-repo test runner.
- `Prompt20_FinalReview`: final review and teaching notes.

## Run

Build everything:

```powershell
dotnet build .\YieldStatementPractice.slnx
```

Run one prompt:

```powershell
dotnet run --project .\Prompt01_YieldPlayground\Prompt01_YieldPlayground.csproj
```

Run the tests:

```powershell
dotnet run --project .\Prompt19_YieldTests\Prompt19_YieldTests.csproj
```

## Expected Test Output

```text
PASS: GenerateSampleTasks yields expected count
PASS: GetHighPriorityTasks yields only high-priority tasks
PASS: GetTasksUntilArchiveMarker stops at marker
PASS: Custom filter pipeline returns expected tasks
PASS: Multiple enumeration repeats generation
PASS: ToList materialization avoids repeated generation
PASS: Resource cleanup runs when enumeration stops early
PASS: Async stream yields expected count
PASS: Async stream supports cancellation
PASS: Iterator exceptions occur during enumeration

10/10 tests passed.
```

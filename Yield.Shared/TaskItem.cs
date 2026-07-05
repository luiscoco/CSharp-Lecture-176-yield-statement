namespace Yield.Shared;

public enum TaskPriority
{
    Low,
    Medium,
    High,
    Critical
}

public sealed record TaskItem(
    int Id,
    string Title,
    TaskPriority Priority,
    bool IsCompleted,
    DateOnly DueDate,
    bool IsArchiveMarker = false)
{
    public string Status => IsCompleted ? "Completed" : "Open";

    public override string ToString()
    {
        var marker = IsArchiveMarker ? " [ARCHIVE MARKER]" : "";
        return $"#{Id}: {Title} | {Priority} | {Status} | Due {DueDate:yyyy-MM-dd}{marker}";
    }
}

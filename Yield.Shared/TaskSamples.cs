namespace Yield.Shared;

public static class TaskSamples
{
    public static List<TaskItem> ReportingTasks()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        return
        [
            new TaskItem(1, "Review overdue invoices", TaskPriority.High, false, today.AddDays(-2)),
            new TaskItem(2, "Prepare sprint report", TaskPriority.High, false, today.AddDays(1)),
            new TaskItem(3, "Archive old attachments", TaskPriority.Low, true, today.AddDays(-10)),
            new TaskItem(4, "Fix customer escalation", TaskPriority.Critical, false, today),
            new TaskItem(5, "Update dashboard labels", TaskPriority.Medium, false, today.AddDays(3)),
            new TaskItem(6, "Publish weekly metrics", TaskPriority.High, true, today.AddDays(2))
        ];
    }

    public static List<TaskItem> TasksWithArchiveMarker()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        return
        [
            new TaskItem(1, "Import active task A", TaskPriority.Medium, false, today.AddDays(1)),
            new TaskItem(2, "Import active task B", TaskPriority.High, false, today.AddDays(2)),
            new TaskItem(999, "Completed archive starts here", TaskPriority.Low, true, today, IsArchiveMarker: true),
            new TaskItem(3, "This task should not be returned", TaskPriority.Critical, false, today.AddDays(3))
        ];
    }
}

using System;
using System.Collections.Generic;

namespace Team_Tasks_Dashboard.Models;

public partial class Task
{
    public int TaskId { get; set; }

    public int ProjectId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public int? AssigneeId { get; set; }

    public string? Status { get; set; }

    public string? Priority { get; set; }

    public int? EstimatedComplexity { get; set; }

    public DateOnly? DueDate { get; set; }

    public DateOnly? CompletionDate { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Developer? Assignee { get; set; }

    public virtual Project Project { get; set; } = null!;
}

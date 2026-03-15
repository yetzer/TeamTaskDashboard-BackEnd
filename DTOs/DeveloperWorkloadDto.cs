namespace Team_Tasks_Dashboard.DTOs
{
    public class DeveloperWorkloadDto
    {
        public string? FullName { get; set; }
        public int ActiveTasks { get; set; }
        public int TotalComplexity { get; set; } // Suma de EstimatedComplexity
    }
}

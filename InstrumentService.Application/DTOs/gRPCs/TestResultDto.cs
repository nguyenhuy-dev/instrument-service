namespace InstrumentService.Application.DTOs.gRPCs
{
    public class TestResultDto
    {
        public Guid TestResultId { get; set; }

        public double Value { get; set; }

        public string Flag { get; set; } = string.Empty;

        public TestResultStatus Status { get; set; }

        public int TestDefinitionId { get; set; }

        public Guid TestOrderId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public Guid? ReviewedBy { get; set; }

        public DateTime? ReviewedAt { get; set; }

        public Guid? UpdatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? TestResultDescription { get; set; }
    }

    public enum TestResultStatus
    {
        Completed, Cancelled, Reviewed,
        AIReviewed
    }
}

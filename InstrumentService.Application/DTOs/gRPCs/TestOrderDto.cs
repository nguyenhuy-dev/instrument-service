namespace InstrumentService.Application.DTOs.gRPCs
{
    public class TestOrderDto
    {
        public Guid TestOrderId { get; set; }

        public Guid PatientId { get; set; }

        public StatusTestOrder Status { get; set; } = default!;

        public Guid? ReviewId { get; set; }

        public DateTime? ReviewAt { get; set; }

        public Guid CreateById { get; set; }

        public DateTime CreateAt { get; set; }

        public Guid? UpdateById { get; set; }

        public DateTime? UpdateAt { get; set; }

        //public Guid RunById { get; set; }

        //public DateTime? RunAt { get; set; }

        public string? TestOrderDescription { get; set; }
    }

    public enum StatusTestOrder
    {
        Pending, Completed, Cancelled,
        Reviewed, AIReviewed
    }
}

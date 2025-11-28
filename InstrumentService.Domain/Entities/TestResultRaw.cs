using Microsoft.EntityFrameworkCore;
namespace InstrumentService.Domain.Entities
{
    [Index(nameof(TestResultId), nameof(TestOrderId), nameof(CreatedBy))]
    public class TestResultRaw
    {
        public Guid TestResultRawId { get; set; }

        public Guid TestResultId { get; set; }

        public Guid TestOrderId { get; set; }

        public string Message { get; set; } = string.Empty;

        public Guid CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}

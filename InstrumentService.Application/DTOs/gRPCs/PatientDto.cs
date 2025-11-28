namespace InstrumentService.Application.DTOs.gRPCs
{
    public class PatientDto
    {
        public Guid PatientId { get; set; }

        public string PatientName { get; set; } = default!;

        public string? IdentityNumber { get; set; }

        public bool Gender { get; set; }

        public DateOnly DateOfBirth { get; set; }

        public string PhoneNumber { get; set; } = default!;

        public string? Email { get; set; }

        public string Address { get; set; } = default!;

        public bool IsActive { get; set; } = true;

        public Guid? UserId { get; set; }
    }
}

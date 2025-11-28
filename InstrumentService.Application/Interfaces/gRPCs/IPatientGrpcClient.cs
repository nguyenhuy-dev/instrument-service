using InstrumentService.Application.DTOs.gRPCs;
namespace InstrumentService.Application.Interfaces.gRPCs
{
    public interface IPatientGrpcClient
    {
        Task<PatientDto?> GetPatientByIdAsync(Guid patientId, CancellationToken cancellationToken);
    }
}

using InstrumentService.Application.DTOs.gRPCs;
using InstrumentService.Application.Interfaces.gRPCs;
using Microsoft.Extensions.Logging;
using Patient_TestOrder_Service.API.gRPC.Protos.PatientProto;
namespace InstrumentService.Infrastructure.gRPC.Clients
{
    public class PatientGrpcClient(
        PatientService.PatientServiceClient patientServiceClient,
        ILogger<PatientGrpcClient> logger) : IPatientGrpcClient
    {

        private readonly ILogger<PatientGrpcClient> _logger = logger;
        private readonly PatientService.PatientServiceClient _patientServiceClient = patientServiceClient;

        public async Task<PatientDto?> GetPatientByIdAsync(Guid patientId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Loading GetPatientByIdAsync gRPC...");

            var patientRequest = new GetPatientByIdRequest { PatientId = patientId.ToString() };

            var patientResponse = await _patientServiceClient.GetPatientByIdAsync(patientRequest, null, null, cancellationToken);

            var patientDto = MapToPatientDto(patientResponse);

            _logger.LogInformation("Loaded GetPatientByIdAsync gRPC successfully.");

            return patientDto;
        }

        private static PatientDto MapToPatientDto(PatientResponse patientResponse)
        {
            return new PatientDto
            {
                PatientId = Guid.Parse(patientResponse.PatientId),
                PatientName = patientResponse.PatientName,
                IdentityNumber = patientResponse.IdentityNumber,
                Gender = patientResponse.Gender,
                DateOfBirth = DateOnly.FromDateTime(patientResponse.DateOfBirth.ToDateTime()),
                PhoneNumber = patientResponse.PhoneNumber,
                Email = patientResponse.Email,
                Address = patientResponse.Address,
                IsActive = patientResponse.IsActive
            };
        }
    }
}

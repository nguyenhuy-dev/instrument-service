using InstrumentService.Application.DTOs.gRPCs.GetPrivileges;
namespace InstrumentService.Application.Interfaces.gRPCs
{
    public interface IPrivilegeGrpcClient
    {
        Task<IEnumerable<PrivilegeDto>> GetPrivilegesAsync();
    }
}

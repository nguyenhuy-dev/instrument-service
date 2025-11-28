using IAMService.API.gRPC.Protos;
using InstrumentService.Application.DTOs.gRPCs.GetPrivileges;
using InstrumentService.Application.Interfaces.gRPCs;
namespace InstrumentService.Infrastructure.gRPC.Clients
{
    public class PrivilegeGrpcClient(Privilege.PrivilegeClient privilegeClient) : IPrivilegeGrpcClient
    {
        private readonly Privilege.PrivilegeClient _privilegeClient = privilegeClient;

        public async Task<IEnumerable<PrivilegeDto>> GetPrivilegesAsync()
        {
            var response = await _privilegeClient.GetAllPrivilegesAsync(new Empty());
            return response.Privileges.Select(p => new PrivilegeDto
            {
                PrivilegeId = p.PrivilegeId,
                PrivilegeName = p.PrivilegeName,
                Roles =
                [
                    ..p.Roles.Select(r => new RoleDto
                        {
                            RoleId = r.RoleId,
                            RoleCode = r.RoleCode
                        }
                    )
                ]
            });
        }
    }
}

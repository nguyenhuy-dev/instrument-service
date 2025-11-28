namespace InstrumentService.Application.DTOs.gRPCs.GetPrivileges
{
    public class PrivilegeDto
    {
        public int PrivilegeId { get; set; }

        public string PrivilegeName { get; set; } = default!;

        public List<RoleDto> Roles { get; set; } = [];
    }
}

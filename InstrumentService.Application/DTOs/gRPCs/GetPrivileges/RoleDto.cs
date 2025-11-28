namespace InstrumentService.Application.DTOs.gRPCs.GetPrivileges
{
    public class RoleDto
    {
        public int RoleId { get; set; }

        public string RoleCode { get; set; } = default!;
    }
}

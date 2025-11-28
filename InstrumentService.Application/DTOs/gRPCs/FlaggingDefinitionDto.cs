namespace InstrumentService.Application.DTOs.gRPCs
{
    public class FlaggingDefinitionDto
    {
        public int FlaggingDefinitionId { get; set; }

        public string FlagCode { get; set; } = default!;

        public string FlagDescription { get; set; } = default!;
    }
}

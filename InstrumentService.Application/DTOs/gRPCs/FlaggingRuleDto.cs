namespace InstrumentService.Application.DTOs.gRPCs
{
    public class FlaggingRuleDto
    {
        public int FlaggingRuleId { get; set; }

        public int TestDefinitionId { get; set; }

        public int FlaggingDefinitionId { get; set; }

        public double? LowerLimit { get; set; }

        public double? UpperLimit { get; set; }

        public double Tolerance { get; set; }

        public TestDefinitionDto? TestDefinitionDto { get; set; }

        public FlaggingDefinitionDto? FlaggingDefinitionDto { get; set; }
    }
}

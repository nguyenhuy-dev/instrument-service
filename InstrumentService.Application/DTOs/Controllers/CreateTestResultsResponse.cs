using InstrumentService.Application.DTOs.gRPCs;

namespace InstrumentService.Application.DTOs.Controllers;

public class CreateTestResultsResponse(List<TestResultDto> testResults)
{
    public int Count { get; private set; } = testResults.Count;

    public List<TestResultDto> TestResults { get; set; } = testResults;

    public void UpdateTestResults(List<TestResultDto> updatedTestResults)
    {
        Count = updatedTestResults.Count;
        TestResults = updatedTestResults;
    }
}

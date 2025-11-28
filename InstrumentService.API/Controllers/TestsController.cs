using InstrumentService.Application.Interfaces.gRPCs;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace InstrumentService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestsController(
        ITestDefinitionGrpcClient testDefinitionGrpcClient,
        IFlaggingRuleGrpcClient flaggingRuleGrpcClient,
        ITestOrderGrpcClient testOrderGrpcClient,
        IPatientGrpcClient patientGrpcClient,
        ISender sender) : ControllerBase
    {

        private readonly IFlaggingRuleGrpcClient _flaggingRuleGrpcClient = flaggingRuleGrpcClient;

        private readonly IPatientGrpcClient _patientGrpcClient = patientGrpcClient;

        private readonly ISender _sender = sender;
        private readonly ITestDefinitionGrpcClient _testDefinitionGrpcClient = testDefinitionGrpcClient;

        private readonly ITestOrderGrpcClient _testOrderGrpcClient = testOrderGrpcClient;

        //[HttpGet("{testOrderId:Guid}")]
        //public async Task<IActionResult> Get(Guid testOrderId, CancellationToken cancellationToken)
        //{
        //    var command = new CreateTestResultCommand(testOrderId);
        //    var testResults = await _sender.Send(command, cancellationToken);

        //    if (testResults.Count == 0) 
        //        return NotFound();

        //    return Ok(testResults);
        //}
    }
}

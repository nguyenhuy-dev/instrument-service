using InstrumentService.API.Common;
using InstrumentService.API.Middleware;
using InstrumentService.Application.DTOs.Controllers;
using InstrumentService.Application.DTOs.gRPCs;
using InstrumentService.Application.Features.FeatureTestResult.Commands.CreateTestResult;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
namespace InstrumentService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestResultsController(ISender sender) : ControllerBase
    {
        private readonly ISender _sender = sender;

        [HttpPost]
        [Authorize(Policy = "create_test_order")]
        [ProducesResponseType(typeof(ApiResponse<List<TestResultDto>>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> CreateTestResults([FromBody] CreateTestResultsDto createTestResultsDto, CancellationToken cancellationToken)
        {
            var createById = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(createById, out var createByIdGuid))
                throw new InvalidDataException($"Can not parse '{nameof(createById)}' to Guid: {createById}.");

            var command = new CreateTestResultCommand(createTestResultsDto.TestOrderId, createByIdGuid);

            var testResults = await _sender.Send(command, cancellationToken);

            var response = new ApiResponse<CreateTestResultsResponse>
            {
                StatusCode = StatusCodes.Status201Created,
                Message = "Create test results successfully.",
                Data = new CreateTestResultsResponse(testResults)
            };

            return StatusCode(StatusCodes.Status201Created, response);
        }
    }
}

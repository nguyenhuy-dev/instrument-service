using InstrumentService.Application.DTOs.gRPCs;
using InstrumentService.Application.Interfaces.gRPCs;
using Microsoft.Extensions.Logging;
using TestOrderService.API.gRPC.Protos;
namespace InstrumentService.Infrastructure.gRPC.Clients
{
    public class TestOrderGrpcClient(
        TestOrder.TestOrderClient testOrderClient,
        ILogger<TestOrderGrpcClient> logger) : ITestOrderGrpcClient
    {

        private readonly ILogger<TestOrderGrpcClient> _logger = logger;
        private readonly TestOrder.TestOrderClient _testOrderClient = testOrderClient;

        public async Task<TestOrderDto> GetTestOrderByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Loading GetTestOrderByIdAsync gRPC...");

            var request = new TestOrderRequest
            {
                TestOrderId = id.ToString()
            };

            var response = await _testOrderClient.GetTestOrderByIdAsync(request, null, null, cancellationToken);

            var testOrder = MapToTestOrderDto(response);

            _logger.LogInformation("Loaded GetTestOrderByIdAsync gRPC successfully.");

            return testOrder;
        }

        private static TestOrderDto MapToTestOrderDto(TestOrderEntity response)
        {
            return new TestOrderDto
            {
                TestOrderId = Guid.Parse(response.TestOrderId),
                PatientId = Guid.Parse(response.PatientId),
                Status = (StatusTestOrder)response.Status,
                ReviewId = string.IsNullOrEmpty(response.ReviewId) ? null : Guid.Parse(response.ReviewId),
                ReviewAt = response.ReviewAt?.ToDateTime(),
                CreateById = Guid.Parse(response.CreateById),
                CreateAt = response.CreateAt.ToDateTime(),
                UpdateById = string.IsNullOrEmpty(response.UpdateById) ? null : Guid.Parse(response.UpdateById),
                UpdateAt = response.UpdateAt?.ToDateTime(),
                TestOrderDescription = response.TestOrderDescription
            };
        }
    }
}

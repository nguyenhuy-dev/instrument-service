using InstrumentService.Application.DTOs.gRPCs;
using InstrumentService.Application.Exceptions;
using InstrumentService.Application.IntegrationEvents;
using InstrumentService.Application.Interfaces;
using InstrumentService.Application.Interfaces.EventBus;
using InstrumentService.Application.Interfaces.gRPCs;
using InstrumentService.Application.Interfaces.Message;
using InstrumentService.Domain.Entities;
using Microsoft.Extensions.Logging;
using System.Text.Json;
namespace InstrumentService.Application.Features.FeatureTestResult.Commands.CreateTestResult
{
    public class CreateTestResultCommandHandler(
        ILogger<CreateTestResultCommandHandler> logger,
        ITestOrderGrpcClient testOrderGrpcClient,
        IPatientGrpcClient patientGrpcClient,
        ITestDefinitionGrpcClient testDefinitionGrpcClient,
        IFlaggingRuleGrpcClient flaggingRuleGrpcClient,
        ITestResultRawRepository testResultRawRepository,
        IUnitOfWork unitOfWork,
        IEventPublisher eventPublisher)
        : ICommandHandler<CreateTestResultCommand, List<TestResultDto>>
    {

        private readonly IEventPublisher _eventPublisher = eventPublisher;

        private readonly IFlaggingRuleGrpcClient _flaggingRuleGrpcClient = flaggingRuleGrpcClient;

        private readonly ILogger<CreateTestResultCommandHandler> _logger = logger;

        private readonly IPatientGrpcClient _patientGrpcClient = patientGrpcClient;

        private readonly ITestDefinitionGrpcClient _testDefinitionGrpcClient = testDefinitionGrpcClient;

        private readonly ITestOrderGrpcClient _testOrderGrpcClient = testOrderGrpcClient;

        private readonly ITestResultRawRepository _testResultRawRepository = testResultRawRepository;

        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<List<TestResultDto>> Handle(CreateTestResultCommand request, CancellationToken cancellationToken)
        {
            var testOrderId = request.TestOrderId;
            var createdById = request.CreatedById;
            _logger.LogInformation("Creating test results for 'TestOrderId' {TestOrderId}.", testOrderId);

            var testOrder = await _testOrderGrpcClient.GetTestOrderByIdAsync(testOrderId, cancellationToken)
                         ?? throw new BadRequestException("Test order does not exist: 'TestOrderId' {TestOrderId}.", testOrderId.ToString());
            if (testOrder.Status != StatusTestOrder.Pending)
                throw new BadRequestException("This test order is executed.");

            var patient = await _patientGrpcClient.GetPatientByIdAsync(testOrder.PatientId, cancellationToken)
                       ?? throw new BadRequestException("Patient does not exist: 'PatientId' {PatientId}.", testOrder.PatientId.ToString());

            var testsNeedDo = (await _testDefinitionGrpcClient.GetAllTestDefinitions(cancellationToken))
                .Where(t => (t.Gender == null || t.Gender == patient.Gender) && t.IsActive);

            var testResults = await GenerateTestResults(testsNeedDo, createdById, testOrderId, cancellationToken);

            var testResultsWithFlagging = await FlagTestResults(testResults, cancellationToken);

            var testResultRaws = MapToTestResultRaw(testResultsWithFlagging);
            foreach (var testResult in testResultRaws)
            {
                await _testResultRawRepository.CreateTestResultAsync(testResult, cancellationToken);
            }

            var createdTestResultsEvent = new TestResultsCreatedIntegrationEvent
            {
                TestOrderId = testOrderId,
                TestResults = testResultsWithFlagging,
                CreatedBy = createdById
            };
            await _eventPublisher.PublishAsync(createdTestResultsEvent);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Created test results for 'TestOrderId' {TestOrderId} successfully.", testOrderId);

            return testResultsWithFlagging;
        }

        private static List<TestResultRaw> MapToTestResultRaw(List<TestResultDto> testResultsWithFlagging)
        {
            var testResultRaws = new List<TestResultRaw>();
            testResultRaws.AddRange(testResultsWithFlagging.Select(t => new TestResultRaw
                {
                    TestResultRawId = Guid.NewGuid(),
                    TestResultId = t.TestResultId,
                    TestOrderId = t.TestOrderId,
                    Message = JsonSerializer.Serialize(t, t.GetType()),
                    CreatedBy = t.CreatedBy,
                    CreatedAt = t.CreatedAt
                }
            ));

            return testResultRaws;
        }

        private async Task<List<TestResultDto>> FlagTestResults(List<TestResultDto> testResults, CancellationToken cancellationToken)
        {
            foreach (var testResult in testResults)
            {
                var flagList = await _flaggingRuleGrpcClient.GetFlaggingRulesByTestDefinitionIdAsync(testResult.TestDefinitionId, cancellationToken);
                foreach (var flagRule in flagList)
                {
                    if (testResult.Value >= flagRule.LowerLimit && testResult.Value <= flagRule.UpperLimit)
                    {
                        testResult.Flag = flagRule.FlaggingDefinitionDto!.FlagCode;
                        break;
                    }
                }
            }

            return testResults;
        }

        private async Task<List<TestResultDto>> GenerateTestResults(IEnumerable<TestDefinitionDto> testsNeedDo, Guid userId, Guid testOrderId, CancellationToken cancellationToken)
        {
            var testResults = testsNeedDo.Select(async tn =>
            {
                var value = await GenerateValue(tn, cancellationToken);
                var epsilon = 0.000001;
                return Math.Abs(value - 0) < epsilon ? null : new TestResultDto
                {
                    TestResultId = Guid.NewGuid(),
                    Value = value,
                    Flag = string.Empty,
                    Status = default,
                    TestDefinitionId = tn.TestDefinitionId,
                    TestOrderId = testOrderId,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow
                };
            });

            var testResultArray = await Task.WhenAll(testResults);
            return [.. testResultArray.Where(t => t != null)];
        }

        private async Task<double> GenerateValue(TestDefinitionDto tn, CancellationToken cancellationToken)
        {
            var flaggingRules = await _flaggingRuleGrpcClient.GetFlaggingRulesByTestDefinitionIdAsync(tn.TestDefinitionId, cancellationToken);

            var flaggingRule = flaggingRules.FirstOrDefault(f => f.FlaggingDefinitionDto?.FlagCode == "N");
            if (flaggingRule == null)
                return 0;

            var minRandom = flaggingRule.LowerLimit!.Value - flaggingRule.Tolerance;
            var maxRandom = flaggingRule.UpperLimit!.Value + flaggingRule.Tolerance;
            var value = GetRandomDouble(minRandom, maxRandom);
            value = Math.Round(value, 1);

            return value;
        }

        private static double GetRandomDouble(double min, double max)
        {
            var random = new Random();
            var randomValue = min + random.NextDouble() * (max - min);

            return randomValue;
        }
    }
}

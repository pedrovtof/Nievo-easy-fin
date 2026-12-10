using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Tests.Build.Request;
using NievoEasyFin.Tests.Mocks.Database;
using NievoEasyFin.Tests.Mocks.Fakers;
using Xunit.Abstractions;

namespace NievoEasyFin.Tests.API.Core.Public;

/// <summary>
/// Unit and integration tests for <see cref="NievoEasyFin.Application.Services.Base.PaymentService.GetPaymentScheduler"/>.
/// </summary>
public class GetPaymentSchedulerAsyncTest : AccountsServiceTestBase
{
    /// <summary>
    /// Initializes a new instance of the test class with xUnit output logging.
    /// </summary>
    /// <param name="output">The xUnit test output helper.</param>
    public GetPaymentSchedulerAsyncTest(ITestOutputHelper output) : base(output) { }

    #region BadRequest Errors

    /// <summary>
    /// Verifies that an invalid page number returns HTTP 400 BadRequest.
    /// </summary>
    [Fact(DisplayName = "GetPaymentScheduler When Page Is Invalid Returns BadRequest")]
    public async Task GetPaymentScheduler_WhenPageIsInvalid_ReturnsBadRequest()
    {
        // Arrange
        var request = new GetPaymentSchedulerRequestBuilder().WithInvalidPage();
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.GetPaymentScheduler(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = (BadRequestObjectResult)result;
        var response = (ResponseApiError)badRequest.Value!;
        response.Messages.Should().Contain(e => e.Contains("The specified condition was not met for 'Page'."));
        LogTestResult(nameof(GetPaymentScheduler_WhenPageIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    /// <summary>
    /// Verifies that a page size below the minimum returns HTTP 400 BadRequest.
    /// </summary>
    [Fact(DisplayName = "GetPaymentScheduler When PageSize Is Invalid Returns BadRequest")]
    public async Task GetPaymentScheduler_WhenPageSizeIsInvalid_ReturnsBadRequest()
    {
        // Arrange
        var request = new GetPaymentSchedulerRequestBuilder().WithInvalidPageSize();
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.GetPaymentScheduler(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = (BadRequestObjectResult)result;
        var response = (ResponseApiError)badRequest.Value!;
        response.Messages.Should().Contain(e => e.Contains("The specified condition was not met for 'Page Size'."));
        LogTestResult(nameof(GetPaymentScheduler_WhenPageSizeIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    /// <summary>
    /// Verifies that a page size exceeding the maximum limit of 50 returns HTTP 400 BadRequest.
    /// </summary>
    [Fact(DisplayName = "GetPaymentScheduler When PageSize Exceeds Limit Returns BadRequest")]
    public async Task GetPaymentScheduler_WhenPageSizeExceedsLimit_ReturnsBadRequest()
    {
        // Arrange
        var request = new GetPaymentSchedulerRequestBuilder().WithPageSizeAboveLimit();
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.GetPaymentScheduler(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = (BadRequestObjectResult)result;
        var response = (ResponseApiError)badRequest.Value!;
        response.Messages.Should().Contain(e => e.Contains("The specified condition was not met for 'Page Size'."));
        LogTestResult(nameof(GetPaymentScheduler_WhenPageSizeExceedsLimit_ReturnsBadRequest), result, passed: true);
    }

    #endregion

    #region Success

    /// <summary>
    /// Verifies that an empty catalog returns HTTP 200 OK with an empty paginated response.
    /// </summary>
    [Fact(DisplayName = "GetPaymentScheduler When No Schedulers Exist Returns Ok With Empty List")]
    public async Task GetPaymentScheduler_WhenNoSchedulersExist_ReturnsOkWithEmptyList()
    {
        // Arrange
        var request = new GetPaymentSchedulerRequestBuilder();
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.GetPaymentScheduler(request);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = (OkObjectResult)result;
        okResult.Value.Should().BeOfType<ResponseApiSucess>();

        var response = (ResponseApiSucess)okResult.Value!;
        response.Data.Should().BeAssignableTo<ResponsePaginationBase<GetSchedulerTypeAsyncResponse>>();

        var data = (ResponsePaginationBase<GetSchedulerTypeAsyncResponse>)response.Data;
        data.Items.Should().BeEmpty();
        data.Records.Should().Be(0);
        LogTestResult(nameof(GetPaymentScheduler_WhenNoSchedulersExist_ReturnsOkWithEmptyList), result, passed: true);
    }

    /// <summary>
    /// Verifies that active scheduler types are returned ordered by identifier in a paginated HTTP 200 OK response.
    /// </summary>
    [Fact(DisplayName = "GetPaymentScheduler With Valid Request Returns Ok With Data")]
    public async Task GetPaymentScheduler_WithValidRequest_ReturnsOkWithData()
    {
        // Arrange
        var request = new GetPaymentSchedulerRequestBuilder();
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var schedulers = SchedulerTypeEntityFaker.Create().Generate(2);
        origin.SchedulerType.AddRange(schedulers);

        await origin.SaveChangesAsync();
        await SyncCoreToAttachedDatabasesAsync(origin);

        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.GetPaymentScheduler(request);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = (OkObjectResult)result;
        okResult.Value.Should().BeOfType<ResponseApiSucess>();

        var response = (ResponseApiSucess)okResult.Value!;
        response.Data.Should().BeAssignableTo<ResponsePaginationBase<GetSchedulerTypeAsyncResponse>>();

        var data = (ResponsePaginationBase<GetSchedulerTypeAsyncResponse>)response.Data;
        data.Items.Should().NotBeEmpty();
        data.Items.Should().HaveCount(2);
        data.Records.Should().Be(2);
        data.Items.Select(x => x.Id).Should().Equal(schedulers.OrderBy(s => s.Id).Select(s => s.Id));
        LogTestResult(nameof(GetPaymentScheduler_WithValidRequest_ReturnsOkWithData), result, passed: true);
    }

    #endregion
}

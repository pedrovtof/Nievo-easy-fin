using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Application.Interfaces.Services;
using NievoEasyFin.Application.Services.Security;
using NievoEasyFin.Core.Controllers.Public;
using NievoEasyFin.Tests.Build.Request;
using NSubstitute;
using Xunit.Abstractions;

namespace NievoEasyFin.Tests.API.Core.Public;

public class PaymentControllerPublicTest
{
    private readonly IPaymentService _mockPaymentService;
    private readonly JsonWebTokenService _jwtService;
    private readonly PaymentController _controller;
    private readonly ITestOutputHelper _output;

    public PaymentControllerPublicTest(ITestOutputHelper output)
    {
        _output = output;
        _mockPaymentService = Substitute.For<IPaymentService>();
        _jwtService = new JsonWebTokenService(null!);
        _controller = new PaymentController(_mockPaymentService, _jwtService);
    }

    [Fact(DisplayName = "GetPaymentTransactionStatus calls IPaymentService and returns Ok")]
    public async Task GetPaymentTransactionStatus_ValidRequest_CallsServiceAndReturnsResult()
    {
        // Arrange
        var expected = new OkObjectResult(new ResponseApiSucess("ok"));
        _mockPaymentService.GetPaymentTransactionStatus(Arg.Any<GetPaymentTransactionStatusRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var request = new GetPaymentTransactionStatusRequestBuilder();

        // Act
        var result = await _controller.GetPaymentTransactionStatus("fake-token", request);

        // Assert
        result.Should().BeSameAs(expected);
        await _mockPaymentService.Received(1).GetPaymentTransactionStatus(request);
    }

    [Fact(DisplayName = "GetPaymentTransactionType calls IPaymentService and returns Ok")]
    public async Task GetPaymentTransactionType_ValidRequest_CallsServiceAndReturnsResult()
    {
        // Arrange
        var expected = new OkObjectResult(new ResponseApiSucess("ok"));
        _mockPaymentService.GetPaymentTransactionType(Arg.Any<GetPaymentTransactionTypeRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var request = new GetPaymentTransactionTypeRequestBuilder();

        // Act
        var result = await _controller.GetPaymentTransactionType("fake-token", request);

        // Assert
        result.Should().BeSameAs(expected);
        await _mockPaymentService.Received(1).GetPaymentTransactionType(request);
    }

    [Fact(DisplayName = "GetPaymentScheduler calls IPaymentService and returns Ok")]
    public async Task GetPaymentScheduler_ValidRequest_CallsServiceAndReturnsResult()
    {
        // Arrange
        var expected = new OkObjectResult(new ResponseApiSucess("ok"));
        _mockPaymentService.GetPaymentScheduler(Arg.Any<GetPaymentSchedulerRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var request = new GetPaymentSchedulerRequestBuilder();

        // Act
        var result = await _controller.GetPaymentScheduler("fake-token", request);

        // Assert
        result.Should().BeSameAs(expected);
        await _mockPaymentService.Received(1).GetPaymentScheduler(request);
    }

    [Fact(DisplayName = "PostPaymentTransaction calls IPaymentService and returns Ok")]
    public async Task PostPaymentTransaction_ValidRequest_CallsServiceAndReturnsResult()
    {
        // Arrange
        var expected = new OkObjectResult(new ResponseApiSucess("ok"));
        _mockPaymentService.PostPaymentTransaction(Arg.Any<PostPaymentTransactionRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var request = new PostPaymentTransactionRequestBuilder();

        // Act
        var result = await _controller.PostPaymentTransaction("fake-token", request);

        // Assert
        result.Should().BeSameAs(expected);
        await _mockPaymentService.Received(1).PostPaymentTransaction(request);

        _output.WriteLine($"[PASS] {nameof(PostPaymentTransaction_ValidRequest_CallsServiceAndReturnsResult)} | Status={expected.StatusCode} | Content={JsonSerializer.Serialize(expected.Value)}");
    }

    [Fact(DisplayName = "PostPaymentTransaction forwards NotFound when card does not belong to selected bank")]
    public async Task PostPaymentTransaction_CardFromDifferentBank_ForwardsNotFound()
    {
        // Arrange
        var expected = new NotFoundObjectResult(new ResponseApiError(
            new List<string> { EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_FOR_THIS_BANK.GetDescription() }
        ));
        _mockPaymentService.PostPaymentTransaction(Arg.Any<PostPaymentTransactionRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var request = new PostPaymentTransactionRequestBuilder().WithEmail("");
        var token = new JwtSecurityToken(claims: new[] { new Claim("email", "paypost@nievo.com") });
        var bearer = $"Bearer {new JwtSecurityTokenHandler().WriteToken(token)}";

        // Act
        var result = await _controller.PostPaymentTransaction(bearer, request);

        // Assert
        result.Should().BeSameAs(expected);
        request.GetEmail().Should().Be("paypost@nievo.com");
        await _mockPaymentService.Received(1).PostPaymentTransaction(request);

        _output.WriteLine($"[PASS] {nameof(PostPaymentTransaction_CardFromDifferentBank_ForwardsNotFound)} | Status={expected.StatusCode} | Content={JsonSerializer.Serialize(expected.Value)}");
    }

    [Fact(DisplayName = "GetPaymentTransaction calls IPaymentService and returns Ok")]
    public async Task GetPaymentTransaction_ValidRequest_CallsServiceAndReturnsResult()
    {
        // Arrange
        var expected = new OkObjectResult(new ResponseApiSucess("ok"));
        _mockPaymentService.GetPaymentTransaction(Arg.Any<GetPaymentTransactionRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var request = new GetPaymentTransactionRequestBuilder();

        // Act
        var result = await _controller.GetPaymentTransaction("fake-token", request);

        // Assert
        result.Should().BeSameAs(expected);
        await _mockPaymentService.Received(1).GetPaymentTransaction(request);
    }

    [Fact(DisplayName = "GetPaymentTransactionSituation calls IPaymentService and returns Ok")]
    public async Task GetPaymentTransactionSituation_ValidRequest_CallsServiceAndReturnsResult()
    {
        // Arrange
        var expected = new OkObjectResult(new ResponseApiSucess("ok"));
        _mockPaymentService.GetPaymentTransactionSituation(Arg.Any<GetPaymentTransactionSituationRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var request = new GetPaymentTransactionSituationRequestBuilder();

        // Act
        var result = await _controller.GetPaymentTransactionSituation("fake-token", request);

        // Assert
        result.Should().BeSameAs(expected);
        await _mockPaymentService.Received(1).GetPaymentTransactionSituation(request);
    }

    [Fact(DisplayName = "PatchPaymentTransaction extracts JWT email claim, calls IPaymentService, and returns Ok")]
    public async Task PatchPaymentTransaction_ValidRequest_CallsServiceAndReturnsResult()
    {
        // Arrange
        var payload = new PatchPaymentTransactionResponse(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_200_UPDATED);
        var expected = new OkObjectResult(new ResponseApiSucess(payload));
        _mockPaymentService.PatchPaymentTransaction(Arg.Any<PatchPaymentTransactionRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var request = new PatchPaymentTransactionRequestBuilder().WithEmail("");
        var token = new JwtSecurityToken(claims: new[] { new Claim("email", "payuser@nievo.com") });
        var bearer = $"Bearer {new JwtSecurityTokenHandler().WriteToken(token)}";

        // Act
        var result = await _controller.PatchPaymentTransaction(bearer, request);

        // Assert
        result.Should().BeSameAs(expected);
        request.GetEmail().Should().Be("payuser@nievo.com");
        await _mockPaymentService.Received(1).PatchPaymentTransaction(request);

        _output.WriteLine($"[PASS] {nameof(PatchPaymentTransaction_ValidRequest_CallsServiceAndReturnsResult)} | Status={expected.StatusCode} | Content={JsonSerializer.Serialize(expected.Value)}");
    }

    [Fact(DisplayName = "PatchPaymentTransaction forwards BadRequest from IPaymentService")]
    public async Task PatchPaymentTransaction_ValidationError_ForwardsBadRequest()
    {
        // Arrange
        var expected = new BadRequestObjectResult(new ResponseApiError(
            new List<string> { EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID.GetDescription() }
        ));
        _mockPaymentService.PatchPaymentTransaction(Arg.Any<PatchPaymentTransactionRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var request = new PatchPaymentTransactionRequestBuilder().WithId(Guid.Empty);

        // Act
        var result = await _controller.PatchPaymentTransaction("fake-token", request);

        // Assert
        result.Should().BeSameAs(expected);
        await _mockPaymentService.Received(1).PatchPaymentTransaction(request);

        _output.WriteLine($"[PASS] {nameof(PatchPaymentTransaction_ValidationError_ForwardsBadRequest)} | Status={expected.StatusCode} | Content={JsonSerializer.Serialize(expected.Value)}");
    }

    [Fact(DisplayName = "PatchPaymentTransaction forwards NotFound from IPaymentService")]
    public async Task PatchPaymentTransaction_NotFound_ForwardsNotFound()
    {
        // Arrange
        var expected = new NotFoundObjectResult(new ResponseApiError(
            new List<string> { EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_NOT_FOUND.GetDescription() }
        ));
        _mockPaymentService.PatchPaymentTransaction(Arg.Any<PatchPaymentTransactionRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var request = new PatchPaymentTransactionRequestBuilder();

        // Act
        var result = await _controller.PatchPaymentTransaction("fake-token", request);

        // Assert
        result.Should().BeSameAs(expected);
        await _mockPaymentService.Received(1).PatchPaymentTransaction(request);

        _output.WriteLine($"[PASS] {nameof(PatchPaymentTransaction_NotFound_ForwardsNotFound)} | Status={expected.StatusCode} | Content={JsonSerializer.Serialize(expected.Value)}");
    }

    [Fact(DisplayName = "DeletePaymentTransaction extracts JWT email claim, calls IPaymentService, and returns Ok")]
    public async Task DeletePaymentTransaction_ValidRequest_CallsServiceAndReturnsResult()
    {
        // Arrange
        var payload = new DeletePaymentTransactionResponse(EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_200_DELETED);
        var expected = new OkObjectResult(new ResponseApiSucess(payload));
        _mockPaymentService.DeletePaymentTransaction(Arg.Any<DeletePaymentTransactionRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var request = new DeletePaymentTransactionRequestBuilder().WithEmail("");
        var token = new JwtSecurityToken(claims: new[] { new Claim("email", "paydelete@nievo.com") });
        var bearer = $"Bearer {new JwtSecurityTokenHandler().WriteToken(token)}";

        // Act
        var result = await _controller.DeletePaymentTransaction(bearer, request);

        // Assert
        result.Should().BeSameAs(expected);
        request.GetEmail().Should().Be("paydelete@nievo.com");
        await _mockPaymentService.Received(1).DeletePaymentTransaction(request);

        _output.WriteLine($"[PASS] {nameof(DeletePaymentTransaction_ValidRequest_CallsServiceAndReturnsResult)} | Status={expected.StatusCode} | Content={JsonSerializer.Serialize(expected.Value)}");
    }

    [Fact(DisplayName = "DeletePaymentTransaction forwards BadRequest from IPaymentService")]
    public async Task DeletePaymentTransaction_AlreadyCancelledOrInvalid_ForwardsBadRequest()
    {
        // Arrange
        var expected = new BadRequestObjectResult(new ResponseApiError(
            new List<string> { EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_ALREADY_CANCELLED.GetDescription() }
        ));
        _mockPaymentService.DeletePaymentTransaction(Arg.Any<DeletePaymentTransactionRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var request = new DeletePaymentTransactionRequestBuilder();

        // Act
        var result = await _controller.DeletePaymentTransaction("fake-token", request);

        // Assert
        result.Should().BeSameAs(expected);
        await _mockPaymentService.Received(1).DeletePaymentTransaction(request);

        _output.WriteLine($"[PASS] {nameof(DeletePaymentTransaction_AlreadyCancelledOrInvalid_ForwardsBadRequest)} | Status={expected.StatusCode} | Content={JsonSerializer.Serialize(expected.Value)}");
    }

    [Fact(DisplayName = "DeletePaymentTransaction forwards NotFound from IPaymentService")]
    public async Task DeletePaymentTransaction_NotFound_ForwardsNotFound()
    {
        // Arrange
        var expected = new NotFoundObjectResult(new ResponseApiError(
            new List<string> { EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_NOT_FOUND.GetDescription() }
        ));
        _mockPaymentService.DeletePaymentTransaction(Arg.Any<DeletePaymentTransactionRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var request = new DeletePaymentTransactionRequestBuilder();

        // Act
        var result = await _controller.DeletePaymentTransaction("fake-token", request);

        // Assert
        result.Should().BeSameAs(expected);
        await _mockPaymentService.Received(1).DeletePaymentTransaction(request);

        _output.WriteLine($"[PASS] {nameof(DeletePaymentTransaction_NotFound_ForwardsNotFound)} | Status={expected.StatusCode} | Content={JsonSerializer.Serialize(expected.Value)}");
    }
}

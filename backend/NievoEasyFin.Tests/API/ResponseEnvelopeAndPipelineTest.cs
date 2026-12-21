using System.Text.Json;
using FluentAssertions;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using NievoEasyFin.Application.Extensions;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Response;
using Xunit.Abstractions;

namespace NievoEasyFin.Tests.API;

/// <summary>
/// Unit tests validating <see cref="ResponseApiSucess"/>, <see cref="ResponseApiError"/>,
/// <see cref="EnumErrosApi"/> ID stability, and <see cref="ApiResponsePipelineExtensions"/>.
/// </summary>
public class ResponseEnvelopeAndPipelineTest
{
    private readonly ITestOutputHelper _output;

    public ResponseEnvelopeAndPipelineTest(ITestOutputHelper output)
    {
        _output = output;
    }

    private void LogPayload(string scenario, int statusCode, object? payload)
    {
        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });
        _output.WriteLine($"[PASS] {scenario}");
        _output.WriteLine($"StatusCode: {statusCode}");
        _output.WriteLine($"Content: {json}");
    }

    #region Enum Stability

    [Fact(DisplayName = "EnumErrosApi preserves all pre-existing numeric IDs and appends new entries starting at 326")]
    public void EnumErrosApi_ExistingIdsUnchanged_AndNewEntriesAppendedAtBottom()
    {
        ((int)EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_400_NAME_EMPTY_NULL).Should().Be(0);
        ((int)EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_200_DELETED).Should().Be(322);
        ((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_WITH_THIS_BANK).Should().Be(325);
        ((int)EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_200_SUCCESS).Should().Be(326);
        ((int)EnumErrosApi.API_500_INTERNAL_SERVER_ERROR).Should().Be(360);
        ((int)EnumErrosApi.HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE).Should().Be(361);
        EnumErrosApi.HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE.GetDescription().Should().Be("Analytics service is alive.");
        ((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL).Should().Be(362);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_EMAIL).Should().Be(363);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE).Should().Be(364);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE).Should().Be(365);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_FROM_DATE).Should().Be(366);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_TO_DATE).Should().Be(367);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_DATE_RANGE).Should().Be(368);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_RANGE).Should().Be(369);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_UNEXPECTED_QUERY_FILTER).Should().Be(370);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND).Should().Be(371);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_200_SUCCESS).Should().Be(372);
        EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_200_SUCCESS.GetDescription()
            .Should().Be("Payment summary balance retrieved successfully.");

        ((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL).Should().Be(373);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_EMAIL).Should().Be(374);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE).Should().Be(375);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE).Should().Be(376);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_TRANSACTION_STATUS_ID).Should().Be(377);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_TRANSACTION_SITUATION_ID).Should().Be(378);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_START_PERIOD).Should().Be(379);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_START_PERIOD_FORMAT).Should().Be(380);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_END_PERIOD).Should().Be(381);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_END_PERIOD_FORMAT).Should().Be(382);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_UNEXPECTED_QUERY_FILTER).Should().Be(383);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PERIOD_RANGE).Should().Be(384);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_MONTHS).Should().Be(385);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_LOOKBACK).Should().Be(386);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND).Should().Be(387);
        ((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_200_SUCCESS).Should().Be(388);
        EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_200_SUCCESS.GetDescription()
            .Should().Be("Payment summary goals retrieved successfully.");

        LogPayload(nameof(EnumErrosApi_ExistingIdsUnchanged_AndNewEntriesAppendedAtBottom), 200, new
        {
            first = (int)EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_400_NAME_EMPTY_NULL,
            lastOriginal = (int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_WITH_THIS_BANK,
            firstNew = (int)EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_200_SUCCESS,
            lastGlobalPipeline = (int)EnumErrosApi.API_500_INTERNAL_SERVER_ERROR,
            analyticsHealthCheckAlive = (int)EnumErrosApi.HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE,
            analyticsSummaryFirst = (int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL,
            analyticsSummarySuccess = (int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_200_SUCCESS,
            analyticsSummaryGoalsFirst = (int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL,
            analyticsSummaryGoalsSuccess = (int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_200_SUCCESS
        });
    }

    #endregion

    #region ResponseApiSucess

    [Fact(DisplayName = "ResponseApiSucess serializes success, data, and code array with single enum ID")]
    public void ResponseApiSucess_SingleEnumCode_SerializesExpectedSchema()
    {
        var envelope = new ResponseApiSucess(
            new { token = "sample-jwt-token" },
            EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_200_SUCCESS
        );

        envelope.Success.Should().BeTrue();
        envelope.Code.Should().ContainSingle().Which.Should().Be((int)EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_200_SUCCESS);

        var json = JsonSerializer.Serialize(envelope);
        using var doc = JsonDocument.Parse(json);
        doc.RootElement.GetProperty("success").GetBoolean().Should().BeTrue();
        doc.RootElement.GetProperty("data").GetProperty("token").GetString().Should().Be("sample-jwt-token");
        doc.RootElement.GetProperty("code").EnumerateArray().Select(e => e.GetInt32())
            .Should().Equal((int)EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_200_SUCCESS);

        LogPayload(nameof(ResponseApiSucess_SingleEnumCode_SerializesExpectedSchema), 200, envelope);
    }

    [Fact(DisplayName = "ResponseApiSucess supports multiple enum codes and numeric code collections")]
    public void ResponseApiSucess_MultipleEnumAndIntCodes_PreservesOrder()
    {
        var fromEnums = new ResponseApiSucess("ok", new[]
        {
            EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_201_CREATED,
            EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_200_SUCCESS
        });
        fromEnums.Code.Should().Equal(
            (int)EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_201_CREATED,
            (int)EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_200_SUCCESS
        );

        var fromInts = new ResponseApiSucess("ok", new[] { 10, 20 });
        fromInts.Code.Should().Equal(10, 20);

        LogPayload(nameof(ResponseApiSucess_MultipleEnumAndIntCodes_PreservesOrder), 200, fromEnums);
    }

    #endregion

    #region ResponseApiError

    [Fact(DisplayName = "ResponseApiError from single enum populates messages, errors count, and code array")]
    public void ResponseApiError_SingleEnum_SerializesExpectedSchema()
    {
        var envelope = new ResponseApiError(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID);

        envelope.Error.Should().BeTrue();
        envelope.Errors.Should().Be(1);
        envelope.Messages.Should().Equal(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID.GetDescription());
        envelope.Code.Should().Equal((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID);

        var json = JsonSerializer.Serialize(envelope);
        using var doc = JsonDocument.Parse(json);
        doc.RootElement.GetProperty("error").GetBoolean().Should().BeTrue();
        doc.RootElement.GetProperty("errors").GetInt32().Should().Be(1);
        doc.RootElement.GetProperty("messages").EnumerateArray().Select(e => e.GetString())
            .Should().Equal(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID.GetDescription());
        doc.RootElement.GetProperty("code").EnumerateArray().Select(e => e.GetInt32())
            .Should().Equal((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID);

        LogPayload(nameof(ResponseApiError_SingleEnum_SerializesExpectedSchema), 400, envelope);
    }

    [Fact(DisplayName = "ResponseApiError from multiple enums preserves message/code order and errors count")]
    public void ResponseApiError_MultipleEnums_PreservesOrderAndCount()
    {
        var envelope = new ResponseApiError(new[]
        {
            EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_404_USER_NOT_FOUND,
            EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_404_USER_BLOCKED
        });

        envelope.Error.Should().BeTrue();
        envelope.Errors.Should().Be(2);
        envelope.Messages.Should().Equal(
            EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_404_USER_NOT_FOUND.GetDescription(),
            EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_404_USER_BLOCKED.GetDescription()
        );
        envelope.Code.Should().Equal(
            (int)EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_404_USER_NOT_FOUND,
            (int)EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_404_USER_BLOCKED
        );

        LogPayload(nameof(ResponseApiError_MultipleEnums_PreservesOrderAndCount), 404, envelope);
    }

    [Fact(DisplayName = "ResponseApiError from ValidationFailure resolves numeric, enum-name, and unmapped fallback codes")]
    public void ResponseApiError_ValidationFailures_ResolvesCodesInOrder()
    {
        var failures = new List<ValidationFailure>
        {
            new("Id", "Invalid transaction id")
            {
                ErrorCode = ((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID).ToString()
            },
            new("Amount", "Invalid amount")
            {
                ErrorCode = nameof(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_AMOUNT)
            },
            new("Other", "Unmapped validator rule")
            {
                ErrorCode = "NotEmptyValidator"
            }
        };

        var envelope = new ResponseApiError(failures);

        envelope.Errors.Should().Be(3);
        envelope.Messages.Should().Equal("Invalid transaction id", "Invalid amount", "Unmapped validator rule");
        envelope.Code.Should().Equal(
            (int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID,
            (int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_AMOUNT,
            (int)EnumErrosApi.API_400_VALIDATION_ERROR
        );

        LogPayload(nameof(ResponseApiError_ValidationFailures_ResolvesCodesInOrder), 400, envelope);
    }

    #endregion

    #region Global API Pipeline

    [Fact(DisplayName = "BuildInvalidModelStateResult wraps ModelState errors with API_400_INVALID_REQUEST_MODEL")]
    public void BuildInvalidModelStateResult_WithErrors_ReturnsStandardizedBadRequest()
    {
        var modelState = new ModelStateDictionary();
        modelState.AddModelError("amount", "The JSON value could not be converted to System.Decimal.");
        modelState.AddModelError("id", "The value 'not-a-guid' is not valid.");

        var actionContext = new ActionContext(
            new DefaultHttpContext(),
            new RouteData(),
            new ActionDescriptor(),
            modelState
        );

        var result = ApiResponsePipelineExtensions.BuildInvalidModelStateResult(actionContext);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Error.Should().BeTrue();
        response.Errors.Should().Be(2);
        response.Messages.Should().HaveCount(2);
        response.Code.Should().Equal(
            (int)EnumErrosApi.API_400_INVALID_REQUEST_MODEL,
            (int)EnumErrosApi.API_400_INVALID_REQUEST_MODEL
        );

        LogPayload(nameof(BuildInvalidModelStateResult_WithErrors_ReturnsStandardizedBadRequest), 400, response);
    }

    [Fact(DisplayName = "BuildInvalidModelStateResult falls back to enum description when ModelState has no message text")]
    public void BuildInvalidModelStateResult_EmptyModelState_UsesDefaultEnumMessage()
    {
        var actionContext = new ActionContext(
            new DefaultHttpContext(),
            new RouteData(),
            new ActionDescriptor(),
            new ModelStateDictionary()
        );

        var result = ApiResponsePipelineExtensions.BuildInvalidModelStateResult(actionContext);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Errors.Should().Be(1);
        response.Messages.Should().Equal(EnumErrosApi.API_400_INVALID_REQUEST_MODEL.GetDescription());
        response.Code.Should().Equal((int)EnumErrosApi.API_400_INVALID_REQUEST_MODEL);

        LogPayload(nameof(BuildInvalidModelStateResult_EmptyModelState_UsesDefaultEnumMessage), 400, response);
    }

    [Fact(DisplayName = "CreateStandardizedJwtBearerEvents writes 401 and 403 ResponseApiError envelopes with enum codes")]
    public async Task CreateStandardizedJwtBearerEvents_ChallengeAndForbidden_ReturnStandardizedEnvelopes()
    {
        var events = ApiResponsePipelineExtensions.CreateStandardizedJwtBearerEvents();
        var scheme = new AuthenticationScheme(JwtBearerDefaults.AuthenticationScheme, null, typeof(JwtBearerHandler));
        var options = new JwtBearerOptions();

        // 401 Challenge
        var challengeHttp = new DefaultHttpContext();
        challengeHttp.Response.Body = new MemoryStream();
        var challengeContext = new JwtBearerChallengeContext(challengeHttp, scheme, options, new AuthenticationProperties());
        await events.OnChallenge(challengeContext);

        challengeHttp.Response.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
        challengeHttp.Response.Body.Position = 0;
        var challengeResponse = JsonSerializer.Deserialize<ResponseApiError>(await new StreamReader(challengeHttp.Response.Body).ReadToEndAsync())!;
        challengeResponse.Error.Should().BeTrue();
        challengeResponse.Errors.Should().Be(1);
        challengeResponse.Messages.Should().Equal(EnumErrosApi.API_401_UNAUTHORIZED.GetDescription());
        challengeResponse.Code.Should().Equal((int)EnumErrosApi.API_401_UNAUTHORIZED);

        // 403 Forbidden
        var forbiddenHttp = new DefaultHttpContext();
        forbiddenHttp.Response.Body = new MemoryStream();
        var forbiddenContext = new ForbiddenContext(forbiddenHttp, scheme, options);
        await events.OnForbidden(forbiddenContext);

        forbiddenHttp.Response.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        forbiddenHttp.Response.Body.Position = 0;
        var forbiddenResponse = JsonSerializer.Deserialize<ResponseApiError>(await new StreamReader(forbiddenHttp.Response.Body).ReadToEndAsync())!;
        forbiddenResponse.Error.Should().BeTrue();
        forbiddenResponse.Errors.Should().Be(1);
        forbiddenResponse.Messages.Should().Equal(EnumErrosApi.API_403_FORBIDDEN.GetDescription());
        forbiddenResponse.Code.Should().Equal((int)EnumErrosApi.API_403_FORBIDDEN);

        LogPayload(nameof(CreateStandardizedJwtBearerEvents_ChallengeAndForbidden_ReturnStandardizedEnvelopes), 401, new
        {
            unauthorized = challengeResponse,
            forbidden = forbiddenResponse
        });
    }

    [Fact(DisplayName = "WriteInternalServerErrorAsync returns 500 ResponseApiError envelope with API_500_INTERNAL_SERVER_ERROR")]
    public async Task WriteInternalServerErrorAsync_WritesStandardized500Response()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Response.Body = new MemoryStream();

        await ApiResponsePipelineExtensions.WriteInternalServerErrorAsync(httpContext);

        httpContext.Response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        httpContext.Response.Body.Position = 0;
        var body = await new StreamReader(httpContext.Response.Body).ReadToEndAsync();
        var response = JsonSerializer.Deserialize<ResponseApiError>(body)!;

        response.Error.Should().BeTrue();
        response.Errors.Should().Be(1);
        response.Messages.Should().Equal("Ops, our system could may be with problems, try again later.");
        response.Messages.Should().Equal(EnumErrosApi.API_500_INTERNAL_SERVER_ERROR.GetDescription());
        response.Code.Should().Equal((int)EnumErrosApi.API_500_INTERNAL_SERVER_ERROR);

        LogPayload(nameof(WriteInternalServerErrorAsync_WritesStandardized500Response), 500, response);
    }

    #endregion
}

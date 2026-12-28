using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Garmin.Connect.Auth;

namespace Garmin.Connect.Tests.Client;

public class DateRangeTests
{
    /// <summary>Records each request. Answers with one empty entry, or an empty object for HRV.</summary>
    private sealed class RecordingApi : HttpMessageHandler
    {
        public readonly List<HttpRequestMessage> Requests = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Requests.Add(request);
            var json = request.RequestUri!.AbsolutePath.StartsWith("/hrv-service/") ? "{}" : "[{}]";
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            });
        }
    }

    private sealed class SavedDiToken : ITokenCache
    {
        private readonly DiOAuthToken _token = new()
        {
            AccessToken = "access",
            RefreshToken = "refresh",
            ClientId = "client",
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(20),
            RefreshTokenExpiresAt = DateTimeOffset.UtcNow.AddDays(20)
        };

        public Task<OAuth2Token> GetOAuth2Token(CancellationToken cancellationToken) => Task.FromResult<OAuth2Token>(null!);
        public Task SetOAuth2Token(OAuth2Token token, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<DiOAuthToken> GetDiToken(CancellationToken cancellationToken) => Task.FromResult(_token);
    }

    private static (GarminConnectClient Client, RecordingApi Api) CreateClient(string domain = BasicAuthParameters.GlobalDomain)
    {
        var api = new RecordingApi();
        var context = new GarminConnectContext(new HttpClient(api),
            new BasicAuthParameters("user", "pass") { Domain = domain }, new NotImplementedMfaCode(), new SavedDiToken());

        return (new GarminConnectClient(context), api);
    }

    private static readonly DateTime Start = new(2026, 1, 1);

    [Test]
    public async Task GetCaloriesDaily_LongerThan28Days_SplitsIntoConsecutiveRequests()
    {
        var (client, api) = CreateClient();

        var calories = await client.GetCaloriesDaily(Start, Start.AddDays(59));

        await Assert.That(api.Requests.Count).IsEqualTo(3);
        await Assert.That(api.Requests[0].RequestUri!.AbsolutePath).EndsWith("/2026-01-01/2026-01-28");
        await Assert.That(api.Requests[1].RequestUri!.AbsolutePath).EndsWith("/2026-01-29/2026-02-25");
        await Assert.That(api.Requests[2].RequestUri!.AbsolutePath).EndsWith("/2026-02-26/2026-03-01");
        await Assert.That(calories.Length).IsEqualTo(3);
    }

    [Test]
    public async Task GetCaloriesDaily_Within28Days_SendsOneRequest()
    {
        var (client, api) = CreateClient();

        await client.GetCaloriesDaily(Start, Start.AddDays(27));

        await Assert.That(api.Requests.Count).IsEqualTo(1);
    }

    [Test]
    public async Task GetWelnessBodyBatteryData_LongerThan31Days_SplitsIntoTwoRequests()
    {
        var (client, api) = CreateClient();

        await client.GetWelnessBodyBatteryData(Start, Start.AddDays(31));

        await Assert.That(api.Requests.Count).IsEqualTo(2);
        await Assert.That(api.Requests[1].RequestUri!.Query).IsEqualTo("?startDate=2026-02-01&endDate=2026-02-01");
    }

    [Test]
    public async Task GetCaloriesDaily_WithStartAfterEnd_ThrowsWithoutRequest()
    {
        var (client, api) = CreateClient();

        await Assert.That(async () => await client.GetCaloriesDaily(Start, Start.AddDays(-1)))
            .Throws<ArgumentException>();

        await Assert.That(api.Requests.Count).IsEqualTo(0);
    }

    [Test]
    public async Task GetReportHrvStatus_LongerThanGarminAccepts_ThrowsWithoutRequest()
    {
        var (client, api) = CreateClient();

        await client.GetReportHrvStatus(Start, Start.AddDays(366));
        await Assert.That(async () => await client.GetReportHrvStatus(Start, Start.AddDays(367)))
            .Throws<ArgumentException>();

        await Assert.That(api.Requests.Count).IsEqualTo(1);
    }

    [Test]
    public async Task GetWeeklySteps_OutsideOneTo52Weeks_Throws()
    {
        var (client, _) = CreateClient();

        await Assert.That(async () => await client.GetWeeklySteps(Start, 0)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(async () => await client.GetWeeklyStress(Start, 53)).Throws<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task ChinaDomain_SendsApiRequestsToGarminCn()
    {
        var (client, api) = CreateClient(BasicAuthParameters.ChinaDomain);

        await client.GetCaloriesDaily(Start, Start);

        await Assert.That(api.Requests[0].RequestUri!.Host).IsEqualTo("connect.garmin.cn");
        await Assert.That(string.Join(",", api.Requests[0].Headers.GetValues("di-backend"))).IsEqualTo("connectapi.garmin.cn");
    }

    [Test]
    public async Task Domain_OtherThanGarminComOrCn_Throws()
    {
        await Assert.That(() => new BasicAuthParameters("user", "pass") { Domain = "example.com" })
            .Throws<ArgumentException>();
    }
}
using System.Net;
using System.Text;
using FWGCentral;
using FWGDataPersistence;
using Xunit;

namespace Service.Tests;

public class PersistenceClientContractTests
{
    [Fact]
    public async Task IntervalMeasurementsAsync_DeserializesAllValueFields()
    {
        const string responseJson = """
            [{
                "bucket": "2026-06-10T00:00:00+02:00",
                "time": "2026-06-10T01:15:00+02:00",
                "powerAverage": 1.25,
                "powerSum": 2.5,
                "flowAverage": 3.75,
                "flowSum": 4.5,
                "flowRunAverage": 5.25,
                "returnRunAverage": 6.75
            }]
            """;

        using HttpClient httpClient = new(new JsonResponseHandler(responseJson));
        IntervalMeasurementsClient client = new("http://localhost/", httpClient);

        var values = await client.IntervalMeasurementsAsync(
            "test-db",
            "hour",
            new DateTimeOffset(2026, 6, 10, 0, 0, 0, TimeSpan.FromHours(2)),
            new DateTimeOffset(2026, 6, 11, 0, 0, 0, TimeSpan.FromHours(2)),
            new Region
            {
                RegionName = "Test",
                Host = "localhost",
                Port = 5432,
                Username = "test",
                Password = "test"
            });

        IntervalMeasurementValue value = Assert.Single(values);
        Assert.Equal(new DateTimeOffset(2026, 6, 10, 0, 0, 0, TimeSpan.FromHours(2)), value.Bucket);
        Assert.Equal(new DateTimeOffset(2026, 6, 10, 1, 15, 0, TimeSpan.FromHours(2)), value.Time);
        Assert.Equal(1.25, value.PowerAverage);
        Assert.Equal(2.5, value.PowerSum);
        Assert.Equal(3.75, value.FlowAverage);
        Assert.Equal(4.5, value.FlowSum);
        Assert.Equal(5.25, value.FlowRunAverage);
        Assert.Equal(6.75, value.ReturnRunAverage);
    }

    private sealed class JsonResponseHandler(string responseJson) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Assert.Equal(HttpMethod.Patch, request.Method);
            Assert.Equal("/api/IntervalMeasurements/test-db/hour", request.RequestUri?.AbsolutePath);

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseJson, Encoding.UTF8, "application/json")
            });
        }
    }
}

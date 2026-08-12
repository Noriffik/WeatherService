using System.Net;

namespace WeatherApp.UnitTests.Infrastructure;

internal sealed class MockHttpHandler : HttpMessageHandler
{
    private readonly string _responseContent;
    private readonly HttpStatusCode _statusCode;
    private readonly Action<string>? _onRequest;

    public MockHttpHandler(
        string responseContent,
        HttpStatusCode statusCode = HttpStatusCode.OK,
        Action<string>? onRequest = null)
    {
        _responseContent = responseContent;
        _statusCode = statusCode;
        _onRequest = onRequest;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        _onRequest?.Invoke(request.RequestUri?.PathAndQuery ?? "");

        var response = new HttpResponseMessage(_statusCode)
        {
            Content = new StringContent(_responseContent, System.Text.Encoding.UTF8, "application/json")
        };

        return Task.FromResult(response);
    }
}
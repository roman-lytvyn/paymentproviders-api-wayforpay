using System.Collections.Concurrent;
using System.Text.Json;

namespace PaymentProviders.Api.WayForPay.IntegrationTests;

/// <summary>
/// Remembers every request the tests send and the status WayForPay answered with. WayForPay answers with HTTP 200 and
/// a <c>reasonCode</c> in the body, so an answer whose code is not a success is recorded as 400. The operation of a
/// request is named by <see cref="EndpointReport"/>: the <c>transactionType</c> or <c>requestType</c> of the body, or the
/// path.
/// </summary>
public sealed class EndpointRecorder : DelegatingHandler
{
	private static readonly int[] SuccessCodes = { 1100, 4100, 5100 };

	public static ConcurrentQueue<(string Method, string Path, int Status)> Calls { get; } = new();

	public EndpointRecorder() : base(new PacedHandler(new HttpClientHandler()))
	{
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		var operation = request.Content == null ? "" : Operation(await request.Content.ReadAsStringAsync(cancellationToken));
		var response = await base.SendAsync(request, cancellationToken);
		var status = (int)response.StatusCode;
		if (response.IsSuccessStatusCode && response.Content != null)
		{
			await response.Content.LoadIntoBufferAsync();
			if (!Succeeded(await response.Content.ReadAsStringAsync(cancellationToken)))
				status = 400;
		}

		Calls.Enqueue((request.Method.Method, request.RequestUri!.AbsolutePath + operation, status));
		return response;
	}

	private static string Operation(string body)
	{
		try
		{
			using var document = JsonDocument.Parse(body);
			foreach (var member in new[] { "transactionType", "requestType" })
				if (document.RootElement.TryGetProperty(member, out var value) && value.ValueKind == JsonValueKind.String)
					return " " + value.GetString();
		}
		catch (JsonException)
		{
			// A form post has no operation in its body.
		}

		return "";
	}

	private static bool Succeeded(string body)
	{
		try
		{
			using var document = JsonDocument.Parse(body);
			var root = document.RootElement;
			if (root.ValueKind != JsonValueKind.Object)
				return false;
			if (root.TryGetProperty("reasonCode", out var code))
				return SuccessCodes.Contains(code.ValueKind == JsonValueKind.Number ? code.GetInt32() : int.TryParse(code.GetString(), out var parsed) ? parsed : 0);
			return root.TryGetProperty("url", out var url) && !string.IsNullOrEmpty(url.GetString());
		}
		catch (JsonException)
		{
			return false;
		}
	}
}

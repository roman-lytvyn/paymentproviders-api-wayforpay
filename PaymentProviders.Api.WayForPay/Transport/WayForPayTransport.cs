using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.WayForPay.Transport;

internal sealed class WayForPayTransport
{
	public const string ApiUrl = "https://api.wayforpay.com/api";
	public const string RegularUrl = "https://api.wayforpay.com/regularApi";
	public const string ManagementUrl = "https://api.wayforpay.com/mms/";
	public const string PaymentPageUrl = "https://secure.wayforpay.com/pay";
	public const string VerificationPageUrl = "https://secure.wayforpay.com/verify";

	/// <summary>The fields signed in the answer about a payment.</summary>
	public static readonly string[] PaymentSignatureFields =
		{ "merchantAccount", "orderReference", "amount", "currency", "authCode", "cardPan", "transactionStatus", "reasonCode" };

	/// <summary>The fields signed in the answer about a change of a payment.</summary>
	public static readonly string[] StatusSignatureFields = { "merchantAccount", "orderReference", "transactionStatus", "reasonCode" };

	/// <summary>Statuses that say money was taken, held or returned.</summary>
	private static readonly string[] SignedStatuses = { "Approved", "WaitingAuthComplete", "Refunded", "Voided" };

	private readonly HttpClient _client;

	public WayForPayTransport(WayForPayApiSettings settings, HttpClient client)
	{
		Settings = settings;
		_client = client;
	}

	public WayForPayApiSettings Settings { get; }

	/// <summary>The signature of the merchant account followed by <paramref name="values"/>.</summary>
	public string Sign(IEnumerable<string> values) =>
		WayForPaySignature.Sign(Settings.SecretKey, new[] { Settings.MerchantAccount }.Concat(values));

	/// <summary>A signed request to the server API. <paramref name="signed"/> follows the merchant account in the signature.</summary>
	public JObject Message(string transactionType, JObject body, IEnumerable<string> signed, int apiVersion = 1)
	{
		body["transactionType"] = transactionType;
		body["merchantAccount"] = Settings.MerchantAccount;
		body["apiVersion"] = apiVersion;
		body["merchantSignature"] = Sign(signed);
		return body;
	}

	/// <summary>The properties of a request that are sent as they are.</summary>
	public static JObject Body(object request) => JObject.FromObject(request, WayForPayJson.Serializer);

	/// <summary>Posts a JSON request and reads the JSON answer.</summary>
	/// <param name="url">Address of the operation.</param>
	/// <param name="body">The request.</param>
	/// <param name="succeeded">Tells whether the answer reports success.</param>
	/// <param name="cancellationToken">Cancels the call.</param>
	/// <param name="signatures">
	/// The lists of fields the <c>merchantSignature</c> of the answer may cover; none when the answer is not checked.
	/// </param>
	public async Task<WayForPayResponse<T>> SendAsync<T>(string url, JObject body, Func<JObject, bool> succeeded,
		CancellationToken cancellationToken, params string[][] signatures) where T : class
	{
		using var content = new StringContent(body.ToString(Formatting.None), Encoding.UTF8, "application/json");
		return await SendAsync<T>(url, content, succeeded, cancellationToken, signatures).ConfigureAwait(false);
	}

	public async Task<WayForPayResponse<T>> SendAsync<T>(string url, HttpContent content, Func<JObject, bool> succeeded,
		CancellationToken cancellationToken, params string[][] signatures) where T : class
	{
		using var response = await _client.PostAsync(url, content, cancellationToken).ConfigureAwait(false);
		var text = response.Content == null ? "" : await response.Content.ReadAsStringAsync().ConfigureAwait(false);

		var result = new WayForPayResponse<T> { StatusCode = response.StatusCode };
		var answer = WayForPayJson.ReadObject(text);
		if (answer == null)
		{
			result.Error = new WayForPayError { Message = string.IsNullOrWhiteSpace(text) ? response.StatusCode.ToString() : text };
			return result;
		}

		try
		{
			result.Value = answer.ToObject<T>(WayForPayJson.Serializer);
		}
		catch (JsonException ex)
		{
			result.Error = new WayForPayError { Code = ReasonCode(answer), Message = ex.Message };
			return result;
		}

		if (signatures.Length > 0 && !IsSignatureAccepted(answer, signatures))
			result.Error = new WayForPayError { Message = "The signature of the answer is wrong or missing.", InvalidSignature = true };
		else if (!response.IsSuccessStatusCode || !succeeded(answer))
			result.Error = new WayForPayError { Code = ReasonCode(answer), Message = Reason(answer) ?? response.StatusCode.ToString() };

		return result;
	}

	/// <summary>A signature that is present has to match; an answer that reports money moved or held has to carry one.</summary>
	private bool IsSignatureAccepted(JObject answer, string[][] signatures)
	{
		var received = WayForPaySignature.Text(answer["merchantSignature"]);
		if (received.Length == 0)
			return !SignedStatuses.Contains(WayForPaySignature.Text(answer["transactionStatus"]));

		return signatures.Any(fields => WayForPaySignature.Matches(received,
			WayForPaySignature.Sign(Settings.SecretKey, fields.Select(field => WayForPaySignature.Text(answer[field])))));
	}

	private static int? ReasonCode(JObject answer) =>
		int.TryParse(WayForPaySignature.Text(answer["reasonCode"]), out var code) ? code : null;

	private static string? Reason(JObject answer)
	{
		var reason = WayForPaySignature.Text(answer["reason"]);
		return reason.Length == 0 ? null : reason;
	}

	/// <summary>The operation was done.</summary>
	public static bool IsOk(JObject answer) => ReasonCode(answer) == WayForPayReasonCodes.Ok;

	/// <summary>The operation on a regular payment was done.</summary>
	public static bool IsRegularOk(JObject answer) => ReasonCode(answer) == WayForPayReasonCodes.RegularOk;

	/// <summary>The payment was not refused: it is done, waits for the cardholder or is still processed.</summary>
	public static bool IsAccepted(JObject answer) => ReasonCode(answer) is
		WayForPayReasonCodes.Ok or WayForPayReasonCodes.RegularOk or WayForPayReasonCodes.Wait3DsData or
		WayForPayReasonCodes.TransactionInProcessing or WayForPayReasonCodes.TransactionDelayed or
		WayForPayReasonCodes.TransactionPending or WayForPayReasonCodes.RefundInProcessing or
		WayForPayReasonCodes.AwaitingDelivery or WayForPayReasonCodes.AwaitingCreditDecision;
}

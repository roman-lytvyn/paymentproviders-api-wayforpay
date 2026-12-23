using Newtonsoft.Json;
using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Transport;

namespace PaymentProviders.Api.WayForPay.Webhooks;

/// <summary>
/// Checks, reads and answers the payment notifications WayForPay posts to <c>serviceUrl</c>. WayForPay repeats a
/// notification until it receives the signed answer of <see cref="Accept"/>.
/// </summary>
public class WayForPayNotifications
{
	private readonly string _merchantAccount;
	private readonly string _secretKey;

	public WayForPayNotifications(string merchantAccount, string secretKey)
	{
		if (string.IsNullOrWhiteSpace(merchantAccount))
			throw new ArgumentException("A merchant account is required.", nameof(merchantAccount));
		if (string.IsNullOrWhiteSpace(secretKey))
			throw new ArgumentException("A secret key is required.", nameof(secretKey));

		_merchantAccount = merchantAccount;
		_secretKey = secretKey;
	}

	/// <summary>Checks the signature of a JSON notification and that it is for this merchant.</summary>
	/// <param name="body">The request body as received.</param>
	public bool Verify(string? body) => WayForPayJson.Parse<WayForPayTransaction>(body) is { } notification && Verify(notification);

	/// <summary>The same check for form fields, such as those posted to <c>returnUrl</c>.</summary>
	public bool Verify(IEnumerable<KeyValuePair<string, string>> fields)
	{
		var json = new Newtonsoft.Json.Linq.JObject();
		foreach (var field in fields)
			json[field.Key] = field.Value;
		return Verify(json.ToString(Formatting.None));
	}

	/// <summary>Reads a notification. Verify it first.</summary>
	/// <exception cref="ArgumentException">The body is not a JSON object.</exception>
	public static WayForPayTransaction Parse(string body) =>
		WayForPayJson.Parse<WayForPayTransaction>(body) ?? throw new ArgumentException("The body holds no notification.", nameof(body));

	/// <summary>The JSON to answer a notification with, which tells WayForPay it was received.</summary>
	/// <param name="orderReference">The order of the notification.</param>
	/// <param name="time">Time of the answer; now when omitted.</param>
	public string Accept(string orderReference, DateTimeOffset? time = null)
	{
		const string status = "accept";
		var seconds = (time ?? DateTimeOffset.UtcNow).ToUnixTimeSeconds();
		var signature = WayForPaySignature.Sign(_secretKey, new[] { orderReference, status, seconds.ToString() });
		return JsonConvert.SerializeObject(new { orderReference, status, time = seconds, signature });
	}

	private bool Verify(WayForPayTransaction notification) =>
		notification.MerchantAccount == _merchantAccount
		&& WayForPaySignature.Matches(_secretKey, notification, WayForPayTransport.PaymentSignatureFields);
}

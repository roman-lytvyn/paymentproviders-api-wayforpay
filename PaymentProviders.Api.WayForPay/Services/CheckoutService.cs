using System.Globalization;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Transport;

namespace PaymentProviders.Api.WayForPay.Services;

/// <summary>Pages of WayForPay where the buyer enters the card.</summary>
public sealed class CheckoutService
{
	private readonly WayForPayTransport _transport;

	internal CheckoutService(WayForPayTransport transport) => _transport = transport;

	/// <summary>Builds the signed form that takes the buyer to the payment page. Sends nothing.</summary>
	public WayForPayForm CreatePaymentForm(WayForPayPurchaseRequest request)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));

		var body = WayForPayOrderBody.Create(request, out var signed);
		body["merchantAccount"] = _transport.Settings.MerchantAccount;
		body["apiVersion"] = request.ApiVersion;
		body["merchantSignature"] = _transport.Sign(signed);
		if (request.PaymentSystems.Count > 0)
			body["paymentSystems"] = string.Join(";", request.PaymentSystems);
		if (request.Regular != null)
			WriteRegular(body, request.Regular);

		return new WayForPayForm(WayForPayTransport.PaymentPageUrl, Fields(body, request.AdditionalFields));
	}

	/// <summary>Asks WayForPay for a link to the payment page, for places that cannot post a form.</summary>
	public Task<WayForPayResponse<WayForPayPageLink>> CreatePaymentLinkAsync(WayForPayPurchaseRequest request,
		CancellationToken cancellationToken = default)
	{
		var content = new FormUrlEncodedContent(CreatePaymentForm(request).Fields);
		return _transport.SendAsync<WayForPayPageLink>(WayForPayTransport.PaymentPageUrl + "?behavior=offline", content,
			answer => WayForPaySignature.Text(answer["url"]).Length > 0, cancellationToken);
	}

	/// <summary>Builds the signed form of the page that verifies a card. Sends nothing.</summary>
	public WayForPayForm CreateCardVerificationForm(WayForPayVerificationRequest request)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));

		var body = WayForPayTransport.Body(request);
		body["merchantAccount"] = _transport.Settings.MerchantAccount;
		body["apiVersion"] = 1;
		body["paymentSystem"] = "lookupCard";
		body["merchantSignature"] = _transport.Sign(new[]
		{
			request.MerchantDomainName, request.OrderReference, WayForPaySignature.Number(request.Amount), request.Currency
		});

		return new WayForPayForm(WayForPayTransport.VerificationPageUrl, Fields(body, request.AdditionalFields));
	}

	private static void WriteRegular(JObject body, WayForPayRegularSchedule regular)
	{
		if (regular.Modes.Count > 0)
			body["regularMode"] = string.Join(";", regular.Modes);
		if (regular.Behavior != null)
			body["regularBehavior"] = regular.Behavior;
		if (regular.Amount != null)
			body["regularAmount"] = WayForPayJson.Amount(regular.Amount.Value);
		if (regular.DateNext != null)
			body["dateNext"] = regular.DateNext.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
		if (regular.DateEnd != null)
			body["dateEnd"] = regular.DateEnd.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
		if (regular.Count != null)
			body["regularCount"] = regular.Count.Value;
		if (regular.On != null)
			body["regularOn"] = regular.On.Value ? 1 : 0;
	}

	private static List<KeyValuePair<string, string>> Fields(JObject body, Dictionary<string, string> additional)
	{
		var fields = new List<KeyValuePair<string, string>>();
		foreach (var property in body)
		{
			if (property.Value is JArray items)
				fields.AddRange(items.Select(item => new KeyValuePair<string, string>(property.Key + "[]", WayForPaySignature.Text(item))));
			else
				fields.Add(new KeyValuePair<string, string>(property.Key, WayForPaySignature.Text(property.Value)));
		}

		// A field the request already writes is kept.
		fields.AddRange(additional.Where(field => body[field.Key] == null));
		return fields;
	}
}

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.WayForPay.Transport;

namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>What an order consists of; shared by charges, payment pages, invoices and QR codes.</summary>
public abstract class WayForPayOrderRequest
{
	/// <summary>Domain of your shop.</summary>
	[JsonIgnore]
	public string MerchantDomainName { get; set; } = null!;

	/// <summary>Your identifier of the order, unique per merchant.</summary>
	[JsonIgnore]
	public string OrderReference { get; set; } = null!;

	/// <summary>When the order was made; now when not set.</summary>
	[JsonIgnore]
	public DateTimeOffset? OrderDate { get; set; }

	/// <summary>Amount in units of the currency, such as 100.50.</summary>
	[JsonIgnore]
	public decimal Amount { get; set; }

	/// <summary>ISO 4217 currency code.</summary>
	[JsonIgnore]
	public string Currency { get; set; } = "UAH";

	[JsonIgnore]
	public List<WayForPayProduct> Products { get; set; } = new();

	/// <summary>The buyer.</summary>
	[JsonIgnore]
	public WayForPayClientInfo? Client { get; set; }

	/// <summary>
	/// The properties of the request, the order and the buyer as fields, and the values of the order that the signature
	/// covers.
	/// </summary>
	internal JObject ToBody(out List<string> signed)
	{
		if (string.IsNullOrWhiteSpace(MerchantDomainName))
			throw new ArgumentException("MerchantDomainName is required.", nameof(MerchantDomainName));
		if (string.IsNullOrWhiteSpace(OrderReference))
			throw new ArgumentException("OrderReference is required.", nameof(OrderReference));
		if (Products.Count == 0)
			throw new ArgumentException("At least one product is required.", nameof(Products));

		var date = (OrderDate ?? DateTimeOffset.UtcNow).ToUnixTimeSeconds();
		var body = WayForPayTransport.Body(this);
		body["merchantDomainName"] = MerchantDomainName;
		body["orderReference"] = OrderReference;
		body["orderDate"] = date;
		body["amount"] = WayForPayJson.Amount(Amount);
		body["currency"] = Currency;
		body["productName"] = new JArray(Products.Select(product => product.Name));
		body["productCount"] = new JArray(Products.Select(product => product.Count));
		body["productPrice"] = new JArray(Products.Select(product => WayForPayJson.Amount(product.Price)));

		if (Client != null)
		{
			foreach (var field in WayForPayTransport.Body(Client))
				body["client" + char.ToUpperInvariant(field.Key[0]) + field.Key.Substring(1)] = field.Value;
		}

		signed = new List<string>
		{
			MerchantDomainName, OrderReference, date.ToString(), WayForPaySignature.Number(Amount), Currency
		};
		signed.AddRange(Products.Select(product => product.Name));
		signed.AddRange(Products.Select(product => product.Count.ToString()));
		signed.AddRange(Products.Select(product => WayForPaySignature.Number(product.Price)));
		return body;
	}
}

/// <summary>A charge of a card or of a saved card token.</summary>
public class WayForPayChargeRequest : WayForPayOrderRequest
{
	/// <summary>See <see cref="WayForPayTransactionTypes"/>.</summary>
	public string MerchantTransactionType { get; set; } = WayForPayTransactionTypes.Auto;

	/// <summary>See <see cref="WayForPaySecureTypes"/>.</summary>
	public string MerchantTransactionSecureType { get; set; } = WayForPaySecureTypes.Auto;

	/// <summary>The card. Give either a card or <see cref="RecToken"/>.</summary>
	[JsonIgnore]
	public WayForPayCard? Card { get; set; }

	/// <summary>Token of a card used before.</summary>
	public string? RecToken { get; set; }

	/// <summary>Address that receives the payment notifications.</summary>
	public string? ServiceUrl { get; set; }

	/// <summary>How long the money stays held, in seconds.</summary>
	public int? HoldTimeout { get; set; }

	public string? SocialUri { get; set; }
}

/// <summary>An invoice, which the buyer pays by a link or a QR code.</summary>
public class WayForPayInvoiceRequest : WayForPayOrderRequest
{
	/// <summary><c>UA</c>, <c>RU</c> or <c>EN</c>.</summary>
	public string? Language { get; set; }

	/// <summary>Address that receives the payment notifications.</summary>
	public string? ServiceUrl { get; set; }

	/// <summary>Where the buyer returns after paying.</summary>
	public string? ReturnUrl { get; set; }

	public decimal? AlternativeAmount { get; set; }

	/// <summary><c>USD</c> or <c>EUR</c>.</summary>
	public string? AlternativeCurrency { get; set; }

	/// <summary>How long the money stays held, in seconds.</summary>
	public int? HoldTimeout { get; set; }

	/// <summary>How long the invoice can be paid, in seconds.</summary>
	public int? OrderTimeout { get; set; }

	/// <summary>Payment methods to offer, see <see cref="WayForPayPaymentSystems"/>.</summary>
	[JsonIgnore]
	public List<string> PaymentSystems { get; set; } = new();

	public string? DefaultPaymentSystem { get; set; }
}

/// <summary>A payment on WayForPay's payment page.</summary>
public class WayForPayPurchaseRequest : WayForPayOrderRequest
{
	/// <summary>See <see cref="WayForPayTransactionTypes"/>.</summary>
	public string? MerchantTransactionType { get; set; }

	/// <summary>See <see cref="WayForPaySecureTypes"/>.</summary>
	public string MerchantTransactionSecureType { get; set; } = WayForPaySecureTypes.Auto;

	/// <summary>2 adds fields to the notification.</summary>
	[JsonIgnore]
	public int ApiVersion { get; set; } = 1;

	/// <summary>Language of the page, such as <c>UA</c>, <c>EN</c> or <c>AUTO</c>.</summary>
	public string? Language { get; set; }

	/// <summary>Where the buyer returns after paying.</summary>
	public string? ReturnUrl { get; set; }

	/// <summary>Address that receives the payment notifications.</summary>
	public string? ServiceUrl { get; set; }

	/// <summary>Order number shown to the buyer.</summary>
	public string? OrderNo { get; set; }

	public decimal? AlternativeAmount { get; set; }

	/// <summary><c>USD</c> or <c>EUR</c>.</summary>
	public string? AlternativeCurrency { get; set; }

	/// <summary>How long the money stays held, in seconds.</summary>
	public int? HoldTimeout { get; set; }

	public int? OrderLifetime { get; set; }

	public int? OrderTimeout { get; set; }

	/// <summary>Token of a card used before.</summary>
	public string? RecToken { get; set; }

	public string? SocialUri { get; set; }

	/// <summary>Payment methods to offer, see <see cref="WayForPayPaymentSystems"/>.</summary>
	[JsonIgnore]
	public List<string> PaymentSystems { get; set; } = new();

	public string? DefaultPaymentSystem { get; set; }

	/// <summary>Makes the payment repeat.</summary>
	[JsonIgnore]
	public WayForPayRegularSchedule? Regular { get; set; }

	/// <summary>Further fields of the payment page, such as <c>deliveryCity</c> or <c>aviaReservationCode</c>.</summary>
	[JsonIgnore]
	public Dictionary<string, string> AdditionalFields { get; set; } = new();
}

/// <summary>How a payment made on the payment page repeats.</summary>
public class WayForPayRegularSchedule
{
	/// <summary>Frequencies to offer, see <see cref="WayForPayRegularModes"/>.</summary>
	public List<string> Modes { get; set; } = new();

	/// <summary><c>preset</c> to fix the schedule.</summary>
	public string? Behavior { get; set; }

	public decimal? Amount { get; set; }

	/// <summary>Date of the next payment.</summary>
	public DateTime? DateNext { get; set; }

	/// <summary>Date of the last payment. Give this or <see cref="Count"/>.</summary>
	public DateTime? DateEnd { get; set; }

	/// <summary>Number of payments.</summary>
	public int? Count { get; set; }

	/// <summary>Whether regular payments are switched on for the buyer.</summary>
	public bool? On { get; set; }
}

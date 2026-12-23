using Newtonsoft.Json;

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
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Transport.Messages;

internal abstract class OrderMessage : WayForPayMessage
{
	[JsonProperty("merchantDomainName")]
	public string MerchantDomainName { get; set; } = null!;

	[JsonProperty("orderReference")]
	public string OrderReference { get; set; } = null!;

	[JsonProperty("orderDate")]
	public long OrderDate { get; set; }

	[JsonProperty("amount")]
	public decimal Amount { get; set; }

	[JsonProperty("currency")]
	public string Currency { get; set; } = null!;

	[JsonProperty("productName")]
	public virtual List<string> ProductName { get; set; } = null!;

	[JsonProperty("productCount")]
	public virtual List<int> ProductCount { get; set; } = null!;

	[JsonProperty("productPrice")]
	public virtual List<decimal> ProductPrice { get; set; } = null!;

	[JsonProperty("clientAccountId")]
	public string? ClientAccountId { get; set; }

	[JsonProperty("clientFirstName")]
	public string? ClientFirstName { get; set; }

	[JsonProperty("clientLastName")]
	public string? ClientLastName { get; set; }

	[JsonProperty("clientEmail")]
	public string? ClientEmail { get; set; }

	[JsonProperty("clientPhone")]
	public string? ClientPhone { get; set; }

	[JsonProperty("clientCountry")]
	public string? ClientCountry { get; set; }

	[JsonProperty("clientAddress")]
	public string? ClientAddress { get; set; }

	[JsonProperty("clientCity")]
	public string? ClientCity { get; set; }

	[JsonProperty("clientState")]
	public string? ClientState { get; set; }

	[JsonProperty("clientZipCode")]
	public string? ClientZipCode { get; set; }

	[JsonProperty("clientIpAddress")]
	public string? ClientIpAddress { get; set; }
}

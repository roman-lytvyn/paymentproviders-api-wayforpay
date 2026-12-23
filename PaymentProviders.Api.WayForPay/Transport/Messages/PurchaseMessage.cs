using Newtonsoft.Json;
using Refit;

namespace PaymentProviders.Api.WayForPay.Transport.Messages;

internal sealed class PurchaseMessage : OrderMessage
{
	// The page reads the lists as repeated "name[]" fields.
	[JsonProperty("productName[]")]
	[Query(CollectionFormat.Multi)]
	public override List<string> ProductName { get; set; } = null!;

	[JsonProperty("productCount[]")]
	[Query(CollectionFormat.Multi)]
	public override List<int> ProductCount { get; set; } = null!;

	[JsonProperty("productPrice[]")]
	[Query(CollectionFormat.Multi)]
	public override List<decimal> ProductPrice { get; set; } = null!;

	[JsonProperty("merchantTransactionType")]
	public string? MerchantTransactionType { get; set; }

	[JsonProperty("merchantTransactionSecureType")]
	public string MerchantTransactionSecureType { get; set; } = null!;

	[JsonProperty("language")]
	public string? Language { get; set; }

	[JsonProperty("returnUrl")]
	public string? ReturnUrl { get; set; }

	[JsonProperty("serviceUrl")]
	public string? ServiceUrl { get; set; }

	[JsonProperty("orderNo")]
	public string? OrderNo { get; set; }

	[JsonProperty("alternativeAmount")]
	public decimal? AlternativeAmount { get; set; }

	[JsonProperty("alternativeCurrency")]
	public string? AlternativeCurrency { get; set; }

	[JsonProperty("holdTimeout")]
	public int? HoldTimeout { get; set; }

	[JsonProperty("orderLifetime")]
	public int? OrderLifetime { get; set; }

	[JsonProperty("orderTimeout")]
	public int? OrderTimeout { get; set; }

	[JsonProperty("recToken")]
	public string? RecToken { get; set; }

	[JsonProperty("socialUri")]
	public string? SocialUri { get; set; }

	[JsonProperty("paymentSystems")]
	public string? PaymentSystems { get; set; }

	[JsonProperty("defaultPaymentSystem")]
	public string? DefaultPaymentSystem { get; set; }

	[JsonProperty("regularMode")]
	public string? RegularMode { get; set; }

	[JsonProperty("regularBehavior")]
	public string? RegularBehavior { get; set; }

	[JsonProperty("regularAmount")]
	public decimal? RegularAmount { get; set; }

	[JsonProperty("dateNext")]
	public string? DateNext { get; set; }

	[JsonProperty("dateEnd")]
	public string? DateEnd { get; set; }

	[JsonProperty("regularCount")]
	public int? RegularCount { get; set; }

	[JsonProperty("regularOn")]
	public int? RegularOn { get; set; }
}

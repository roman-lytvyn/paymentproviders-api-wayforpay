using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Transport.Messages;

internal sealed class RegularMessage
{
	[JsonProperty("requestType")]
	public string RequestType { get; set; } = null!;

	[JsonProperty("merchantAccount")]
	public string MerchantAccount { get; set; } = null!;

	[JsonProperty("merchantPassword")]
	public string MerchantPassword { get; set; } = null!;

	[JsonProperty("orderReference")]
	public string OrderReference { get; set; } = null!;

	[JsonProperty("regularMode")]
	public string? RegularMode { get; set; }

	[JsonProperty("amount")]
	public decimal? Amount { get; set; }

	[JsonProperty("currency")]
	public string? Currency { get; set; }

	[JsonProperty("dateBegin")]
	public string? DateBegin { get; set; }

	[JsonProperty("dateEnd")]
	public string? DateEnd { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Transport.Messages;

internal sealed class ChangeMessage : WayForPayMessage
{
	[JsonProperty("orderReference")]
	public string OrderReference { get; set; } = null!;

	[JsonProperty("amount")]
	public decimal Amount { get; set; }

	[JsonProperty("currency")]
	public string Currency { get; set; } = null!;

	[JsonProperty("comment")]
	public string? Comment { get; set; }
}

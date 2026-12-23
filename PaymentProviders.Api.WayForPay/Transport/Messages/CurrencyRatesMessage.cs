using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Transport.Messages;

internal sealed class CurrencyRatesMessage : WayForPayMessage
{
	[JsonProperty("orderDate")]
	public long OrderDate { get; set; }

	[JsonProperty("currency")]
	public string? Currency { get; set; }
}

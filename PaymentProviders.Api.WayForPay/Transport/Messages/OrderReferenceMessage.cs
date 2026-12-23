using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Transport.Messages;

internal sealed class OrderReferenceMessage : WayForPayMessage
{
	[JsonProperty("orderReference")]
	public string OrderReference { get; set; } = null!;
}

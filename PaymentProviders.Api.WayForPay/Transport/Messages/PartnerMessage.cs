using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Transport.Messages;

internal sealed class PartnerMessage : StoreMessage
{
	[JsonProperty("partnerCode")]
	public string PartnerCode { get; set; } = null!;

	[JsonProperty("compensationAccountIban")]
	public string? CompensationAccountIban { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Transport.Messages;

internal sealed class PartnerInfoMessage : ManagementMessage
{
	[JsonProperty("partnerCode")]
	public string PartnerCode { get; set; } = null!;
}

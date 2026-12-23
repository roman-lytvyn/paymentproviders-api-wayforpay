using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Transport.Messages;

internal sealed class BalanceMessage : ManagementMessage
{
	[JsonProperty("toDate")]
	public string? ToDate { get; set; }
}

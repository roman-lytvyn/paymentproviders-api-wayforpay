using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Transport.Messages;

internal abstract class ManagementMessage
{
	[JsonProperty("merchantAccount")]
	public string MerchantAccount { get; set; } = null!;

	[JsonProperty("merchantSignature")]
	public string MerchantSignature { get; set; } = null!;
}

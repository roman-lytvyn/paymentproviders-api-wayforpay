using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Transport.Messages;

internal abstract class WayForPayMessage
{
	[JsonProperty("transactionType")]
	public string? TransactionType { get; set; }

	[JsonProperty("merchantAccount")]
	public string? MerchantAccount { get; set; }

	[JsonProperty("apiVersion")]
	public int? ApiVersion { get; set; }

	[JsonProperty("merchantSignature")]
	public string? MerchantSignature { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Transport.Messages;

internal sealed class VerificationMessage : WayForPayMessage
{
	[JsonProperty("merchantDomainName")]
	public string MerchantDomainName { get; set; } = null!;

	[JsonProperty("orderReference")]
	public string OrderReference { get; set; } = null!;

	[JsonProperty("amount")]
	public decimal Amount { get; set; }

	[JsonProperty("currency")]
	public string Currency { get; set; } = null!;

	[JsonProperty("returnUrl")]
	public string? ReturnUrl { get; set; }

	[JsonProperty("serviceUrl")]
	public string? ServiceUrl { get; set; }

	[JsonProperty("paymentSystem")]
	public string PaymentSystem { get; set; } = null!;
}

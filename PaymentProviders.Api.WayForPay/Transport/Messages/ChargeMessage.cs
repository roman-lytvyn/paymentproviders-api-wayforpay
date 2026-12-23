using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Transport.Messages;

internal sealed class ChargeMessage : OrderMessage
{
	[JsonProperty("merchantTransactionType")]
	public string MerchantTransactionType { get; set; } = null!;

	[JsonProperty("merchantTransactionSecureType")]
	public string MerchantTransactionSecureType { get; set; } = null!;

	[JsonProperty("card")]
	public string? Card { get; set; }

	[JsonProperty("expMonth")]
	public string? ExpMonth { get; set; }

	[JsonProperty("expYear")]
	public string? ExpYear { get; set; }

	[JsonProperty("cardCvv")]
	public string? CardCvv { get; set; }

	[JsonProperty("cardHolder")]
	public string? CardHolder { get; set; }

	[JsonProperty("recToken")]
	public string? RecToken { get; set; }

	[JsonProperty("serviceUrl")]
	public string? ServiceUrl { get; set; }

	[JsonProperty("holdTimeout")]
	public int? HoldTimeout { get; set; }

	[JsonProperty("socialUri")]
	public string? SocialUri { get; set; }
}

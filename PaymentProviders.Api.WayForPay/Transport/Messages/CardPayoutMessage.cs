using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Transport.Messages;

internal sealed class CardPayoutMessage : WayForPayMessage
{
	[JsonProperty("orderReference")]
	public string OrderReference { get; set; } = null!;

	[JsonProperty("amount")]
	public decimal Amount { get; set; }

	[JsonProperty("currency")]
	public string Currency { get; set; } = null!;

	[JsonProperty("cardBeneficiary")]
	public string? CardBeneficiary { get; set; }

	[JsonProperty("rec2Token")]
	public string? Rec2Token { get; set; }

	[JsonProperty("recipientFirstName")]
	public string? RecipientFirstName { get; set; }

	[JsonProperty("recipientLastName")]
	public string? RecipientLastName { get; set; }

	[JsonProperty("recipientPhone")]
	public string? RecipientPhone { get; set; }

	[JsonProperty("recipientEmail")]
	public string? RecipientEmail { get; set; }

	[JsonProperty("serviceUrl")]
	public string? ServiceUrl { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Transport.Messages;

internal sealed class AccountPayoutMessage : WayForPayMessage
{
	[JsonProperty("orderReference")]
	public string OrderReference { get; set; } = null!;

	[JsonProperty("amount")]
	public decimal Amount { get; set; }

	[JsonProperty("currency")]
	public string Currency { get; set; } = null!;

	[JsonProperty("iban")]
	public string Iban { get; set; } = null!;

	[JsonProperty("okpo")]
	public string Okpo { get; set; } = null!;

	[JsonProperty("accountName")]
	public string AccountName { get; set; } = null!;

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("recipientLastName")]
	public string? RecipientLastName { get; set; }

	[JsonProperty("recipientPhone")]
	public string? RecipientPhone { get; set; }

	[JsonProperty("recipientEmail")]
	public string? RecipientEmail { get; set; }

	[JsonProperty("serviceUrl")]
	public string? ServiceUrl { get; set; }
}

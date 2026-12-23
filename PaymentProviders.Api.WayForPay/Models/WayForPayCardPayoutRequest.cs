namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>A transfer to a card. Give the card number or the card token of the recipient, not both.</summary>
public class WayForPayCardPayoutRequest
{
	public string OrderReference { get; set; } = null!;

	public decimal Amount { get; set; }

	public string Currency { get; set; } = "UAH";

	/// <summary>Card number of the recipient.</summary>
	public string? CardBeneficiary { get; set; }

	/// <summary>Token of the recipient's card.</summary>
	public string? Rec2Token { get; set; }

	public string? RecipientFirstName { get; set; }

	public string? RecipientLastName { get; set; }

	public string? RecipientPhone { get; set; }

	public string? RecipientEmail { get; set; }

	/// <summary>Address that receives the notification.</summary>
	public string? ServiceUrl { get; set; }
}

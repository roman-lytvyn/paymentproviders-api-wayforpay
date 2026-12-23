namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>A transfer to a bank account.</summary>
public class WayForPayAccountPayoutRequest
{
	public string OrderReference { get; set; } = null!;

	public decimal Amount { get; set; }

	public string Currency { get; set; } = "UAH";

	public string Iban { get; set; } = null!;

	/// <summary>Registration number of the recipient.</summary>
	public string Okpo { get; set; } = null!;

	public string AccountName { get; set; } = null!;

	/// <summary>Purpose of the transfer.</summary>
	public string? Description { get; set; }

	public string? RecipientLastName { get; set; }

	public string? RecipientPhone { get; set; }

	public string? RecipientEmail { get; set; }

	/// <summary>Address that receives the notification.</summary>
	public string? ServiceUrl { get; set; }
}

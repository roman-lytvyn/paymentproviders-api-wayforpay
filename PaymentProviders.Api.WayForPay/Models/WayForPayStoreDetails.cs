namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>Contacts of a store or partner and where its money goes.</summary>
public abstract class WayForPayStoreDetails
{
	public string? Site { get; set; }

	public string? Phone { get; set; }

	public string? Email { get; set; }

	public string? Description { get; set; }

	public string? CompensationCardNumber { get; set; }

	public string? CompensationCardExpYear { get; set; }

	public string? CompensationCardExpMonth { get; set; }

	public string? CompensationCardCvv { get; set; }

	public string? CompensationCardHolder { get; set; }

	public string? CompensationCardToken { get; set; }

	public string? CompensationAccount { get; set; }

	public string? CompensationAccountMfo { get; set; }

	public string? CompensationAccountOkpo { get; set; }

	public string? CompensationAccountName { get; set; }
}

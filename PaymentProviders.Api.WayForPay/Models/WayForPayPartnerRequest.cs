namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>A new partner, or changes to one.</summary>
public class WayForPayPartnerRequest : WayForPayStoreDetails
{
	public string PartnerCode { get; set; } = null!;

	public string? CompensationAccountIban { get; set; }
}

namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>A card. Handling card numbers puts you in the scope of PCI DSS.</summary>
public class WayForPayCard
{
	/// <summary>The card number.</summary>
	public string Number { get; set; } = null!;

	/// <summary>Month of expiry, <c>MM</c>.</summary>
	public string ExpMonth { get; set; } = null!;

	/// <summary>Year of expiry.</summary>
	public string ExpYear { get; set; } = null!;

	public string Cvv { get; set; } = null!;

	public string Holder { get; set; } = null!;
}

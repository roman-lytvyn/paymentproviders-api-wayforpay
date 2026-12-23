namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>A link to the payment page.</summary>
public class WayForPayPageLink : WayForPayResult
{
	/// <summary>Where the buyer pays.</summary>
	public string? Url { get; set; }
}

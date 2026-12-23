namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>Fields every answer of WayForPay can hold.</summary>
public class WayForPayResult
{
	/// <summary>See <see cref="WayForPayReasonCodes"/>.</summary>
	public int? ReasonCode { get; set; }

	public string? Reason { get; set; }
}

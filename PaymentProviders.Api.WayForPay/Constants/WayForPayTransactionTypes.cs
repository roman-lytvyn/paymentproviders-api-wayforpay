namespace PaymentProviders.Api.WayForPay;

/// <summary>Values of <c>merchantTransactionType</c>.</summary>
public static class WayForPayTransactionTypes
{
	public const string Auto = "AUTO";
	/// <summary>The money is taken at once.</summary>
	public const string Sale = "SALE";
	/// <summary>The money is held until the payment is completed.</summary>
	public const string Auth = "AUTH";
}

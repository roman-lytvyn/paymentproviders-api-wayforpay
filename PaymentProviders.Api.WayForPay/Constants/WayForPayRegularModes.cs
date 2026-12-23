namespace PaymentProviders.Api.WayForPay;

/// <summary>How often a regular payment is taken.</summary>
public static class WayForPayRegularModes
{
	/// <summary>The buyer chooses.</summary>
	public const string Client = "client";
	public const string None = "none";
	public const string Once = "once";
	public const string Daily = "daily";
	public const string Weekly = "weekly";
	public const string Monthly = "monthly";
	public const string Bimonthly = "bimonthly";
	public const string Quarterly = "quarterly";
	public const string HalfYearly = "halfyearly";
	public const string Yearly = "yearly";
}

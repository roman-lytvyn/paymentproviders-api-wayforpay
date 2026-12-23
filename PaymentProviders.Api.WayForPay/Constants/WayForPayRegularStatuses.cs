namespace PaymentProviders.Api.WayForPay;

/// <summary>States of a regular payment.</summary>
public static class WayForPayRegularStatuses
{
	public const string Active = "Active";
	public const string Suspended = "Suspended";
	public const string Created = "Created";
	public const string Removed = "Removed";
	public const string Confirmed = "Confirmed";
	public const string Completed = "Completed";
}

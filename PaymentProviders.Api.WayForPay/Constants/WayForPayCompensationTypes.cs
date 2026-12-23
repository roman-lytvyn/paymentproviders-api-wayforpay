namespace PaymentProviders.Api.WayForPay;

/// <summary>Values of <see cref="Models.WayForPayStore.Compensation"/>: where the money of a partner goes.</summary>
public static class WayForPayCompensationTypes
{
	/// <summary>To a bank card.</summary>
	public const string Card = "card";

	/// <summary>To a bank account.</summary>
	public const string Account = "account";
}

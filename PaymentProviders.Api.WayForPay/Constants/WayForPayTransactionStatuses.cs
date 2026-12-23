namespace PaymentProviders.Api.WayForPay;

/// <summary>Values of <c>transactionStatus</c>.</summary>
public static class WayForPayTransactionStatuses
{
	public const string Created = "Created";
	public const string InProcessing = "InProcessing";
	/// <summary>The amount is held and awaits completion or refund.</summary>
	public const string WaitingAuthComplete = "WaitingAuthComplete";
	public const string Approved = "Approved";
	/// <summary>The payment is under an antifraud check.</summary>
	public const string Pending = "Pending";
	public const string Expired = "Expired";
	public const string Refunded = "Refunded";
	public const string Voided = "Voided";
	public const string Declined = "Declined";
	/// <summary>The refund waits for enough money on the balance of the store.</summary>
	public const string RefundInProcessing = "RefundInProcessing";
}

namespace PaymentProviders.Api.WayForPay;

/// <summary>Frequently used reason codes. WayForPay's documentation lists all of them.</summary>
public static class WayForPayReasonCodes
{
	public const int Ok = 1100;
	public const int DeclinedByIssuer = 1101;
	public const int BadCvv = 1102;
	public const int ExpiredCard = 1103;
	public const int InsufficientFunds = 1104;
	public const int InvalidCard = 1105;
	public const int ThreeDsFailed = 1108;
	public const int FormatError = 1109;
	public const int InvalidCurrency = 1110;
	public const int DuplicateOrderId = 1112;
	public const int InvalidSignature = 1113;
	public const int Fraud = 1114;
	public const int ParameterMissing = 1115;
	public const int TokenNotFound = 1116;
	public const int ApiNotAllowed = 1117;
	public const int OrderNotFound = 1127;
	public const int InvalidAmount = 1130;
	public const int TransactionInProcessing = 1131;
	public const int TransactionDelayed = 1132;
	public const int TransactionPending = 1134;
	public const int RefundInProcessing = 1138;
	public const int AwaitingDelivery = 1144;
	public const int AwaitingCreditDecision = 1145;
	public const int AwaitingInvoicePayment = 1151;
	public const int RegularOk = 4100;
	/// <summary>The cardholder has to pass 3-D Secure.</summary>
	public const int Wait3DsData = 5100;
}

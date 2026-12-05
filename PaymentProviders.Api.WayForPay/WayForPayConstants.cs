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

/// <summary>Values of <c>merchantTransactionType</c>.</summary>
public static class WayForPayTransactionTypes
{
	public const string Auto = "AUTO";
	/// <summary>The money is taken at once.</summary>
	public const string Sale = "SALE";
	/// <summary>The money is held until the payment is completed.</summary>
	public const string Auth = "AUTH";
}

/// <summary>Values of <c>merchantTransactionSecureType</c>.</summary>
public static class WayForPaySecureTypes
{
	public const string Auto = "AUTO";
	public const string ThreeDs = "3DS";
	public const string Non3Ds = "NON3DS";
}

/// <summary>Payment methods of the payment page and of invoices.</summary>
public static class WayForPayPaymentSystems
{
	public const string Card = "card";
	public const string GooglePay = "googlePay";
	public const string ApplePay = "applePay";
	public const string Privat24 = "privat24";
	public const string Terminal = "lpTerminal";
	public const string Delay = "delay";
	public const string BankCash = "bankCash";
	public const string QrCode = "qrCode";
	public const string MasterPass = "masterPass";
	public const string VisaCheckout = "visaCheckout";
	public const string Bot = "bot";
	public const string PayParts = "payParts";
	public const string PayPartsMono = "payPartsMono";
	public const string PayPartsPrivat = "payPartsPrivat";
	public const string PayPartsAbank = "payPartsAbank";
	public const string InstantAbank = "instantAbank";
	public const string GlobusPlus = "globusPlus";
	public const string PayPartsOtp = "payPartsOtp";
	public const string PayPartsPumb = "payPartsPumb";
}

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

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.WayForPay.Transport;

namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>Fields every answer of WayForPay can hold.</summary>
public class WayForPayResult
{
	/// <summary>See <see cref="WayForPayReasonCodes"/>.</summary>
	public int? ReasonCode { get; set; }

	public string? Reason { get; set; }

	/// <summary>Fields of the answer that have no property.</summary>
	[JsonExtensionData]
	public IDictionary<string, dynamic> AdditionalData { get; set; } = new Dictionary<string, dynamic>();
}

/// <summary>A payment as WayForPay reports it. Which fields are filled depends on the operation.</summary>
public class WayForPayTransaction : WayForPayResult
{
	public string? MerchantAccount { get; set; }

	public string? OrderReference { get; set; }

	public string? OrderNo { get; set; }

	/// <summary>Kind of the transaction in the transaction list.</summary>
	public string? TransactionType { get; set; }

	/// <summary>See <see cref="WayForPayTransactionStatuses"/>.</summary>
	public string? TransactionStatus { get; set; }

	public decimal? Amount { get; set; }

	public string? Currency { get; set; }

	public string? AuthCode { get; set; }

	[JsonConverter(typeof(UnixTimeConverter))]
	public DateTimeOffset? CreatedDate { get; set; }

	[JsonConverter(typeof(UnixTimeConverter))]
	public DateTimeOffset? ProcessingDate { get; set; }

	[JsonConverter(typeof(UnixTimeConverter))]
	public DateTimeOffset? SettlementDate { get; set; }

	public decimal? SettlementAmount { get; set; }

	public decimal? RefundAmount { get; set; }

	public decimal? Fee { get; set; }

	public decimal? BaseAmount { get; set; }

	public string? BaseCurrency { get; set; }

	public string? Email { get; set; }

	public string? Phone { get; set; }

	/// <summary>The card number with digits hidden.</summary>
	public string? CardPan { get; set; }

	public string? CardType { get; set; }

	public string? IssuerBankCountry { get; set; }

	public string? IssuerBankName { get; set; }

	public string? PaymentSystem { get; set; }

	/// <summary>Token that charges the same card again. Keep it as safe as a card number.</summary>
	public string? RecToken { get; set; }

	public string? RepayUrl { get; set; }

	/// <summary>3-D Secure: the page of the card issuer to send the cardholder to.</summary>
	public string? D3AcsUrl { get; set; }

	/// <summary>3-D Secure: post it to <see cref="D3AcsUrl"/> as <c>MD</c>.</summary>
	public string? D3Md { get; set; }

	/// <summary>3-D Secure: post it to <see cref="D3AcsUrl"/> as <c>PaReq</c>.</summary>
	public string? D3Pareq { get; set; }

	/// <summary>3-D Secure: needed to complete the charge.</summary>
	public string? AuthTicket { get; set; }
}

/// <summary>Transactions of a period.</summary>
public class WayForPayTransactionList : WayForPayResult
{
	public List<WayForPayTransaction> TransactionList { get; set; } = new();
}

/// <summary>An invoice or a payment QR code.</summary>
public class WayForPayInvoice : WayForPayResult
{
	/// <summary>Where the buyer pays.</summary>
	public string? InvoiceUrl { get; set; }

	public string? QrCode { get; set; }

	/// <summary>Image of a payment QR code.</summary>
	public string? ImageUrl { get; set; }
}

/// <summary>A link to the payment page.</summary>
public class WayForPayPageLink : WayForPayResult
{
	/// <summary>Where the buyer pays.</summary>
	public string? Url { get; set; }
}

/// <summary>Exchange rates.</summary>
public class WayForPayCurrencyRates : WayForPayResult
{
	[JsonConverter(typeof(UnixTimeConverter))]
	public DateTimeOffset? RatesDate { get; set; }

	/// <summary>Rate by currency code.</summary>
	public Dictionary<string, decimal> Rates { get; set; } = new();
}

/// <summary>A regular payment.</summary>
public class WayForPayRegularPayment : WayForPayResult
{
	public string? OrderReference { get; set; }

	/// <summary>See <see cref="WayForPayRegularModes"/>.</summary>
	public string? Mode { get; set; }

	/// <summary>See <see cref="WayForPayRegularStatuses"/>.</summary>
	public string? Status { get; set; }

	public decimal? Amount { get; set; }

	public string? Currency { get; set; }

	/// <summary>The card number with digits hidden.</summary>
	public string? Card { get; set; }

	public string? Email { get; set; }

	[JsonConverter(typeof(UnixTimeConverter))]
	public DateTimeOffset? DateBegin { get; set; }

	[JsonConverter(typeof(UnixTimeConverter))]
	public DateTimeOffset? DateEnd { get; set; }

	[JsonConverter(typeof(UnixTimeConverter))]
	public DateTimeOffset? LastPayedDate { get; set; }

	public string? LastPayedStatus { get; set; }

	[JsonConverter(typeof(UnixTimeConverter))]
	public DateTimeOffset? NextPaymentDate { get; set; }
}

/// <summary>A store or partner.</summary>
public class WayForPayStore : WayForPayResult
{
	public string? MerchantAccount { get; set; }

	public string? PartnerCode { get; set; }

	/// <summary>Secret key of a new store or partner.</summary>
	public string? SecretKey { get; set; }

	public string? Site { get; set; }

	public string? Description { get; set; }

	public string? Phone { get; set; }

	public string? Email { get; set; }

	/// <summary>Where the money of the partner goes.</summary>
	public dynamic? Compensation { get; set; }

	/// <summary><c>New</c>, <c>Active</c> or <c>Blocked</c>.</summary>
	public string? PartnerStatus { get; set; }

	public string? CreateDate { get; set; }
}

/// <summary>Balance of a store.</summary>
public class WayForPayBalance : WayForPayResult
{
	public string? MerchantAccount { get; set; }

	/// <summary>Balance in hryvnias.</summary>
	[JsonProperty("balance_UAH")]
	public decimal? BalanceUah { get; set; }
}

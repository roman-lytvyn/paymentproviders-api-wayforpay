using System.Globalization;
using Newtonsoft.Json;
using PaymentProviders.Api.WayForPay.Transport;

namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>A payment as WayForPay reports it. Which fields are filled depends on the operation.</summary>
public class WayForPayTransaction : WayForPayResult, ISignedAnswer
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

	/// <summary>Whether the payment also created a regular payment.</summary>
	public bool? RegularCreated { get; set; }

	/// <summary>The signature WayForPay put on the notification or answer.</summary>
	public string? MerchantSignature { get; set; }

	string? ISignedAnswer.Signature => MerchantSignature;

	string ISignedAnswer.Value(string field) => field switch
	{
		"merchantAccount" => MerchantAccount ?? "",
		"orderReference" => OrderReference ?? "",
		"amount" => Amount?.ToString(CultureInfo.InvariantCulture) ?? "",
		"currency" => Currency ?? "",
		"authCode" => AuthCode ?? "",
		"cardPan" => CardPan ?? "",
		"transactionStatus" => TransactionStatus ?? "",
		"reasonCode" => ReasonCode?.ToString(CultureInfo.InvariantCulture) ?? "",
		_ => ""
	};
}

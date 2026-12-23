using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>An invoice, which the buyer pays by a link or a QR code.</summary>
public class WayForPayInvoiceRequest : WayForPayOrderRequest
{
	/// <summary><c>UA</c>, <c>RU</c> or <c>EN</c>.</summary>
	public string? Language { get; set; }

	/// <summary>Address that receives the payment notifications.</summary>
	public string? ServiceUrl { get; set; }

	/// <summary>Where the buyer returns after paying.</summary>
	public string? ReturnUrl { get; set; }

	public decimal? AlternativeAmount { get; set; }

	/// <summary><c>USD</c> or <c>EUR</c>.</summary>
	public string? AlternativeCurrency { get; set; }

	/// <summary>How long the money stays held, in seconds.</summary>
	public int? HoldTimeout { get; set; }

	/// <summary>How long the invoice can be paid, in seconds.</summary>
	public int? OrderTimeout { get; set; }

	/// <summary>Payment methods to offer, see <see cref="WayForPayPaymentSystems"/>.</summary>
	[JsonIgnore]
	public List<string> PaymentSystems { get; set; } = new();

	public string? DefaultPaymentSystem { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>A payment on WayForPay's payment page.</summary>
public class WayForPayPurchaseRequest : WayForPayOrderRequest
{
	/// <summary>See <see cref="WayForPayTransactionTypes"/>.</summary>
	public string? MerchantTransactionType { get; set; }

	/// <summary>See <see cref="WayForPaySecureTypes"/>.</summary>
	public string MerchantTransactionSecureType { get; set; } = WayForPaySecureTypes.Auto;

	/// <summary>2 adds fields to the notification.</summary>
	[JsonIgnore]
	public int ApiVersion { get; set; } = 1;

	/// <summary>Language of the page, such as <c>UA</c>, <c>EN</c> or <c>AUTO</c>.</summary>
	public string? Language { get; set; }

	/// <summary>Where the buyer returns after paying.</summary>
	public string? ReturnUrl { get; set; }

	/// <summary>Address that receives the payment notifications.</summary>
	public string? ServiceUrl { get; set; }

	/// <summary>Order number shown to the buyer.</summary>
	public string? OrderNo { get; set; }

	public decimal? AlternativeAmount { get; set; }

	/// <summary><c>USD</c> or <c>EUR</c>.</summary>
	public string? AlternativeCurrency { get; set; }

	/// <summary>How long the money stays held, in seconds.</summary>
	public int? HoldTimeout { get; set; }

	public int? OrderLifetime { get; set; }

	public int? OrderTimeout { get; set; }

	/// <summary>Token of a card used before.</summary>
	public string? RecToken { get; set; }

	public string? SocialUri { get; set; }

	/// <summary>Payment methods to offer, see <see cref="WayForPayPaymentSystems"/>.</summary>
	[JsonIgnore]
	public List<string> PaymentSystems { get; set; } = new();

	public string? DefaultPaymentSystem { get; set; }

	/// <summary>Makes the payment repeat.</summary>
	[JsonIgnore]
	public WayForPayRegularSchedule? Regular { get; set; }

	/// <summary>Further fields of the payment page, such as <c>deliveryCity</c> or <c>aviaReservationCode</c>.</summary>
	[JsonIgnore]
	public Dictionary<string, string> AdditionalFields { get; set; } = new();
}

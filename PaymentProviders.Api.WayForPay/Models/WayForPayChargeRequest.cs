using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>A charge of a card or of a saved card token.</summary>
public class WayForPayChargeRequest : WayForPayOrderRequest
{
	/// <summary>See <see cref="WayForPayTransactionTypes"/>.</summary>
	public string MerchantTransactionType { get; set; } = WayForPayTransactionTypes.Sale;

	/// <summary>See <see cref="WayForPaySecureTypes"/>.</summary>
	public string MerchantTransactionSecureType { get; set; } = WayForPaySecureTypes.Auto;

	/// <summary>The card. Give either a card or <see cref="RecToken"/>.</summary>
	[JsonIgnore]
	public WayForPayCard? Card { get; set; }

	/// <summary>Token of a card used before.</summary>
	public string? RecToken { get; set; }

	/// <summary>Address that receives the payment notifications.</summary>
	public string? ServiceUrl { get; set; }

	/// <summary>How long the money stays held, in seconds.</summary>
	public int? HoldTimeout { get; set; }

	public string? SocialUri { get; set; }
}

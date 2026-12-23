using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>A page that checks a card and returns its token.</summary>
public class WayForPayVerificationRequest
{
	/// <summary>Domain of your shop.</summary>
	public string MerchantDomainName { get; set; } = null!;

	public string OrderReference { get; set; } = null!;

	public decimal Amount { get; set; }

	public string Currency { get; set; } = "UAH";

	/// <summary>Where the buyer returns afterwards.</summary>
	public string? ReturnUrl { get; set; }

	/// <summary>Address that receives the notification.</summary>
	public string? ServiceUrl { get; set; }

	/// <summary>Further fields, such as <c>clientEmail</c>.</summary>
	[JsonIgnore]
	public Dictionary<string, string> AdditionalFields { get; set; } = new();
}

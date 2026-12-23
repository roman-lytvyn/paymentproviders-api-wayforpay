using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>Balance of a store.</summary>
public class WayForPayBalance : WayForPayResult
{
	public string? MerchantAccount { get; set; }

	/// <summary>Balance in hryvnias.</summary>
	[JsonProperty("balance_UAH")]
	public decimal? BalanceUah { get; set; }
}

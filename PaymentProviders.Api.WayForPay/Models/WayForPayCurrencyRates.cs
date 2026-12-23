using Newtonsoft.Json;
using PaymentProviders.Api.WayForPay.Transport;

namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>Exchange rates.</summary>
public class WayForPayCurrencyRates : WayForPayResult
{
	[JsonConverter(typeof(UnixTimeConverter))]
	public DateTimeOffset? RatesDate { get; set; }

	/// <summary>Rate by currency code.</summary>
	public Dictionary<string, decimal> Rates { get; set; } = new();
}

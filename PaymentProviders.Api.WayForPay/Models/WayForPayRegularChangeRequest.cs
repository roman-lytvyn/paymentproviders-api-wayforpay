using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>New terms of a regular payment. All of them are required.</summary>
public class WayForPayRegularChangeRequest
{
	public string OrderReference { get; set; } = null!;

	/// <summary>See <see cref="WayForPayRegularModes"/>.</summary>
	public string RegularMode { get; set; } = null!;

	public decimal Amount { get; set; }

	public string Currency { get; set; } = "UAH";

	[JsonIgnore]
	public DateTime DateBegin { get; set; }

	[JsonIgnore]
	public DateTime DateEnd { get; set; }
}

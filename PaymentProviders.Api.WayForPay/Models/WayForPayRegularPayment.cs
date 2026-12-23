using Newtonsoft.Json;
using PaymentProviders.Api.WayForPay.Transport;

namespace PaymentProviders.Api.WayForPay.Models;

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

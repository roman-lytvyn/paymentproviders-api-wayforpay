namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>How a payment made on the payment page repeats.</summary>
public class WayForPayRegularSchedule
{
	/// <summary>Frequencies to offer, see <see cref="WayForPayRegularModes"/>.</summary>
	public List<string> Modes { get; set; } = new();

	/// <summary><c>preset</c> to fix the schedule.</summary>
	public string? Behavior { get; set; }

	public decimal? Amount { get; set; }

	/// <summary>Date of the next payment.</summary>
	public DateTime? DateNext { get; set; }

	/// <summary>Date of the last payment. Give this or <see cref="Count"/>.</summary>
	public DateTime? DateEnd { get; set; }

	/// <summary>Number of payments.</summary>
	public int? Count { get; set; }

	/// <summary>Whether regular payments are switched on for the buyer.</summary>
	public bool? On { get; set; }
}

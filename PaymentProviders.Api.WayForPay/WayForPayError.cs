namespace PaymentProviders.Api.WayForPay;

/// <summary>Why a call did not succeed.</summary>
public class WayForPayError
{
	/// <summary>
	/// WayForPay's reason code, see <see cref="WayForPayReasonCodes"/>. <c>null</c> when the answer holds none, or when
	/// the library rejects the answer.
	/// </summary>
	public int? Code { get; set; }

	/// <summary>What went wrong.</summary>
	public string? Message { get; set; }

	/// <summary>
	/// The signature of the answer is wrong or missing. The outcome of the operation is unknown: ask for its status
	/// instead of repeating it.
	/// </summary>
	public bool InvalidSignature { get; set; }

	public override string ToString() => Code == null ? Message ?? "" : $"{Code} {Message}";
}

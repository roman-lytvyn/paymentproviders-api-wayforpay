namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>A store or partner.</summary>
public class WayForPayStore : WayForPayResult
{
	public string? MerchantAccount { get; set; }

	public string? PartnerCode { get; set; }

	/// <summary>Secret key of a new store or partner.</summary>
	public string? SecretKey { get; set; }

	public string? Site { get; set; }

	public string? Description { get; set; }

	public string? Phone { get; set; }

	public string? Email { get; set; }

	/// <summary>Where the money of the partner goes, see <see cref="WayForPayCompensationTypes"/>.</summary>
	public string? Compensation { get; set; }

	/// <summary><c>New</c>, <c>Active</c> or <c>Blocked</c>.</summary>
	public string? PartnerStatus { get; set; }

	public string? CreateDate { get; set; }
}

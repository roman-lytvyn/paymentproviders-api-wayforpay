namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>The buyer.</summary>
public class WayForPayClientInfo
{
	/// <summary>Identifier of the buyer in your shop.</summary>
	public string? AccountId { get; set; }

	public string? FirstName { get; set; }

	public string? LastName { get; set; }

	public string? Email { get; set; }

	public string? Phone { get; set; }

	/// <summary>Country as ISO 3166-1 alpha-3, for example <c>UKR</c>.</summary>
	public string? Country { get; set; }

	public string? Address { get; set; }

	public string? City { get; set; }

	public string? State { get; set; }

	public string? ZipCode { get; set; }

	public string? IpAddress { get; set; }
}

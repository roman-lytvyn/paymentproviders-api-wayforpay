namespace PaymentProviders.Api.WayForPay;

/// <summary>Connection settings of a <see cref="WayForPayApiClient"/>.</summary>
public class WayForPayApiSettings
{
	/// <summary>Merchant login. A test merchant account makes test payments; there is no separate test address.</summary>
	public string MerchantAccount { get; set; } = null!;

	/// <summary>Merchant secret key, which signs the requests.</summary>
	public string SecretKey { get; set; } = null!;

	/// <summary>Merchant password. Only the management of regular payments needs it.</summary>
	public string? MerchantPassword { get; set; }

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }
}

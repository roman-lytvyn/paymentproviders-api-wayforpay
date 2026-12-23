using System.Net;

namespace PaymentProviders.Api.WayForPay;

/// <summary>The outcome of one WayForPay call. API errors are returned here, not thrown.</summary>
public partial class WayForPayResponse
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error WayForPay returned, when the call failed.</summary>
	public WayForPayError? Error { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}

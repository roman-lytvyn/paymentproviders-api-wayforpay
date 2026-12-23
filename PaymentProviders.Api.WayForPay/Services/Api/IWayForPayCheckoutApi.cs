using PaymentProviders.Api.WayForPay.Models;
using Refit;

namespace PaymentProviders.Api.WayForPay.Services.Api;

internal interface IWayForPayCheckoutApi
{
	/// <summary>Posts the fields of the payment form and receives a link instead of the page.</summary>
	[Post("/pay?behavior=offline")]
	Task<ApiResponse<WayForPayPageLink>> CreatePaymentLink([Body] HttpContent form, CancellationToken cancellationToken);
}

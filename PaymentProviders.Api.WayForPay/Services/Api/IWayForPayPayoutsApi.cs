using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Transport.Messages;
using Refit;

namespace PaymentProviders.Api.WayForPay.Services.Api;

internal interface IWayForPayPayoutsApi
{
	[Post("/api")]
	Task<ApiResponse<WayForPayTransaction>> ToCard([Body] CardPayoutMessage message, CancellationToken cancellationToken);

	[Post("/api")]
	Task<ApiResponse<WayForPayTransaction>> ToAccount([Body] AccountPayoutMessage message, CancellationToken cancellationToken);
}

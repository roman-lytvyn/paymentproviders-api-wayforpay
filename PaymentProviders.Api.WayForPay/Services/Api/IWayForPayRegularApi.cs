using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Transport.Messages;
using Refit;

namespace PaymentProviders.Api.WayForPay.Services.Api;

internal interface IWayForPayRegularApi
{
	[Post("/regularApi")]
	Task<ApiResponse<WayForPayRegularPayment>> Send([Body] RegularMessage message, CancellationToken cancellationToken);
}

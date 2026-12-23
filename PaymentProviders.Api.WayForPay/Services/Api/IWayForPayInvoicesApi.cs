using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Transport.Messages;
using Refit;

namespace PaymentProviders.Api.WayForPay.Services.Api;

internal interface IWayForPayInvoicesApi
{
	[Post("/api")]
	Task<ApiResponse<WayForPayInvoice>> Create([Body] InvoiceMessage message, CancellationToken cancellationToken);

	[Post("/api")]
	Task<ApiResponse<WayForPayInvoice>> CreateQrCode([Body] InvoiceMessage message, CancellationToken cancellationToken);

	[Post("/api")]
	Task<ApiResponse<WayForPayResult>> Remove([Body] OrderReferenceMessage message, CancellationToken cancellationToken);
}

using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Transport.Messages;
using Refit;

namespace PaymentProviders.Api.WayForPay.Services.Api;

internal interface IWayForPayPaymentsApi
{
	[Post("/api")]
	Task<ApiResponse<WayForPayTransaction>> Charge([Body] ChargeMessage message, CancellationToken cancellationToken);

	[Post("/api")]
	Task<ApiResponse<WayForPayTransaction>> Complete3Ds([Body] Complete3DsMessage message, CancellationToken cancellationToken);

	[Post("/api")]
	Task<ApiResponse<WayForPayTransaction>> Settle([Body] ChangeMessage message, CancellationToken cancellationToken);

	[Post("/api")]
	Task<ApiResponse<WayForPayTransaction>> Refund([Body] ChangeMessage message, CancellationToken cancellationToken);

	[Post("/api")]
	Task<ApiResponse<WayForPayTransaction>> CheckStatus([Body] OrderReferenceMessage message, CancellationToken cancellationToken);

	[Post("/api")]
	Task<ApiResponse<WayForPayTransactionList>> ListTransactions([Body] TransactionListMessage message, CancellationToken cancellationToken);

	[Post("/api")]
	Task<ApiResponse<WayForPayCurrencyRates>> GetCurrencyRates([Body] CurrencyRatesMessage message, CancellationToken cancellationToken);
}

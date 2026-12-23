using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Transport.Messages;
using Refit;

namespace PaymentProviders.Api.WayForPay.Services.Api;

internal interface IWayForPayAccountsApi
{
	[Post("/mms/addMerchant.php")]
	Task<ApiResponse<WayForPayStore>> AddStore([Body] StoreMessage message, CancellationToken cancellationToken);

	[Post("/mms/addPartner.php")]
	Task<ApiResponse<WayForPayStore>> AddPartner([Body] PartnerMessage message, CancellationToken cancellationToken);

	[Post("/mms/updatePartner.php")]
	Task<ApiResponse<WayForPayStore>> UpdatePartner([Body] PartnerMessage message, CancellationToken cancellationToken);

	[Post("/mms/partnerInfo.php")]
	Task<ApiResponse<WayForPayStore>> GetPartner([Body] PartnerInfoMessage message, CancellationToken cancellationToken);

	[Post("/mms/merchantBalance.php")]
	Task<ApiResponse<WayForPayBalance>> GetBalance([Body] BalanceMessage message, CancellationToken cancellationToken);
}

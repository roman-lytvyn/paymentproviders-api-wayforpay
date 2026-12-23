using PaymentProviders.Api.WayForPay.Services.Api;
using Refit;

namespace PaymentProviders.Api.WayForPay.Transport;

internal sealed partial class WayForPayTransport
{
	internal IWayForPayPaymentsApi PaymentsApi { get; private set; } = null!;
	internal IWayForPayInvoicesApi InvoicesApi { get; private set; } = null!;
	internal IWayForPayPayoutsApi PayoutsApi { get; private set; } = null!;
	internal IWayForPayRegularApi RegularApi { get; private set; } = null!;
	internal IWayForPayAccountsApi AccountsApi { get; private set; } = null!;
	internal IWayForPayCheckoutApi CheckoutApi { get; private set; } = null!;

	private void CreateApis(Func<string, HttpClient> client, RefitSettings refitSettings)
	{
		PaymentsApi = RestService.For<IWayForPayPaymentsApi>(client(ApiClient), refitSettings);
		InvoicesApi = RestService.For<IWayForPayInvoicesApi>(client(ApiClient), refitSettings);
		PayoutsApi = RestService.For<IWayForPayPayoutsApi>(client(ApiClient), refitSettings);
		RegularApi = RestService.For<IWayForPayRegularApi>(client(ApiClient), refitSettings);
		AccountsApi = RestService.For<IWayForPayAccountsApi>(client(ApiClient), refitSettings);
		CheckoutApi = RestService.For<IWayForPayCheckoutApi>(client(PageClient), refitSettings);
	}
}

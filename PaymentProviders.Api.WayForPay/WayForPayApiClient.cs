using PaymentProviders.Api.Core;
using PaymentProviders.Api.WayForPay.Services;
using PaymentProviders.Api.WayForPay.Transport;

namespace PaymentProviders.Api.WayForPay;

/// <summary>
/// Entry point of the WayForPay API. Every call returns a <see cref="WayForPayResponse{T}"/> and does not throw for API
/// errors. Create it once and share it.
/// </summary>
public sealed class WayForPayApiClient
{
	/// <summary>Creates the client.</summary>
	/// <param name="settings">Merchant credentials and client options.</param>
	/// <param name="logger">Receives every request and response, including card data and the merchant password.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public WayForPayApiClient(WayForPayApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.MerchantAccount))
			throw new ArgumentException("MerchantAccount is required.", nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.SecretKey))
			throw new ArgumentException("SecretKey is required.", nameof(settings));

		var transportHandler = innerHandler ?? new HttpClientHandler();
		var handler = logger != null ? new HttpLoggingHandler(logger, transportHandler) : transportHandler;
		var httpClient = new HttpClient(handler);
		httpClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.WayForPay", typeof(WayForPayApiClient).Assembly.GetName().Version?.ToString(3)));
		if (settings.Timeout != null)
			httpClient.Timeout = settings.Timeout.Value;

		var transport = new WayForPayTransport(settings, httpClient);
		Checkout = new CheckoutService(transport);
		Payments = new PaymentsService(transport);
		Invoices = new InvoicesService(transport);
		RegularPayments = new RegularPaymentsService(transport);
		Payouts = new PayoutsService(transport);
		Accounts = new AccountsService(transport);
	}

	/// <summary>WayForPay's own payment page and card verification page.</summary>
	public CheckoutService Checkout { get; }

	/// <summary>Card charges, holds, refunds, payment status, transaction list and currency rates.</summary>
	public PaymentsService Payments { get; }

	/// <summary>Invoices and payment QR codes.</summary>
	public InvoicesService Invoices { get; }

	/// <summary>Regular (recurring) payments. Needs <see cref="WayForPayApiSettings.MerchantPassword"/>.</summary>
	public RegularPaymentsService RegularPayments { get; }

	/// <summary>Transfers to cards and bank accounts.</summary>
	public PayoutsService Payouts { get; }

	/// <summary>Stores and partners, and the balance of a store.</summary>
	public AccountsService Accounts { get; }

	/// <summary>Creates a client from the merchant login and secret key.</summary>
	public static WayForPayApiClient Create(string merchantAccount, string secretKey) =>
		new(new WayForPayApiSettings { MerchantAccount = merchantAccount, SecretKey = secretKey });
}

using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Transport;
using PaymentProviders.Api.WayForPay.Transport.Messages;

namespace PaymentProviders.Api.WayForPay.Services;

/// <summary>Pages of WayForPay where the buyer enters the card.</summary>
public sealed class CheckoutService
{
	private readonly WayForPayTransport _transport;

	internal CheckoutService(WayForPayTransport transport) => _transport = transport;

	/// <summary>Builds the signed form that takes the buyer to the payment page. Sends nothing.</summary>
	public WayForPayForm CreatePaymentForm(WayForPayPurchaseRequest request)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));

		var message = WayForPayOrderMessages.Purchase(request, out var signed);
		message.MerchantAccount = _transport.Settings.MerchantAccount;
		message.MerchantSignature = _transport.Sign(signed);
		return new WayForPayForm(WayForPayTransport.PaymentPageUrl, WayForPayFormFields.From(message, request.AdditionalFields));
	}

	/// <summary>Asks WayForPay for a link to the payment page, for places that cannot post a form.</summary>
	public Task<WayForPayResponse<WayForPayPageLink>> CreatePaymentLinkAsync(WayForPayPurchaseRequest request,
		CancellationToken cancellationToken = default)
	{
		var content = new FormUrlEncodedContent(CreatePaymentForm(request).Fields);
		return _transport.SendAsync(_transport.CheckoutApi.CreatePaymentLink(content, cancellationToken),
			link => !string.IsNullOrEmpty(link.Url));
	}

	/// <summary>Builds the signed form of the page that verifies a card. Sends nothing.</summary>
	public WayForPayForm CreateCardVerificationForm(WayForPayVerificationRequest request)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));

		var message = new VerificationMessage
		{
			MerchantDomainName = request.MerchantDomainName,
			OrderReference = request.OrderReference,
			Amount = request.Amount,
			Currency = request.Currency,
			ReturnUrl = request.ReturnUrl,
			ServiceUrl = request.ServiceUrl,
			PaymentSystem = "lookupCard"
		};
		_transport.Message(message, null, new[]
		{
			request.MerchantDomainName, request.OrderReference, AmountText(request.Amount), request.Currency
		});

		return new WayForPayForm(WayForPayTransport.VerificationPageUrl, WayForPayFormFields.From(message, request.AdditionalFields));
	}

	private static string AmountText(decimal amount) => WayForPaySignature.Number(amount);
}

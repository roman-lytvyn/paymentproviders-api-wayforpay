using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Transport;
using PaymentProviders.Api.WayForPay.Transport.Messages;

namespace PaymentProviders.Api.WayForPay.Services;

/// <summary>Transfers to cards and bank accounts.</summary>
public sealed class PayoutsService
{
	private static readonly string[] CardSignatureFields =
		{ "merchantAccount", "orderReference", "amount", "currency", "authCode", "transactionStatus", "reasonCode" };

	private readonly WayForPayTransport _transport;

	internal PayoutsService(WayForPayTransport transport) => _transport = transport;

	/// <summary>Sends money to a card.</summary>
	public Task<WayForPayResponse<WayForPayTransaction>> ToCardAsync(WayForPayCardPayoutRequest request, CancellationToken cancellationToken = default)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));
		if (string.IsNullOrEmpty(request.CardBeneficiary) == string.IsNullOrEmpty(request.Rec2Token))
			throw new ArgumentException("Give either CardBeneficiary or Rec2Token.", nameof(request));

		// The one that is not given is signed as an empty value.
		var signed = new[]
		{
			request.OrderReference, WayForPaySignature.Number(request.Amount), request.Currency,
			request.CardBeneficiary ?? "", request.Rec2Token ?? ""
		};
		var message = _transport.Message(new CardPayoutMessage
		{
			OrderReference = request.OrderReference,
			Amount = request.Amount,
			Currency = request.Currency,
			CardBeneficiary = request.CardBeneficiary,
			Rec2Token = request.Rec2Token,
			RecipientFirstName = request.RecipientFirstName,
			RecipientLastName = request.RecipientLastName,
			RecipientPhone = request.RecipientPhone,
			RecipientEmail = request.RecipientEmail,
			ServiceUrl = request.ServiceUrl
		}, "P2P_CREDIT", signed);
		return _transport.SendAsync(_transport.PayoutsApi.ToCard(message, cancellationToken), WayForPayTransport.IsAccepted, CardSignatureFields);
	}

	/// <summary>Sends money to a bank account. The signature of the answer is not checked.</summary>
	public Task<WayForPayResponse<WayForPayTransaction>> ToAccountAsync(WayForPayAccountPayoutRequest request,
		CancellationToken cancellationToken = default)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));

		var signed = new[]
		{
			request.OrderReference, WayForPaySignature.Number(request.Amount), request.Currency, request.Iban, request.Okpo,
			request.AccountName
		};
		var message = _transport.Message(new AccountPayoutMessage
		{
			OrderReference = request.OrderReference,
			Amount = request.Amount,
			Currency = request.Currency,
			Iban = request.Iban,
			Okpo = request.Okpo,
			AccountName = request.AccountName,
			Description = request.Description,
			RecipientLastName = request.RecipientLastName,
			RecipientPhone = request.RecipientPhone,
			RecipientEmail = request.RecipientEmail,
			ServiceUrl = request.ServiceUrl
		}, "P2P_ACCOUNT", signed);
		return _transport.SendAsync(_transport.PayoutsApi.ToAccount(message, cancellationToken), WayForPayTransport.IsAccepted);
	}
}

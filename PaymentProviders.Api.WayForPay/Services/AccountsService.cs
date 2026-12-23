using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Transport;
using PaymentProviders.Api.WayForPay.Transport.Messages;

namespace PaymentProviders.Api.WayForPay.Services;

/// <summary>Stores and partners of the account.</summary>
public sealed class AccountsService
{
	private readonly WayForPayTransport _transport;

	internal AccountsService(WayForPayTransport transport) => _transport = transport;

	/// <summary>Registers a store. The answer holds its secret key.</summary>
	public Task<WayForPayResponse<WayForPayStore>> AddStoreAsync(WayForPayStoreRequest request, CancellationToken cancellationToken = default)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));

		var message = Details(new StoreMessage(), request);
		_transport.Management(message, new[] { request.Site ?? "", request.Phone ?? "", request.Email ?? "" });
		return _transport.SendAsync(_transport.AccountsApi.AddStore(message, cancellationToken), WayForPayTransport.IsOk);
	}

	/// <summary>Registers a partner.</summary>
	public Task<WayForPayResponse<WayForPayStore>> AddPartnerAsync(WayForPayPartnerRequest request, CancellationToken cancellationToken = default)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));

		var message = Partner(request);
		_transport.Management(message, new[] { request.PartnerCode, request.Phone ?? "", request.Email ?? "" });
		return _transport.SendAsync(_transport.AccountsApi.AddPartner(message, cancellationToken), WayForPayTransport.IsOk);
	}

	/// <summary>Changes a partner.</summary>
	public Task<WayForPayResponse<WayForPayStore>> UpdatePartnerAsync(WayForPayPartnerRequest request, CancellationToken cancellationToken = default)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));

		var message = Partner(request);
		_transport.Management(message, new[] { request.PartnerCode });
		return _transport.SendAsync(_transport.AccountsApi.UpdatePartner(message, cancellationToken), WayForPayTransport.IsOk);
	}

	/// <summary>A partner by its code.</summary>
	public Task<WayForPayResponse<WayForPayStore>> GetPartnerAsync(string partnerCode, CancellationToken cancellationToken = default)
	{
		var message = _transport.Management(new PartnerInfoMessage { PartnerCode = partnerCode }, new[] { partnerCode });
		return _transport.SendAsync(_transport.AccountsApi.GetPartner(message, cancellationToken), WayForPayTransport.IsOk);
	}

	/// <summary>The balance of the store, now or on a date.</summary>
	public Task<WayForPayResponse<WayForPayBalance>> GetBalanceAsync(DateTime? date = null, CancellationToken cancellationToken = default)
	{
		var message = _transport.Management(new BalanceMessage { ToDate = date == null ? null : WayForPayOrderMessages.Date(date.Value) },
			Array.Empty<string>());
		return _transport.SendAsync(_transport.AccountsApi.GetBalance(message, cancellationToken), WayForPayTransport.IsOk);
	}

	private static PartnerMessage Partner(WayForPayPartnerRequest request)
	{
		var message = Details(new PartnerMessage(), request);
		message.PartnerCode = request.PartnerCode;
		message.CompensationAccountIban = request.CompensationAccountIban;
		return message;
	}

	private static T Details<T>(T message, WayForPayStoreDetails details) where T : StoreMessage
	{
		message.Site = details.Site;
		message.Phone = details.Phone;
		message.Email = details.Email;
		message.Description = details.Description;
		message.CompensationCardNumber = details.CompensationCardNumber;
		message.CompensationCardExpYear = details.CompensationCardExpYear;
		message.CompensationCardExpMonth = details.CompensationCardExpMonth;
		message.CompensationCardCvv = details.CompensationCardCvv;
		message.CompensationCardHolder = details.CompensationCardHolder;
		message.CompensationCardToken = details.CompensationCardToken;
		message.CompensationAccount = details.CompensationAccount;
		message.CompensationAccountMfo = details.CompensationAccountMfo;
		message.CompensationAccountOkpo = details.CompensationAccountOkpo;
		message.CompensationAccountName = details.CompensationAccountName;
		return message;
	}
}

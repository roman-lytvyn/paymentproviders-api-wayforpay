using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Transport;
using PaymentProviders.Api.WayForPay.Transport.Messages;

namespace PaymentProviders.Api.WayForPay.Services;

/// <summary>Card payments and what happens to them afterwards.</summary>
public sealed class PaymentsService
{
	private readonly WayForPayTransport _transport;

	internal PaymentsService(WayForPayTransport transport) => _transport = transport;

	/// <summary>
	/// Charges a card or a card token. The reason code 5100 means the cardholder has to pass 3-D Secure, after which
	/// <see cref="Complete3DsAsync"/> finishes the charge.
	/// </summary>
	public Task<WayForPayResponse<WayForPayTransaction>> ChargeAsync(WayForPayChargeRequest request, CancellationToken cancellationToken = default)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));
		if (request.Card == null && string.IsNullOrEmpty(request.RecToken))
			throw new ArgumentException("A card or a card token is required.", nameof(request));

		var message = _transport.Message(WayForPayOrderMessages.Charge(request, out var signed), "CHARGE", signed);
		return _transport.SendAsync(_transport.PaymentsApi.Charge(message, cancellationToken), WayForPayTransport.IsAccepted,
			WayForPayTransport.PaymentSignatureFields);
	}

	/// <summary>Finishes a charge after 3-D Secure.</summary>
	/// <param name="authTicket"><see cref="WayForPayTransaction.AuthTicket"/> of the charge.</param>
	/// <param name="md">The <c>MD</c> the card issuer posted back.</param>
	/// <param name="pares">The <c>PaRes</c> the card issuer posted back.</param>
	/// <param name="cancellationToken">Cancels the call.</param>
	public Task<WayForPayResponse<WayForPayTransaction>> Complete3DsAsync(string authTicket, string md, string pares,
		CancellationToken cancellationToken = default)
	{
		var message = new Complete3DsMessage
		{
			ApiVersion = 1,
			TransactionType = "COMPLETE_3DS",
			AuthorizationTicket = authTicket,
			Md = md,
			Pares = pares
		};
		return _transport.SendAsync(_transport.PaymentsApi.Complete3Ds(message, cancellationToken), WayForPayTransport.IsAccepted,
			WayForPayTransport.PaymentSignatureFields);
	}

	/// <summary>Takes held money.</summary>
	/// <param name="orderReference">The order whose money is held.</param>
	/// <param name="amount">How much to take.</param>
	/// <param name="currency">Currency of the amount.</param>
	/// <param name="cancellationToken">Cancels the call.</param>
	public Task<WayForPayResponse<WayForPayTransaction>> SettleAsync(string orderReference, decimal amount, string currency = "UAH",
		CancellationToken cancellationToken = default)
	{
		var message = _transport.Message(Change(orderReference, amount, currency), "SETTLE", Signed(orderReference, amount, currency));
		return _transport.SendAsync(_transport.PaymentsApi.Settle(message, cancellationToken), WayForPayTransport.IsAccepted,
			WayForPayTransport.StatusSignatureFields, WayForPayTransport.PaymentSignatureFields);
	}

	/// <summary>Returns the money of a payment, or releases held money.</summary>
	/// <param name="orderReference">The order to refund.</param>
	/// <param name="amount">How much to return.</param>
	/// <param name="comment">Why the money is returned.</param>
	/// <param name="currency">Currency of the amount.</param>
	/// <param name="cancellationToken">Cancels the call.</param>
	public Task<WayForPayResponse<WayForPayTransaction>> RefundAsync(string orderReference, decimal amount, string comment,
		string currency = "UAH", CancellationToken cancellationToken = default)
	{
		var change = Change(orderReference, amount, currency);
		change.Comment = comment;
		var message = _transport.Message(change, "REFUND", Signed(orderReference, amount, currency));
		return _transport.SendAsync(_transport.PaymentsApi.Refund(message, cancellationToken), WayForPayTransport.IsAccepted,
			WayForPayTransport.StatusSignatureFields);
	}

	/// <summary>
	/// The current state of an order. Succeeds whenever WayForPay reports a status, also for a declined payment: read
	/// <see cref="WayForPayTransaction.TransactionStatus"/>.
	/// </summary>
	public Task<WayForPayResponse<WayForPayTransaction>> GetStatusAsync(string orderReference, CancellationToken cancellationToken = default)
	{
		var message = _transport.Message(new OrderReferenceMessage { OrderReference = orderReference }, "CHECK_STATUS", new[] { orderReference });
		return _transport.SendAsync(_transport.PaymentsApi.CheckStatus(message, cancellationToken),
			transaction => !string.IsNullOrEmpty(transaction.TransactionStatus), WayForPayTransport.PaymentSignatureFields);
	}

	/// <summary>Transactions made between two moments.</summary>
	/// <param name="from">Start of the period.</param>
	/// <param name="to">End of the period.</param>
	/// <param name="apiVersion">2 returns more fields.</param>
	/// <param name="cancellationToken">Cancels the call.</param>
	public Task<WayForPayResponse<WayForPayTransactionList>> ListAsync(DateTimeOffset from, DateTimeOffset to, int apiVersion = 1,
		CancellationToken cancellationToken = default)
	{
		var dateBegin = from.ToUnixTimeSeconds();
		var dateEnd = to.ToUnixTimeSeconds();
		var message = _transport.Message(new TransactionListMessage { DateBegin = dateBegin, DateEnd = dateEnd }, "TRANSACTION_LIST",
			new[] { dateBegin.ToString(), dateEnd.ToString() }, apiVersion);
		return _transport.SendAsync(_transport.PaymentsApi.ListTransactions(message, cancellationToken), WayForPayTransport.IsOk);
	}

	/// <summary>Exchange rates on a date.</summary>
	/// <param name="date">The date of the rates.</param>
	/// <param name="currency">One currency; all of them when omitted.</param>
	/// <param name="cancellationToken">Cancels the call.</param>
	public Task<WayForPayResponse<WayForPayCurrencyRates>> GetCurrencyRatesAsync(DateTimeOffset date, string? currency = null,
		CancellationToken cancellationToken = default)
	{
		var orderDate = date.ToUnixTimeSeconds();
		var message = _transport.Message(new CurrencyRatesMessage { OrderDate = orderDate, Currency = currency }, "CURRENCY_RATES",
			new[] { orderDate.ToString() });
		return _transport.SendAsync(_transport.PaymentsApi.GetCurrencyRates(message, cancellationToken), WayForPayTransport.IsOk);
	}

	private static ChangeMessage Change(string orderReference, decimal amount, string currency) =>
		new() { OrderReference = orderReference, Amount = amount, Currency = currency };

	private static string[] Signed(string orderReference, decimal amount, string currency) =>
		new[] { orderReference, WayForPaySignature.Number(amount), currency };
}

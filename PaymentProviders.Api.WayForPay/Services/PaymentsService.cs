using Newtonsoft.Json.Linq;
using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Transport;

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

		var body = WayForPayOrderBody.Create(request, out var signed);
		if (request.Card is { } card)
		{
			body["card"] = card.Number;
			body["expMonth"] = card.ExpMonth;
			body["expYear"] = card.ExpYear;
			body["cardCvv"] = card.Cvv;
			body["cardHolder"] = card.Holder;
		}

		return SendPaymentAsync(_transport.Message("CHARGE", body, signed), cancellationToken);
	}

	/// <summary>Finishes a charge after 3-D Secure.</summary>
	/// <param name="authTicket"><see cref="WayForPayTransaction.AuthTicket"/> of the charge.</param>
	/// <param name="md">The <c>MD</c> the card issuer posted back.</param>
	/// <param name="pares">The <c>PaRes</c> the card issuer posted back.</param>
	/// <param name="cancellationToken">Cancels the call.</param>
	public Task<WayForPayResponse<WayForPayTransaction>> Complete3DsAsync(string authTicket, string md, string pares,
		CancellationToken cancellationToken = default) =>
		SendPaymentAsync(new JObject
		{
			["apiVersion"] = 1,
			["transactionType"] = "COMPLETE_3DS",
			["authorization_ticket"] = authTicket,
			["d3ds_md"] = md,
			["d3ds_pares"] = pares
		}, cancellationToken);

	/// <summary>Takes held money.</summary>
	/// <param name="orderReference">The order whose money is held.</param>
	/// <param name="amount">How much to take.</param>
	/// <param name="currency">Currency of the amount.</param>
	/// <param name="cancellationToken">Cancels the call.</param>
	public Task<WayForPayResponse<WayForPayTransaction>> SettleAsync(string orderReference, decimal amount, string currency = "UAH",
		CancellationToken cancellationToken = default) =>
		_transport.SendAsync<WayForPayTransaction>(WayForPayTransport.ApiUrl,
			_transport.Message("SETTLE", Change(orderReference, amount, currency), Signed(orderReference, amount, currency)),
			WayForPayTransport.IsAccepted, cancellationToken,
			WayForPayTransport.StatusSignatureFields, WayForPayTransport.PaymentSignatureFields);

	/// <summary>Returns the money of a payment, or releases held money.</summary>
	/// <param name="orderReference">The order to refund.</param>
	/// <param name="amount">How much to return.</param>
	/// <param name="comment">Why the money is returned.</param>
	/// <param name="currency">Currency of the amount.</param>
	/// <param name="cancellationToken">Cancels the call.</param>
	public Task<WayForPayResponse<WayForPayTransaction>> RefundAsync(string orderReference, decimal amount, string comment,
		string currency = "UAH", CancellationToken cancellationToken = default)
	{
		var body = Change(orderReference, amount, currency);
		body["comment"] = comment;
		return _transport.SendAsync<WayForPayTransaction>(WayForPayTransport.ApiUrl,
			_transport.Message("REFUND", body, Signed(orderReference, amount, currency)),
			WayForPayTransport.IsAccepted, cancellationToken, WayForPayTransport.StatusSignatureFields);
	}

	/// <summary>
	/// The current state of an order. Succeeds whenever WayForPay reports a status, also for a declined payment: read
	/// <see cref="WayForPayTransaction.TransactionStatus"/>.
	/// </summary>
	public Task<WayForPayResponse<WayForPayTransaction>> GetStatusAsync(string orderReference, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<WayForPayTransaction>(WayForPayTransport.ApiUrl,
			_transport.Message("CHECK_STATUS", new JObject { ["orderReference"] = orderReference }, new[] { orderReference }),
			answer => WayForPaySignature.Text(answer["transactionStatus"]).Length > 0,
			cancellationToken, WayForPayTransport.PaymentSignatureFields);

	/// <summary>Transactions made between two moments.</summary>
	/// <param name="from">Start of the period.</param>
	/// <param name="to">End of the period.</param>
	/// <param name="apiVersion">2 returns more fields, found in <see cref="WayForPayResult.AdditionalData"/>.</param>
	/// <param name="cancellationToken">Cancels the call.</param>
	public Task<WayForPayResponse<WayForPayTransactionList>> ListAsync(DateTimeOffset from, DateTimeOffset to, int apiVersion = 1,
		CancellationToken cancellationToken = default)
	{
		var dateBegin = from.ToUnixTimeSeconds();
		var dateEnd = to.ToUnixTimeSeconds();
		var body = new JObject { ["dateBegin"] = dateBegin, ["dateEnd"] = dateEnd };
		return _transport.SendAsync<WayForPayTransactionList>(WayForPayTransport.ApiUrl,
			_transport.Message("TRANSACTION_LIST", body, new[] { dateBegin.ToString(), dateEnd.ToString() }, apiVersion),
			WayForPayTransport.IsOk, cancellationToken);
	}

	/// <summary>Exchange rates on a date.</summary>
	/// <param name="date">The date of the rates.</param>
	/// <param name="currency">One currency; all of them when omitted.</param>
	/// <param name="cancellationToken">Cancels the call.</param>
	public Task<WayForPayResponse<WayForPayCurrencyRates>> GetCurrencyRatesAsync(DateTimeOffset date, string? currency = null,
		CancellationToken cancellationToken = default)
	{
		var orderDate = date.ToUnixTimeSeconds();
		var body = new JObject { ["orderDate"] = orderDate };
		if (currency != null)
			body["currency"] = currency;

		return _transport.SendAsync<WayForPayCurrencyRates>(WayForPayTransport.ApiUrl,
			_transport.Message("CURRENCY_RATES", body, new[] { orderDate.ToString() }),
			WayForPayTransport.IsOk, cancellationToken);
	}

	private Task<WayForPayResponse<WayForPayTransaction>> SendPaymentAsync(JObject message, CancellationToken cancellationToken) =>
		_transport.SendAsync<WayForPayTransaction>(WayForPayTransport.ApiUrl, message, WayForPayTransport.IsAccepted,
			cancellationToken, WayForPayTransport.PaymentSignatureFields);

	private static JObject Change(string orderReference, decimal amount, string currency) =>
		new()
		{
			["orderReference"] = orderReference,
			["amount"] = WayForPayJson.Amount(amount),
			["currency"] = currency
		};

	private static string[] Signed(string orderReference, decimal amount, string currency) =>
		new[] { orderReference, WayForPaySignature.Number(amount), currency };
}

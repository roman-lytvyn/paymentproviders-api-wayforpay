using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Transport;
using PaymentProviders.Api.WayForPay.Transport.Messages;

namespace PaymentProviders.Api.WayForPay.Services;

/// <summary>
/// Regular payments, identified by the order that started them. These calls are authorised by the merchant password.
/// </summary>
public sealed class RegularPaymentsService
{
	private readonly WayForPayTransport _transport;

	internal RegularPaymentsService(WayForPayTransport transport) => _transport = transport;

	/// <summary>The state of a regular payment.</summary>
	public Task<WayForPayResponse<WayForPayRegularPayment>> GetStatusAsync(string orderReference, CancellationToken cancellationToken = default) =>
		SendAsync("STATUS", orderReference, cancellationToken);

	/// <summary>Pauses a regular payment.</summary>
	public Task<WayForPayResponse<WayForPayRegularPayment>> SuspendAsync(string orderReference, CancellationToken cancellationToken = default) =>
		SendAsync("SUSPEND", orderReference, cancellationToken);

	/// <summary>Continues a paused regular payment.</summary>
	public Task<WayForPayResponse<WayForPayRegularPayment>> ResumeAsync(string orderReference, CancellationToken cancellationToken = default) =>
		SendAsync("RESUME", orderReference, cancellationToken);

	/// <summary>Removes a regular payment.</summary>
	public Task<WayForPayResponse<WayForPayRegularPayment>> RemoveAsync(string orderReference, CancellationToken cancellationToken = default) =>
		SendAsync("REMOVE", orderReference, cancellationToken);

	/// <summary>Changes the amount, frequency and period of a regular payment.</summary>
	public Task<WayForPayResponse<WayForPayRegularPayment>> ChangeAsync(WayForPayRegularChangeRequest request,
		CancellationToken cancellationToken = default)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));

		return SendAsync(new RegularMessage
		{
			RequestType = "CHANGE",
			OrderReference = request.OrderReference,
			RegularMode = request.RegularMode,
			Amount = request.Amount,
			Currency = request.Currency,
			DateBegin = WayForPayOrderMessages.Date(request.DateBegin),
			DateEnd = WayForPayOrderMessages.Date(request.DateEnd)
		}, cancellationToken);
	}

	private Task<WayForPayResponse<WayForPayRegularPayment>> SendAsync(string requestType, string orderReference,
		CancellationToken cancellationToken) =>
		SendAsync(new RegularMessage { RequestType = requestType, OrderReference = orderReference }, cancellationToken);

	private Task<WayForPayResponse<WayForPayRegularPayment>> SendAsync(RegularMessage message, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(_transport.Settings.MerchantPassword))
			throw new InvalidOperationException("Regular payments need MerchantPassword in the client settings.");

		message.MerchantAccount = _transport.Settings.MerchantAccount;
		message.MerchantPassword = _transport.Settings.MerchantPassword!;
		return _transport.SendAsync(_transport.RegularApi.Send(message, cancellationToken), WayForPayTransport.IsRegularOk);
	}
}

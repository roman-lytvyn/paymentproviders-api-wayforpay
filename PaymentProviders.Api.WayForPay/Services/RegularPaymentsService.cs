using System.Globalization;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Transport;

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

		var body = WayForPayTransport.Body(request);
		body["dateBegin"] = request.DateBegin.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
		body["dateEnd"] = request.DateEnd.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
		return SendAsync("CHANGE", body, cancellationToken);
	}

	private Task<WayForPayResponse<WayForPayRegularPayment>> SendAsync(string requestType, string orderReference,
		CancellationToken cancellationToken) =>
		SendAsync(requestType, new JObject { ["orderReference"] = orderReference }, cancellationToken);

	private Task<WayForPayResponse<WayForPayRegularPayment>> SendAsync(string requestType, JObject body, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(_transport.Settings.MerchantPassword))
			throw new InvalidOperationException("Regular payments need MerchantPassword in the client settings.");

		body["requestType"] = requestType;
		body["merchantAccount"] = _transport.Settings.MerchantAccount;
		body["merchantPassword"] = _transport.Settings.MerchantPassword;
		return _transport.SendAsync<WayForPayRegularPayment>(WayForPayTransport.RegularUrl, body, WayForPayTransport.IsRegularOk,
			cancellationToken);
	}
}

using Newtonsoft.Json.Linq;
using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Transport;

namespace PaymentProviders.Api.WayForPay.Services;

/// <summary>Orders the buyer pays by a link or a QR code.</summary>
public sealed class InvoicesService
{
	private readonly WayForPayTransport _transport;

	internal InvoicesService(WayForPayTransport transport) => _transport = transport;

	/// <summary>Creates an invoice.</summary>
	public Task<WayForPayResponse<WayForPayInvoice>> CreateAsync(WayForPayInvoiceRequest request, CancellationToken cancellationToken = default) =>
		SendOrderAsync("CREATE_INVOICE", "invoiceUrl", request, cancellationToken);

	/// <summary>Creates a payment QR code.</summary>
	public Task<WayForPayResponse<WayForPayInvoice>> CreateQrCodeAsync(WayForPayInvoiceRequest request, CancellationToken cancellationToken = default) =>
		SendOrderAsync("CREATE_QR", "imageUrl", request, cancellationToken);

	/// <summary>Removes an invoice.</summary>
	public Task<WayForPayResponse<WayForPayResult>> RemoveAsync(string orderReference, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<WayForPayResult>(WayForPayTransport.ApiUrl,
			_transport.Message("REMOVE_INVOICE", new JObject { ["orderReference"] = orderReference }, new[] { orderReference }),
			WayForPayTransport.IsOk, cancellationToken);

	private Task<WayForPayResponse<WayForPayInvoice>> SendOrderAsync(string transactionType, string link, WayForPayInvoiceRequest request,
		CancellationToken cancellationToken)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));

		var body = WayForPayOrderBody.Create(request, out var signed);
		if (request.PaymentSystems.Count > 0)
			body["paymentSystems"] = string.Join(";", request.PaymentSystems);

		return _transport.SendAsync<WayForPayInvoice>(WayForPayTransport.ApiUrl, _transport.Message(transactionType, body, signed),
			answer => WayForPayTransport.IsOk(answer) || WayForPaySignature.Text(answer[link]).Length > 0, cancellationToken);
	}
}

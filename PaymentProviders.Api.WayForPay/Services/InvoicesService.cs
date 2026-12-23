using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Transport;
using PaymentProviders.Api.WayForPay.Transport.Messages;

namespace PaymentProviders.Api.WayForPay.Services;

/// <summary>Orders the buyer pays by a link or a QR code.</summary>
public sealed class InvoicesService
{
	private readonly WayForPayTransport _transport;

	internal InvoicesService(WayForPayTransport transport) => _transport = transport;

	/// <summary>Creates an invoice.</summary>
	public Task<WayForPayResponse<WayForPayInvoice>> CreateAsync(WayForPayInvoiceRequest request, CancellationToken cancellationToken = default)
	{
		var message = Build("CREATE_INVOICE", request);
		return _transport.SendAsync(_transport.InvoicesApi.Create(message, cancellationToken),
			invoice => WayForPayTransport.IsOk(invoice) || !string.IsNullOrEmpty(invoice.InvoiceUrl));
	}

	/// <summary>Creates a payment QR code.</summary>
	public Task<WayForPayResponse<WayForPayInvoice>> CreateQrCodeAsync(WayForPayInvoiceRequest request, CancellationToken cancellationToken = default)
	{
		var message = Build("CREATE_QR", request);
		return _transport.SendAsync(_transport.InvoicesApi.CreateQrCode(message, cancellationToken),
			invoice => WayForPayTransport.IsOk(invoice) || !string.IsNullOrEmpty(invoice.ImageUrl));
	}

	/// <summary>Removes an invoice.</summary>
	public Task<WayForPayResponse<WayForPayResult>> RemoveAsync(string orderReference, CancellationToken cancellationToken = default)
	{
		var message = _transport.Message(new OrderReferenceMessage { OrderReference = orderReference }, "REMOVE_INVOICE", new[] { orderReference });
		return _transport.SendAsync(_transport.InvoicesApi.Remove(message, cancellationToken), WayForPayTransport.IsOk);
	}

	private InvoiceMessage Build(string transactionType, WayForPayInvoiceRequest request)
	{
		var message = WayForPayOrderMessages.Invoice(request, out var signed);
		return _transport.Message(message, transactionType, signed);
	}
}

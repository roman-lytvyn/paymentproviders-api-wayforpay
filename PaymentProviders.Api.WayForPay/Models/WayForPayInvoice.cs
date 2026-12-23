namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>An invoice or a payment QR code.</summary>
public class WayForPayInvoice : WayForPayResult
{
	/// <summary>Where the buyer pays.</summary>
	public string? InvoiceUrl { get; set; }

	public string? QrCode { get; set; }

	/// <summary>Image of a payment QR code.</summary>
	public string? ImageUrl { get; set; }
}

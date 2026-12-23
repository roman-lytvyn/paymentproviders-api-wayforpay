using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Transport.Messages;

internal sealed class InvoiceMessage : OrderMessage
{
	[JsonProperty("language")]
	public string? Language { get; set; }

	[JsonProperty("serviceUrl")]
	public string? ServiceUrl { get; set; }

	[JsonProperty("returnUrl")]
	public string? ReturnUrl { get; set; }

	[JsonProperty("alternativeAmount")]
	public decimal? AlternativeAmount { get; set; }

	[JsonProperty("alternativeCurrency")]
	public string? AlternativeCurrency { get; set; }

	[JsonProperty("holdTimeout")]
	public int? HoldTimeout { get; set; }

	[JsonProperty("orderTimeout")]
	public int? OrderTimeout { get; set; }

	[JsonProperty("paymentSystems")]
	public string? PaymentSystems { get; set; }

	[JsonProperty("defaultPaymentSystem")]
	public string? DefaultPaymentSystem { get; set; }
}

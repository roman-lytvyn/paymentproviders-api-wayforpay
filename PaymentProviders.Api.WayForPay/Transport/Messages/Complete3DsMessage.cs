using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Transport.Messages;

internal sealed class Complete3DsMessage : WayForPayMessage
{
	[JsonProperty("authorization_ticket")]
	public string AuthorizationTicket { get; set; } = null!;

	[JsonProperty("d3ds_md")]
	public string Md { get; set; } = null!;

	[JsonProperty("d3ds_pares")]
	public string Pares { get; set; } = null!;
}

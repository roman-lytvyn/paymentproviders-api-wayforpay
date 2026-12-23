using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Transport.Messages;

internal class StoreMessage : ManagementMessage
{
	[JsonProperty("site")]
	public string? Site { get; set; }

	[JsonProperty("phone")]
	public string? Phone { get; set; }

	[JsonProperty("email")]
	public string? Email { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("compensationCardNumber")]
	public string? CompensationCardNumber { get; set; }

	[JsonProperty("compensationCardExpYear")]
	public string? CompensationCardExpYear { get; set; }

	[JsonProperty("compensationCardExpMonth")]
	public string? CompensationCardExpMonth { get; set; }

	[JsonProperty("compensationCardCvv")]
	public string? CompensationCardCvv { get; set; }

	[JsonProperty("compensationCardHolder")]
	public string? CompensationCardHolder { get; set; }

	[JsonProperty("compensationCardToken")]
	public string? CompensationCardToken { get; set; }

	[JsonProperty("compensationAccount")]
	public string? CompensationAccount { get; set; }

	[JsonProperty("compensationAccountMfo")]
	public string? CompensationAccountMfo { get; set; }

	[JsonProperty("compensationAccountOkpo")]
	public string? CompensationAccountOkpo { get; set; }

	[JsonProperty("compensationAccountName")]
	public string? CompensationAccountName { get; set; }
}

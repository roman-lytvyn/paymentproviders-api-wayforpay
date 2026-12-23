using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Transport.Messages;

internal sealed class TransactionListMessage : WayForPayMessage
{
	[JsonProperty("dateBegin")]
	public long DateBegin { get; set; }

	[JsonProperty("dateEnd")]
	public long DateEnd { get; set; }
}

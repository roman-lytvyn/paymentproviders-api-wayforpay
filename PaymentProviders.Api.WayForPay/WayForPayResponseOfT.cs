namespace PaymentProviders.Api.WayForPay;

/// <summary>The outcome of a WayForPay call that answers with a body.</summary>
public class WayForPayResponse<T> : WayForPayResponse
{
	/// <summary>The parsed body of a successful call; empty when WayForPay answered without one.</summary>
	public T? Value { get; set; }
}

namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>Transactions of a period.</summary>
public class WayForPayTransactionList : WayForPayResult
{
	public List<WayForPayTransaction> TransactionList { get; set; } = new();
}

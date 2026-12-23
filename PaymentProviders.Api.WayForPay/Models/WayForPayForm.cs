namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>A signed form that takes the buyer's browser to WayForPay.</summary>
public class WayForPayForm
{
	public WayForPayForm(string action, IReadOnlyList<KeyValuePair<string, string>> fields)
	{
		Action = action;
		Fields = fields;
	}

	/// <summary>Address the form is posted to.</summary>
	public string Action { get; }

	/// <summary>Fields of the form. Lists repeat a name, such as <c>productName[]</c>.</summary>
	public IReadOnlyList<KeyValuePair<string, string>> Fields { get; }
}

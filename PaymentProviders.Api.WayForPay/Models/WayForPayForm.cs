using System.Net;
using System.Text;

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

	/// <summary>An HTML page that posts the form at once, with a button for browsers without scripts.</summary>
	public string ToHtmlPage(string buttonText = "Pay")
	{
		var html = new StringBuilder("<!DOCTYPE html><html><head><meta charset=\"utf-8\"></head><body>");
		html.Append("<form method=\"post\" action=\"").Append(Encode(Action)).Append("\" accept-charset=\"utf-8\">");
		foreach (var field in Fields)
		{
			html.Append("<input type=\"hidden\" name=\"").Append(Encode(field.Key))
				.Append("\" value=\"").Append(Encode(field.Value)).Append("\">");
		}

		html.Append("<noscript><button type=\"submit\">").Append(Encode(buttonText)).Append("</button></noscript>");
		html.Append("</form><script>document.forms[0].submit();</script></body></html>");
		return html.ToString();
	}

	private static string Encode(string value) => WebUtility.HtmlEncode(value);
}

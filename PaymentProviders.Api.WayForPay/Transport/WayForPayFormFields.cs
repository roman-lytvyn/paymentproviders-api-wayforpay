using System.Collections;
using System.Globalization;
using Newtonsoft.Json.Serialization;
using PaymentProviders.Api.WayForPay.Models;

namespace PaymentProviders.Api.WayForPay.Transport;

/// <summary>The fields of a form that carries a message, as WayForPay's pages expect them.</summary>
internal static class WayForPayFormFields
{
	/// <summary>The fields of <paramref name="message"/>, then the <paramref name="additional"/> ones it does not already write.</summary>
	public static List<KeyValuePair<string, string>> From(object message, IDictionary<string, string> additional)
	{
		var fields = new List<KeyValuePair<string, string>>();
		foreach (var property in WayForPayJson.Contract(message.GetType()).Properties)
		{
			if (property.Ignored || property.ValueProvider!.GetValue(message) is not { } value)
				continue;

			if (value is IEnumerable items and not string)
				fields.AddRange(items.Cast<object>().Select(item => new KeyValuePair<string, string>(property.PropertyName + "[]", Text(item))));
			else
				fields.Add(new KeyValuePair<string, string>(property.PropertyName!, Text(value)));
		}

		// A field the message already writes is kept.
		fields.AddRange(additional.Where(field => fields.All(written => written.Key != field.Key)));
		return fields;
	}

	private static string Text(object value) => value switch
	{
		decimal number => WayForPaySignature.Number(number),
		IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
		_ => value.ToString() ?? ""
	};
}

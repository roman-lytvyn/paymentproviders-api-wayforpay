using System.Globalization;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace PaymentProviders.Api.WayForPay.Transport;

internal static class WayForPayJson
{
	public static readonly JsonSerializerSettings Settings = Create();

	/// <summary>The same settings, but a value of the wrong type is skipped instead of failing the read.</summary>
	private static readonly JsonSerializerSettings Lenient = Create(lenient: true);

	/// <summary>The contract the requests are written with; it also lists the fields of a form.</summary>
	public static JsonObjectContract Contract(Type type) => (JsonObjectContract)Settings.ContractResolver!.ResolveContract(type);

	/// <summary>Reads <paramref name="body"/> as a <typeparamref name="T"/>; <c>null</c> when it is not a JSON object.</summary>
	public static T? Parse<T>(string? body) where T : class
	{
		if (string.IsNullOrWhiteSpace(body) || !body!.TrimStart().StartsWith("{", StringComparison.Ordinal))
			return null;

		try
		{
			return JsonConvert.DeserializeObject<T>(body, Lenient);
		}
		catch (JsonException)
		{
			return null;
		}
	}

	private static JsonSerializerSettings Create(bool lenient = false)
	{
		var settings = new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore,
			DateParseHandling = DateParseHandling.None,
			FloatParseHandling = FloatParseHandling.Decimal,
			ContractResolver = new DefaultContractResolver { NamingStrategy = new CamelCaseNamingStrategy() },
			Converters = { new AmountConverter() }
		};
		if (lenient)
			settings.Error = (_, args) => args.ErrorContext.Handled = true;
		return settings;
	}

	/// <summary>Writes amounts with the digits that are signed: 100, not 100.0.</summary>
	private sealed class AmountConverter : JsonConverter
	{
		public override bool CanRead => false;

		public override bool CanConvert(Type objectType) => objectType == typeof(decimal) || objectType == typeof(decimal?);

		public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) =>
			writer.WriteRawValue(WayForPaySignature.Number((decimal)value!));

		public override object ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer) =>
			throw new NotSupportedException();
	}
}

/// <summary>Reads a UNIX timestamp that may come as a number, a text or an empty text.</summary>
internal sealed class UnixTimeConverter : JsonConverter
{
	public override bool CanWrite => false;

	public override bool CanConvert(Type objectType) => objectType == typeof(DateTimeOffset?);

	public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
	{
		var text = Convert.ToString(reader.Value, CultureInfo.InvariantCulture);
		return long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seconds) && seconds > 0
			? DateTimeOffset.FromUnixTimeSeconds(seconds)
			: null;
	}

	public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) =>
		throw new NotSupportedException();
}

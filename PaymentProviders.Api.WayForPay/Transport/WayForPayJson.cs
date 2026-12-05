using System.Globalization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace PaymentProviders.Api.WayForPay.Transport;

internal static class WayForPayJson
{
	public static readonly JsonSerializerSettings Settings = new()
	{
		NullValueHandling = NullValueHandling.Ignore,
		DateParseHandling = DateParseHandling.None,
		FloatParseHandling = FloatParseHandling.Decimal,
		ContractResolver = new DefaultContractResolver { NamingStrategy = new CamelCaseNamingStrategy() },
		Converters = { new AmountConverter() }
	};

	public static readonly JsonSerializer Serializer = JsonSerializer.Create(Settings);

	/// <summary>The body as a JSON object, or <c>null</c> when it is something else.</summary>
	public static JObject? ReadObject(string? body)
	{
		try
		{
			return string.IsNullOrWhiteSpace(body) ? null : JsonConvert.DeserializeObject<JObject>(body!, Settings);
		}
		catch (JsonException)
		{
			return null;
		}
	}

	/// <summary>An amount as a JSON number with the digits that are signed.</summary>
	public static JRaw Amount(decimal value) => new(WayForPaySignature.Number(value));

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

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.WayForPay.Transport;

/// <summary>HMAC-MD5 of the values joined with <c>;</c>, as lowercase hex.</summary>
internal static class WayForPaySignature
{
	public static string Sign(string secretKey, IEnumerable<string> values)
	{
		using var hmac = new HMACMD5(Encoding.UTF8.GetBytes(secretKey));
		var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(string.Join(";", values)));
		return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
	}

	/// <summary>The text of an amount, the same in the request and in its signature.</summary>
	public static string Number(decimal value) => value.ToString("0.############################", CultureInfo.InvariantCulture);

	/// <summary>The text of a JSON value; a received number keeps the digits it was sent with.</summary>
	public static string Text(JToken? token) =>
		token is JValue { Value: { } value } ? Convert.ToString(value, CultureInfo.InvariantCulture) ?? "" : "";

	/// <summary>Compares two signatures in a time that does not depend on where they differ.</summary>
	public static bool Matches(string? received, string expected)
	{
		if (received == null || received.Length != expected.Length)
			return false;

		var difference = 0;
		for (var i = 0; i < expected.Length; i++)
			difference |= received[i] ^ expected[i];
		return difference == 0;
	}
}

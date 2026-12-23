using System.Text.Json;

namespace PaymentProviders.Api.WayForPay.IntegrationTests;

/// <summary>
/// Settings of the WayForPay merchant the integration tests run against. Each value comes from an environment variable,
/// with a JSON key file as the fallback. The file is named by <c>WAYFORPAY_KEY_FILE</c> and holds the members named in brackets:
/// <list type="bullet">
/// <item><c>WAYFORPAY_MERCHANT_ACCOUNT</c> [<c>merchantAccount</c>] - the login of a test merchant.</item>
/// <item><c>WAYFORPAY_SECRET_KEY</c> [<c>secretKey</c>] - its secret key.</item>
/// <item><c>WAYFORPAY_MERCHANT_PASSWORD</c> [<c>merchantPassword</c>] - optional, needed for regular payments.</item>
/// </list>
/// </summary>
public static class WayForPayTestConfig
{
	public static string? MerchantAccount => Read("WAYFORPAY_MERCHANT_ACCOUNT", "merchantAccount");

	public static string? SecretKey => Read("WAYFORPAY_SECRET_KEY", "secretKey");

	public static string? MerchantPassword => Read("WAYFORPAY_MERCHANT_PASSWORD", "merchantPassword");

	public static bool IsComplete => MerchantAccount != null && SecretKey != null;

	private static string? Read(string variable, string member)
	{
		var value = Environment.GetEnvironmentVariable(variable);
		if (string.IsNullOrWhiteSpace(value))
			value = FromFile(member);
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}

	private static string? FromFile(string member)
	{
		var path = Environment.GetEnvironmentVariable("WAYFORPAY_KEY_FILE");
		if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
			return null;

		var text = File.ReadAllText(path);
		if (string.IsNullOrWhiteSpace(text))
			return null;

		using var document = JsonDocument.Parse(text);
		if (document.RootElement.ValueKind != JsonValueKind.Object)
			return null;
		foreach (var property in document.RootElement.EnumerateObject())
			if (string.Equals(property.Name, member, StringComparison.OrdinalIgnoreCase) && property.Value.ValueKind == JsonValueKind.String)
				return property.Value.GetString();
		return null;
	}
}

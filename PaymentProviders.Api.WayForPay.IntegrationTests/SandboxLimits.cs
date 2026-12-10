namespace PaymentProviders.Api.WayForPay.IntegrationTests;

/// <summary>Operations no test can call successfully with a test merchant, each with the reason.</summary>
public static class SandboxLimits
{
	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();

		Add(reasons, "Needs the 3-D Secure result the bank posts back after the cardholder passes the challenge in a browser.",
			"POST /api COMPLETE_3DS");

		Add(reasons, "Moves money out of the merchant balance, which a test merchant does not have.",
			"POST /api P2P_CREDIT", "POST /api P2P_ACCOUNT");

		Add(reasons, "Needs a regular payment, which the buyer starts on the payment page in a browser, and the merchant password.",
			"POST /regularApi STATUS", "POST /regularApi SUSPEND", "POST /regularApi RESUME", "POST /regularApi REMOVE", "POST /regularApi CHANGE");

		Add(reasons, "The management API is enabled by WayForPay for a merchant on request.",
			"POST /mms/addMerchant.php", "POST /mms/addPartner.php", "POST /mms/updatePartner.php", "POST /mms/partnerInfo.php",
			"POST /mms/merchantBalance.php");

		return reasons;
	}

	private static void Add(Dictionary<string, string> reasons, string reason, params string[] endpoints)
	{
		foreach (var endpoint in endpoints)
			reasons[endpoint] = reason;
	}
}

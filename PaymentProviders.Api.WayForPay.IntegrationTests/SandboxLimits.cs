namespace PaymentProviders.Api.WayForPay.IntegrationTests;

/// <summary>Operations no test can call successfully with a test merchant, each with the reason.</summary>
public static class SandboxLimits
{
	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();

		Add(reasons, "WayForPay answers every charge of a test card except the 3-D Secure card with 1122 Gate Declined or 1105 Invalid card number, " +
			"and the 3-D Secure card stays in status InProcessing (5100) until a cardholder passes the challenge in a browser, so no payment " +
			"is ever approved. A ticket of a pending charge with an invalid result is declined with 1122, and an unknown ticket is refused with 1124 Cardholder session expired.",
			"POST /api COMPLETE_3DS");

		Add(reasons, "No order of a test merchant is approved or held, so there is nothing to take: an unknown order is refused with 1127 " +
			"Order Not Found and an order waiting for 3-D Secure with 1126 Illegal Order State.",
			"POST /api SETTLE");

		Add(reasons, "No order of a test merchant is approved, so there is nothing to return: an unknown order is refused with 1127 " +
			"Order Not Found and an order waiting for 3-D Secure with 1123 Refund Not Allowed.",
			"POST /api REFUND");

		Add(reasons, "The test merchant is refused with 1118 Merchant Restriction.",
			"POST /api P2P_CREDIT", "POST /api P2P_ACCOUNT");

		Add(reasons, "A regular payment is started by the buyer on the payment page in a browser and managed with the merchant password, " +
			"which the test merchant does not have: a well-formed password is refused with 1113 Invalid signature.",
			"POST /regularApi STATUS", "POST /regularApi SUSPEND", "POST /regularApi RESUME", "POST /regularApi REMOVE", "POST /regularApi CHANGE");

		Add(reasons, "The management API is refused with 1129 ScriptError. Can't authorize merchant with SimpleSignature.",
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

using System.Text.RegularExpressions;

namespace PaymentProviders.Api.WayForPay.IntegrationTests;

/// <summary>
/// After a run, writes one line per operation of the client: <c>OK</c> (WayForPay accepted a call), <c>REFUSED</c> or
/// <c>NOT-RUN</c> (listed in <see cref="SandboxLimits"/> with the reason), <c>MISSING</c> (no result and no reason) or
/// <c>STALE</c> (listed as a limit although a call succeeded). The pipeline fails on the last two. The report goes to
/// the file named by <c>ENDPOINT_REPORT</c>, or next to the test assembly. An operation is named after its address
/// and, for the JSON API, its transaction or request type, such as <c>POST /api CHARGE</c>.
/// </summary>
[SetUpFixture]
public class EndpointReport
{
	/// <summary>Every operation of <c>WayForPayApiClient</c> that sends a request.</summary>
	public static IReadOnlyList<string> AllEndpoints { get; } = new[]
	{
		"POST /api CHARGE", "POST /api COMPLETE_3DS", "POST /api SETTLE", "POST /api REFUND", "POST /api CHECK_STATUS",
		"POST /api TRANSACTION_LIST", "POST /api CURRENCY_RATES",
		"POST /api CREATE_INVOICE", "POST /api CREATE_QR", "POST /api REMOVE_INVOICE",
		"POST /api P2P_CREDIT", "POST /api P2P_ACCOUNT",
		"POST /regularApi STATUS", "POST /regularApi SUSPEND", "POST /regularApi RESUME", "POST /regularApi REMOVE", "POST /regularApi CHANGE",
		"POST /mms/addMerchant.php", "POST /mms/addPartner.php", "POST /mms/updatePartner.php", "POST /mms/partnerInfo.php",
		"POST /mms/merchantBalance.php",
		"POST /pay"
	};

	[OneTimeTearDown]
	public void Write()
	{
		if (EndpointRecorder.Calls.IsEmpty)
			return;

		var endpoints = AllEndpoints;
		var statuses = EndpointRecorder.Calls
			.Select(call => (Endpoint: $"{call.Method} {call.Path}", call.Status))
			.ToLookup(call => call.Endpoint, call => call.Status);

		var lines = endpoints.Select(endpoint =>
		{
			var succeeded = statuses[endpoint].Any(status => status is >= 200 and < 300);
			var seen = statuses[endpoint].Any() ? " [" + string.Join(",", statuses[endpoint].Distinct().OrderBy(s => s)) + "]" : "";
			if (SandboxLimits.Reasons.TryGetValue(endpoint, out var reason))
				return $"{(succeeded ? "STALE" : seen.Length > 0 ? "REFUSED" : "NOT-RUN")} {endpoint}{seen} - {reason}";
			return $"{(succeeded ? "OK" : "MISSING")} {endpoint}{seen}";
		}).ToList();

		var totals = lines.GroupBy(line => line.Split(' ')[0]).Select(group => $"{group.Key} {group.Count()}");
		lines.Insert(0, $"# {endpoints.Count} endpoints: {string.Join(", ", totals)}");

		var path = Environment.GetEnvironmentVariable("ENDPOINT_REPORT");
		if (string.IsNullOrWhiteSpace(path))
			path = Path.Combine(AppContext.BaseDirectory, "endpoints.txt");
		Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
		File.WriteAllLines(path, lines);
	}
}

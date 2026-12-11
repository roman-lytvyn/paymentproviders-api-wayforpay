namespace PaymentProviders.Api.WayForPay.IntegrationTests;

/// <summary>
/// Base of the integration tests, which call the WayForPay API with a test merchant, so nothing is charged. They are
/// skipped (not failed) when no merchant is configured, see <see cref="WayForPayTestConfig"/>.
/// </summary>
public abstract class TestsBase
{
	protected const string Domain = "shop.example.com";

	private static WayForPayApiClient? _client;

	/// <summary>A client whose requests are counted in the endpoint report.</summary>
	protected static WayForPayApiClient Api
	{
		get
		{
			if (!WayForPayTestConfig.IsComplete)
				Assert.Ignore("Set WAYFORPAY_MERCHANT_ACCOUNT and WAYFORPAY_SECRET_KEY (or WAYFORPAY_KEY_FILE) to run the integration tests.");

			return _client ??= new WayForPayApiClient(new WayForPayApiSettings
			{
				MerchantAccount = WayForPayTestConfig.MerchantAccount!,
				SecretKey = WayForPayTestConfig.SecretKey!,
				MerchantPassword = WayForPayTestConfig.MerchantPassword,
				Timeout = TimeSpan.FromSeconds(60)
			}, innerHandler: new EndpointRecorder());
		}
	}

	/// <summary>Fails the test unless WayForPay accepted the call, and returns what it answered with.</summary>
	protected static T Ok<T>(WayForPayResponse<T> response) where T : class
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		Assert.That(response.Value, Is.Not.Null);
		return response.Value!;
	}

	/// <summary>Fails the test unless WayForPay refused the call.</summary>
	protected static void Refused(WayForPayResponse response)
	{
		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Error, Is.Not.Null);
	}

	/// <summary>Fails the test unless WayForPay refused the call with the reason code given.</summary>
	protected static void RefusedWith(int code, WayForPayResponse response)
	{
		Assert.That(response.Error, Is.Not.Null, "The call was accepted.");
		Assert.That(response.Error!.Code, Is.EqualTo(code), Describe(response));
	}

	/// <summary>The status and error of a response, for assertion messages.</summary>
	protected static string Describe(WayForPayResponse response) =>
		$"{(int)response.StatusCode}: {response.Error}";

	/// <summary>A value that no earlier run has used.</summary>
	protected static string Unique(string prefix) => $"{prefix}-{DateTime.UtcNow:yyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6]}";

	protected static T Order<T>(string? reference = null) where T : WayForPayOrderRequest, new() => new()
	{
		MerchantDomainName = Domain,
		OrderReference = reference ?? Unique("order"),
		Amount = 1.00m,
		Currency = "UAH",
		Products = { new WayForPayProduct("Mug", 1.00m) }
	};

	/// <summary>Test card whose charge waits for 3-D Secure, the only charge a test merchant can start.</summary>
	protected const string ThreeDsCard = "5309233034765093";

	/// <summary>Test card the gate declines (reason 1122).</summary>
	protected const string DeclinedCard = "4242424242424242";

	/// <summary>A card number the gate does not know (reason 1105).</summary>
	protected const string UnknownCard = "4111111111111111";

	protected static WayForPayCard Card(string number) => new()
	{
		Number = number,
		ExpMonth = "12",
		ExpYear = DateTime.UtcNow.AddYears(2).ToString("yyyy"),
		Cvv = "123",
		Holder = "JANE DOE"
	};

	/// <summary>Charges a test card and returns what WayForPay answered with.</summary>
	protected static async Task<WayForPayResponse<WayForPayTransaction>> ChargeAsync(string orderReference, string? serviceUrl = null,
		string card = ThreeDsCard, string? transactionType = null)
	{
		var request = Order<WayForPayChargeRequest>(orderReference);
		request.ServiceUrl = serviceUrl;
		if (transactionType != null)
			request.MerchantTransactionType = transactionType;
		request.Card = Card(card);
		request.Client = new WayForPayClientInfo
		{
			FirstName = "Jane",
			LastName = "Doe",
			Email = "jane.doe@example.com",
			Phone = "380501234567",
			Country = "UKR",
			IpAddress = "127.0.0.1"
		};
		return await Api.Payments.ChargeAsync(request);
	}

	/// <summary>
	/// Starts a charge that waits for 3-D Secure. The shared gate declines the test card now and then, so the charge is
	/// repeated with a new order, and the test is inconclusive when the gate keeps declining.
	/// </summary>
	protected static async Task<(string OrderReference, WayForPayTransaction Charge)> ChargeWaitingForThreeDsAsync(string prefix,
		string? transactionType = null)
	{
		for (var attempt = 0; attempt < 4; attempt++)
		{
			var reference = Unique(prefix);
			var charge = await ChargeAsync(reference, transactionType: transactionType);
			if (charge.IsSuccess && charge.Value!.ReasonCode == WayForPayReasonCodes.Wait3DsData)
				return (reference, charge.Value);
		}

		Assert.Inconclusive("The gate declined the 3-D Secure test card four times in a row.");
		throw new InvalidOperationException();
	}
}

namespace PaymentProviders.Api.WayForPay.IntegrationTests;

public class InvoiceTests : TestsBase
{
	[Test]
	public async Task Invoice_IsCreatedAndRemoved()
	{
		var request = Order<WayForPayInvoiceRequest>();
		var invoice = Ok(await Api.Invoices.CreateAsync(request));
		Assert.That(invoice.InvoiceUrl, Is.Not.Empty);

		Ok(await Api.Invoices.RemoveAsync(request.OrderReference));
	}

	[Test]
	public async Task Invoice_WithOptions_IsCreatedAndRemoved()
	{
		var request = Order<WayForPayInvoiceRequest>();
		request.Language = "EN";
		request.OrderTimeout = 3600;
		request.PaymentSystems.Add(WayForPayPaymentSystems.Card);
		request.Client = new WayForPayClientInfo { FirstName = "Jane", LastName = "Doe", Email = "jane.doe@example.com", Phone = "380501234567" };

		Assert.That(Ok(await Api.Invoices.CreateAsync(request)).InvoiceUrl, Is.Not.Empty);
		Ok(await Api.Invoices.RemoveAsync(request.OrderReference));
	}

	[Test]
	public async Task QrCode_IsCreatedAndRemoved()
	{
		var request = Order<WayForPayInvoiceRequest>();
		var qr = Ok(await Api.Invoices.CreateQrCodeAsync(request));
		Assert.That(qr.ImageUrl, Is.Not.Empty);

		Ok(await Api.Invoices.RemoveAsync(request.OrderReference));
	}

	[Test]
	public async Task UnknownInvoice_IsNotRemoved() =>
		Refused(await Api.Invoices.RemoveAsync(Unique("unknown")));
}

public class PaymentPageTests : TestsBase
{
	[Test]
	public async Task PaymentPageLink_IsCreated()
	{
		var link = Ok(await Api.Checkout.CreatePaymentLinkAsync(Order<WayForPayPurchaseRequest>()));
		Assert.That(link.Url, Is.Not.Empty);
	}

	[Test]
	public async Task PaymentPageLink_WithOptions_IsCreated()
	{
		var request = Order<WayForPayPurchaseRequest>();
		request.Language = "EN";
		request.MerchantTransactionType = WayForPayTransactionTypes.Sale;
		request.ReturnUrl = "https://shop.example.com/thanks";
		request.PaymentSystems.Add(WayForPayPaymentSystems.Card);
		request.Client = new WayForPayClientInfo { FirstName = "Jane", LastName = "Doe", Email = "jane.doe@example.com", Phone = "380501234567" };

		Assert.That(Ok(await Api.Checkout.CreatePaymentLinkAsync(request)).Url, Is.Not.Empty);
	}
}

public class PaymentsTests : TestsBase
{
	[Test]
	public async Task Charge_WaitsForThreeDs()
	{
		var (reference, charge) = await ChargeWaitingForThreeDsAsync("charge");
		Assert.That(charge.ReasonCode, Is.EqualTo(WayForPayReasonCodes.Wait3DsData));
		Assert.That(charge.TransactionStatus, Is.EqualTo(WayForPayTransactionStatuses.InProcessing));
		Assert.That(charge.AuthTicket, Has.Length.EqualTo(32));
		Assert.That(charge.D3AcsUrl, Is.Not.Empty);

		var status = Ok(await Api.Payments.GetStatusAsync(reference));
		Assert.That(status.OrderReference, Is.EqualTo(reference));
		Assert.That(status.TransactionStatus, Is.EqualTo(WayForPayTransactionStatuses.InProcessing));
	}

	[Test]
	public async Task Hold_WaitsForThreeDs()
	{
		var (_, hold) = await ChargeWaitingForThreeDsAsync("hold", WayForPayTransactionTypes.Auth);
		Assert.That(hold.ReasonCode, Is.EqualTo(WayForPayReasonCodes.Wait3DsData));
	}

	[Test]
	public async Task ChargeOfDeclinedCard_IsRefused()
	{
		var charge = await ChargeAsync(Unique("declined"), card: DeclinedCard);
		RefusedWith(1122, charge);
		Assert.That(charge.Value!.TransactionStatus, Is.EqualTo(WayForPayTransactionStatuses.Declined));
	}

	[Test]
	public async Task ChargeOfUnknownCard_IsRefused() =>
		RefusedWith(1105, await ChargeAsync(Unique("unknown-card"), card: UnknownCard));

	[Test]
	public async Task ChargeOfCardWithBadChecksum_IsRefused() =>
		RefusedWith(1109, await ChargeAsync(Unique("bad-card"), card: "4444444444444444"));

	[Test]
	public async Task Settle_OfUnknownOrder_IsRefused() =>
		RefusedWith(1127, await Api.Payments.SettleAsync(Unique("unknown"), 1.00m));

	[Test]
	public async Task Settle_OfOrderWaitingForThreeDs_IsRefused()
	{
		var (reference, _) = await ChargeWaitingForThreeDsAsync("settle", WayForPayTransactionTypes.Auth);

		RefusedWith(1126, await Api.Payments.SettleAsync(reference, 1.00m));
	}

	[Test]
	public async Task Refund_OfUnknownOrder_IsRefused() =>
		RefusedWith(1127, await Api.Payments.RefundAsync(Unique("unknown"), 1.00m, "Integration test"));

	[Test]
	public async Task Refund_OfOrderWaitingForThreeDs_IsRefused()
	{
		var (reference, _) = await ChargeWaitingForThreeDsAsync("refund");

		RefusedWith(1123, await Api.Payments.RefundAsync(reference, 1.00m, "Integration test"));
	}

	[Test]
	public async Task ThreeDs_WithInvalidChallengeResult_IsDeclined()
	{
		var (_, charge) = await ChargeWaitingForThreeDsAsync("three-ds");

		RefusedWith(1122, await Api.Payments.Complete3DsAsync(charge.AuthTicket!, "md", "pares"));
	}

	[Test]
	public async Task ThreeDs_OfUnknownTicket_IsRefused() =>
		RefusedWith(1124, await Api.Payments.Complete3DsAsync(new string('0', 32), "md", "pares"));

	[Test]
	public async Task Transactions_AreListed()
	{
		var list = Ok(await Api.Payments.ListAsync(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow));
		Assert.That(list.TransactionList, Is.Not.Null);
	}

	[Test]
	public async Task Transactions_AreListedInVersion2()
	{
		var list = Ok(await Api.Payments.ListAsync(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow, apiVersion: 2));
		Assert.That(list.TransactionList, Is.Not.Null);
	}

	[Test]
	public async Task CurrencyRates_AreRead() =>
		Ok(await Api.Payments.GetCurrencyRatesAsync(DateTimeOffset.UtcNow));

	[Test]
	public async Task CurrencyRate_OfOneCurrency_IsRead() =>
		Ok(await Api.Payments.GetCurrencyRatesAsync(DateTimeOffset.UtcNow, "USD"));

	[Test]
	public async Task UnknownOrder_IsReportedAsDeclined()
	{
		var status = Ok(await Api.Payments.GetStatusAsync(Unique("unknown")));
		Assert.That(status.TransactionStatus, Is.EqualTo(WayForPayTransactionStatuses.Declined));
		Assert.That(status.ReasonCode, Is.EqualTo(1127));
	}
}

public class PayoutsTests : TestsBase
{
	[Test]
	public async Task PayoutToCard_IsRestrictedForTestMerchant() =>
		RefusedWith(1118, await Api.Payouts.ToCardAsync(new WayForPayCardPayoutRequest
		{
			OrderReference = Unique("p2p"),
			Amount = 1.00m,
			CardBeneficiary = DeclinedCard
		}));

	[Test]
	public async Task PayoutToAccount_IsRestrictedForTestMerchant() =>
		RefusedWith(1118, await Api.Payouts.ToAccountAsync(new WayForPayAccountPayoutRequest
		{
			OrderReference = Unique("p2p"),
			Amount = 1.00m,
			Iban = "UA213223130000026007233566001",
			Okpo = "3333333333",
			AccountName = "Jane Doe"
		}));
}

public class AccountsTests : TestsBase
{
	private const string Phone = "380501234567";
	private const string Email = "jane.doe@example.com";

	[Test]
	public async Task Balance_IsNotAvailable() =>
		RefusedWith(1129, await Api.Accounts.GetBalanceAsync());

	[Test]
	public async Task Partner_IsNotAvailable() =>
		RefusedWith(1129, await Api.Accounts.GetPartnerAsync(Unique("partner")));

	[Test]
	public async Task AddPartner_IsNotAvailable() =>
		RefusedWith(1129, await Api.Accounts.AddPartnerAsync(new WayForPayPartnerRequest { PartnerCode = Unique("partner"), Phone = Phone, Email = Email }));

	[Test]
	public async Task UpdatePartner_IsNotAvailable() =>
		RefusedWith(1129, await Api.Accounts.UpdatePartnerAsync(new WayForPayPartnerRequest { PartnerCode = Unique("partner"), Phone = Phone, Email = Email }));

	[Test]
	public async Task AddStore_IsNotAvailable() =>
		RefusedWith(1129, await Api.Accounts.AddStoreAsync(new WayForPayStoreRequest { Site = "https://shop.example.com", Phone = Phone, Email = Email }));
}

public class RegularPaymentsTests : TestsBase
{
	private WayForPayApiClient Client = null!;

	[SetUp]
	public void CreateClient()
	{
		_ = Api;
		Client = new WayForPayApiClient(new WayForPayApiSettings
		{
			MerchantAccount = WayForPayTestConfig.MerchantAccount!,
			SecretKey = WayForPayTestConfig.SecretKey!,
			// A well-formed password that no merchant owns; the test merchant has none.
			MerchantPassword = new string('0', 32)
		}, innerHandler: new EndpointRecorder());
	}

	[Test]
	public async Task Status_NeedsTheMerchantPassword() =>
		RefusedWith(1113, await Client.RegularPayments.GetStatusAsync(Unique("regular")));

	[Test]
	public async Task Suspend_NeedsTheMerchantPassword() =>
		RefusedWith(1113, await Client.RegularPayments.SuspendAsync(Unique("regular")));

	[Test]
	public async Task Resume_NeedsTheMerchantPassword() =>
		RefusedWith(1113, await Client.RegularPayments.ResumeAsync(Unique("regular")));

	[Test]
	public async Task Remove_NeedsTheMerchantPassword() =>
		RefusedWith(1113, await Client.RegularPayments.RemoveAsync(Unique("regular")));

	[Test]
	public async Task Change_NeedsTheMerchantPassword() =>
		RefusedWith(1113, await Client.RegularPayments.ChangeAsync(new WayForPayRegularChangeRequest
		{
			OrderReference = Unique("regular"),
			RegularMode = WayForPayRegularModes.Monthly,
			Amount = 1.00m,
			DateBegin = DateTime.UtcNow.AddDays(1),
			DateEnd = DateTime.UtcNow.AddMonths(3)
		}));
}

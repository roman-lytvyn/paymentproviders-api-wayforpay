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
	public async Task QrCode_IsCreated()
	{
		var qr = Ok(await Api.Invoices.CreateQrCodeAsync(Order<WayForPayInvoiceRequest>()));
		Assert.That(qr.ImageUrl, Is.Not.Empty);
	}
}

public class PaymentsTests : TestsBase
{
	[Test]
	public async Task PaymentPageLink_IsCreated()
	{
		var link = Ok(await Api.Checkout.CreatePaymentLinkAsync(Order<WayForPayPurchaseRequest>()));
		Assert.That(link.Url, Is.Not.Empty);
	}

	[Test]
	public async Task Charge_IsReadAndRefunded()
	{
		var reference = Unique("charge");
		var charge = await ChargeAsync(reference);
		Assert.That(charge.Value, Is.Not.Null, Describe(charge));
		if (charge.Value!.TransactionStatus != WayForPayTransactionStatuses.Approved)
			Assert.Inconclusive($"The test card was not approved: {charge.Value.TransactionStatus} {charge.Value.Reason}.");

		var status = Ok(await Api.Payments.GetStatusAsync(reference));
		Assert.That(status.TransactionStatus, Is.EqualTo(WayForPayTransactionStatuses.Approved));

		Ok(await Api.Payments.RefundAsync(reference, 1.00m, "Integration test"));
	}

	[Test]
	public async Task Hold_IsSettled()
	{
		var request = Order<WayForPayChargeRequest>();
		request.MerchantTransactionType = WayForPayTransactionTypes.Auth;
		request.Card = new WayForPayCard
		{
			Number = "4111111111111111",
			ExpMonth = "12",
			ExpYear = DateTime.UtcNow.AddYears(2).ToString("yyyy"),
			Cvv = "123",
			Holder = "JANE DOE"
		};
		request.Client = new WayForPayClientInfo { FirstName = "Jane", LastName = "Doe", Email = "jane.doe@example.com", Phone = "380501234567", Country = "UKR" };

		var hold = await Api.Payments.ChargeAsync(request);
		Assert.That(hold.Value, Is.Not.Null, Describe(hold));
		if (hold.Value!.TransactionStatus != WayForPayTransactionStatuses.WaitingAuthComplete)
			Assert.Inconclusive($"The amount was not held: {hold.Value.TransactionStatus} {hold.Value.Reason}.");

		Ok(await Api.Payments.SettleAsync(request.OrderReference, 1.00m));
	}

	[Test]
	public async Task Transactions_AreListed()
	{
		var list = Ok(await Api.Payments.ListAsync(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow));
		Assert.That(list.TransactionList, Is.Not.Null);
	}

	[Test]
	public async Task CurrencyRates_AreRead() =>
		Ok(await Api.Payments.GetCurrencyRatesAsync(DateTimeOffset.UtcNow));

	[Test]
	public async Task UnknownOrder_IsRefused() =>
		Refused(await Api.Payments.GetStatusAsync(Unique("unknown")));
}

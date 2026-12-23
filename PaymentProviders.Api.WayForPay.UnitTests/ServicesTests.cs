using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Webhooks;

namespace PaymentProviders.Api.WayForPay.UnitTests;

public class ServicesTests : ClientTestBase
{
	[Test]
	public void Payment_form_holds_the_signed_order_and_repeats_list_names()
	{
		var (client, handler) = Create();
		var request = Order<WayForPayPurchaseRequest>();
		request.PaymentSystems.AddRange(new[] { WayForPayPaymentSystems.Card, WayForPayPaymentSystems.GooglePay });
		request.Regular = new WayForPayRegularSchedule { Modes = { "monthly" }, Amount = 10.0m, DateNext = new DateTime(2030, 1, 5), On = true };
		request.AdditionalFields["deliveryCity"] = "Kyiv";
		request.AdditionalFields["amount"] = "1";

		var form = client.Checkout.CreatePaymentForm(request);

		string Single(string name) => form.Fields.Single(field => field.Key == name).Value;
		Assert.That(form.Action, Is.EqualTo("https://secure.wayforpay.com/pay"));
		Assert.That(Single("merchantSignature"), Is.EqualTo(OrderSignature));
		Assert.That(Single("amount"), Is.EqualTo("100.5"));
		Assert.That(form.Fields.Where(f => f.Key == "productName[]").Select(f => f.Value), Is.EqualTo(new[] { "Mug", "Стікер" }));
		Assert.That(form.Fields.Where(f => f.Key == "productPrice[]").Select(f => f.Value), Is.EqualTo(new[] { "90", "5.25" }));
		Assert.That(Single("paymentSystems"), Is.EqualTo("card;googlePay"));
		Assert.That(Single("regularMode"), Is.EqualTo("monthly"));
		Assert.That(Single("regularAmount"), Is.EqualTo("10"));
		Assert.That(Single("dateNext"), Is.EqualTo("05.01.2030"));
		Assert.That(Single("regularOn"), Is.EqualTo("1"));
		Assert.That(Single("deliveryCity"), Is.EqualTo("Kyiv"));
		Assert.That(handler.Requests, Is.Empty);
	}

	[Test]
	public void Payment_page_encodes_values()
	{
		var form = new WayForPayForm("https://secure.wayforpay.com/pay",
			new[] { new KeyValuePair<string, string>("productName[]", "\"><script>x</script>") });

		var html = form.ToHtmlPage();

		Assert.That(html, Does.Not.Contain("<script>x"));
		Assert.That(html, Does.Contain("&quot;&gt;&lt;script&gt;"));
	}

	[Test]
	public async Task Payment_link_posts_the_form_offline()
	{
		var (client, handler) = Create("{\"url\":\"https://secure.wayforpay.com/page?x=1\"}");

		var response = await client.Checkout.CreatePaymentLinkAsync(Order<WayForPayPurchaseRequest>());

		Assert.That(response.IsSuccess, Is.True);
		Assert.That(response.Value!.Url, Is.EqualTo("https://secure.wayforpay.com/page?x=1"));
		Assert.That(handler.Requests[0].RequestUri!.ToString(), Is.EqualTo("https://secure.wayforpay.com/pay?behavior=offline"));
		Assert.That(handler.ContentTypes[0], Is.EqualTo("application/x-www-form-urlencoded"));
		Assert.That(handler.Bodies[0], Does.Contain("merchantSignature=" + OrderSignature));
		Assert.That(handler.Bodies[0], Does.Contain("productName%5B%5D=Mug&productName%5B%5D="));
		Assert.That(handler.Bodies[0], Does.Contain("productCount%5B%5D=1&productCount%5B%5D=2"));
	}

	[Test]
	public void Verification_form_asks_for_a_card_lookup()
	{
		var (client, _) = Create();

		var form = client.Checkout.CreateCardVerificationForm(new WayForPayVerificationRequest
		{
			MerchantDomainName = "shop.example.com", OrderReference = "order-1"
		});

		Assert.That(form.Action, Is.EqualTo("https://secure.wayforpay.com/verify"));
		Assert.That(form.Fields.Single(f => f.Key == "paymentSystem").Value, Is.EqualTo("lookupCard"));
		Assert.That(form.Fields.Single(f => f.Key == "merchantSignature").Value, Has.Length.EqualTo(32));
	}

	[TestCase(true, "CREATE_INVOICE", "invoiceUrl")]
	[TestCase(false, "CREATE_QR", "imageUrl")]
	public async Task Invoice_and_qr_code_send_the_order(bool invoice, string type, string link)
	{
		var (client, handler) = Create("{\"" + link + "\":\"https://secure.wayforpay.com/i\"}");
		var request = Order<WayForPayInvoiceRequest>();

		var response = invoice ? await client.Invoices.CreateAsync(request) : await client.Invoices.CreateQrCodeAsync(request);

		Assert.That(response.IsSuccess, Is.True, response.Error?.Message);
		Assert.That((string?)Sent(handler)["transactionType"], Is.EqualTo(type));
		Assert.That((string?)Sent(handler)["merchantSignature"], Is.EqualTo(OrderSignature));
		Assert.That(Sent(handler).ContainsKey("paymentSystems"), Is.False);
	}

	[Test]
	public async Task Invoice_is_removed()
	{
		var (client, handler) = Create();

		var response = await client.Invoices.RemoveAsync("order-1");

		Assert.That(response.IsSuccess, Is.True);
		Assert.That((string?)Sent(handler)["transactionType"], Is.EqualTo("REMOVE_INVOICE"));
	}

	[TestCase("STATUS")]
	[TestCase("SUSPEND")]
	[TestCase("RESUME")]
	[TestCase("REMOVE")]
	public async Task Regular_payment_calls_use_the_password(string type)
	{
		var (client, handler) = Create("{\"reasonCode\":4100,\"status\":\"Active\",\"dateBegin\":1415379863}");
		var service = client.RegularPayments;

		var response = await (type switch
		{
			"STATUS" => service.GetStatusAsync("order-1"),
			"SUSPEND" => service.SuspendAsync("order-1"),
			"RESUME" => service.ResumeAsync("order-1"),
			_ => service.RemoveAsync("order-1")
		});

		Assert.That(response.IsSuccess, Is.True);
		Assert.That(response.Value!.Status, Is.EqualTo(WayForPayRegularStatuses.Active));
		Assert.That(handler.Requests[0].RequestUri!.ToString(), Is.EqualTo("https://api.wayforpay.com/regularApi"));
		Assert.That((string?)Sent(handler)["requestType"], Is.EqualTo(type));
		Assert.That((string?)Sent(handler)["merchantPassword"], Is.EqualTo(Password));
		Assert.That(Sent(handler).ContainsKey("merchantSignature"), Is.False);
	}

	[Test]
	public async Task Regular_payment_change_sends_dates_as_days()
	{
		var (client, handler) = Create("{\"reasonCode\":4100}");

		await client.RegularPayments.ChangeAsync(new WayForPayRegularChangeRequest
		{
			OrderReference = "order-1", RegularMode = WayForPayRegularModes.Monthly, Amount = 15m,
			DateBegin = new DateTime(2030, 1, 5), DateEnd = new DateTime(2030, 12, 5)
		});

		var body = Sent(handler);
		Assert.That((string?)body["requestType"], Is.EqualTo("CHANGE"));
		Assert.That((string?)body["regularMode"], Is.EqualTo("monthly"));
		Assert.That((string?)body["dateBegin"], Is.EqualTo("05.01.2030"));
		Assert.That((string?)body["dateEnd"], Is.EqualTo("05.12.2030"));
		Assert.That(handler.Bodies[0], Does.Contain("\"amount\":15,"));
	}

	[Test]
	public void Regular_payment_calls_need_the_password()
	{
		var client = WayForPayApiClient.Create(Account, Secret);

		Assert.Throws<InvalidOperationException>(() => client.RegularPayments.GetStatusAsync("order-1"));
	}

	[Test]
	public async Task Payout_to_a_card_signs_the_absent_token_as_empty()
	{
		var (client, handler) = Create();

		var response = await client.Payouts.ToCardAsync(new WayForPayCardPayoutRequest
		{
			OrderReference = "payout-1", Amount = 10m, CardBeneficiary = "4111111111111111"
		});

		Assert.That(response.IsSuccess, Is.True, response.Error?.Message);
		Assert.That((string?)Sent(handler)["transactionType"], Is.EqualTo("P2P_CREDIT"));
		Assert.That((string?)Sent(handler)["merchantSignature"], Is.EqualTo("43d2eb1185140645853f448249834e56"));
		Assert.That(Sent(handler).ContainsKey("rec2Token"), Is.False);
	}

	[Test]
	public void Payout_to_a_card_needs_exactly_one_recipient()
	{
		var (client, _) = Create();
		var request = new WayForPayCardPayoutRequest { OrderReference = "payout-1", Amount = 10m };

		Assert.Throws<ArgumentException>(() => client.Payouts.ToCardAsync(request));
		request.CardBeneficiary = "4111111111111111";
		request.Rec2Token = "token";
		Assert.Throws<ArgumentException>(() => client.Payouts.ToCardAsync(request));
	}

	[Test]
	public async Task Payout_to_an_account_sends_the_account()
	{
		var (client, handler) = Create();

		await client.Payouts.ToAccountAsync(new WayForPayAccountPayoutRequest
		{
			OrderReference = "payout-2", Amount = 10m, Iban = "UA000000000000000000000000000", Okpo = "00000000", AccountName = "Jane Doe"
		});

		Assert.That((string?)Sent(handler)["transactionType"], Is.EqualTo("P2P_ACCOUNT"));
		Assert.That((string?)Sent(handler)["okpo"], Is.EqualTo("00000000"));
		Assert.That((string?)Sent(handler)["accountName"], Is.EqualTo("Jane Doe"));
	}

	[TestCase("addMerchant.php")]
	[TestCase("addPartner.php")]
	[TestCase("updatePartner.php")]
	[TestCase("partnerInfo.php")]
	[TestCase("merchantBalance.php")]
	public async Task Account_operations_are_signed(string page)
	{
		var (client, handler) = Create("{\"reasonCode\":1100,\"balance_UAH\":12.5}");
		var accounts = client.Accounts;
		var partner = new WayForPayPartnerRequest { PartnerCode = "p1", Email = "jane.doe@example.com" };

		var succeeded = page switch
		{
			"addMerchant.php" => (await accounts.AddStoreAsync(new WayForPayStoreRequest { Site = "https://shop.example.com" })).IsSuccess,
			"addPartner.php" => (await accounts.AddPartnerAsync(partner)).IsSuccess,
			"updatePartner.php" => (await accounts.UpdatePartnerAsync(partner)).IsSuccess,
			"partnerInfo.php" => (await accounts.GetPartnerAsync("p1")).IsSuccess,
			_ => (await accounts.GetBalanceAsync(new DateTime(2030, 1, 5))).Value!.BalanceUah == 12.5m
		};

		Assert.That(succeeded, Is.True);
		Assert.That(handler.Requests[0].RequestUri!.ToString(), Is.EqualTo("https://api.wayforpay.com/mms/" + page));
		Assert.That((string?)Sent(handler)["merchantAccount"], Is.EqualTo(Account));
		Assert.That((string?)Sent(handler)["merchantSignature"], Has.Length.EqualTo(32));
	}

	private static string Notification() => ApprovedPayment();

	[Test]
	public void Notification_with_a_valid_signature_is_accepted()
	{
		var notifications = new WayForPayNotifications(Account, Secret);

		Assert.That(notifications.Verify(Notification()), Is.True);
		var payment = WayForPayNotifications.Parse(Notification());
		Assert.That(payment.OrderReference, Is.EqualTo("order-1"));
		Assert.That(payment.Amount, Is.EqualTo(100m));
	}

	[Test]
	public void Changed_or_foreign_notification_is_refused()
	{
		var notifications = new WayForPayNotifications(Account, Secret);

		Assert.That(notifications.Verify(Notification().Replace("100.00", "1.00")), Is.False);
		Assert.That(new WayForPayNotifications("other_merchant", Secret).Verify(Notification()), Is.False);
		Assert.That(new WayForPayNotifications(Account, "other-key").Verify(Notification()), Is.False);
		Assert.That(notifications.Verify("not json"), Is.False);
		Assert.That(notifications.Verify((string?)null), Is.False);
		Assert.Throws<ArgumentException>(() => WayForPayNotifications.Parse("not json"));
	}

	[Test]
	public void Return_form_fields_are_verified()
	{
		var fields = new Dictionary<string, string>
		{
			["merchantAccount"] = Account, ["orderReference"] = "order-1", ["amount"] = "100.00", ["currency"] = "UAH",
			["authCode"] = "541963", ["cardPan"] = "41****1111", ["transactionStatus"] = "Approved", ["reasonCode"] = "1100",
			["merchantSignature"] = PaymentAnswerSignature
		};

		Assert.That(new WayForPayNotifications(Account, Secret).Verify(fields), Is.True);
	}

	[Test]
	public void Answer_to_a_notification_is_signed()
	{
		var answer = new WayForPayNotifications(Account, Secret).Accept("order-1", DateTimeOffset.FromUnixTimeSeconds(1415379863));

		Assert.That(answer, Is.EqualTo("{\"orderReference\":\"order-1\",\"status\":\"accept\",\"time\":1415379863," +
			"\"signature\":\"c97888e5042424d5838a164b4f8b062b\"}"));
	}
}

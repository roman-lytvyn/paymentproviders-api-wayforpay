using System.Net;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.WayForPay.Models;

namespace PaymentProviders.Api.WayForPay.UnitTests;

public class PaymentsTests : ClientTestBase
{
	private static WayForPayChargeRequest Charge()
	{
		var request = Order<WayForPayChargeRequest>();
		request.Card = new WayForPayCard { Number = "4111111111111111", ExpMonth = "11", ExpYear = "30", Cvv = "111", Holder = "JANE DOE" };
		request.Client = new WayForPayClientInfo { AccountId = "42", FirstName = "Jane", IpAddress = "192.0.2.1" };
		return request;
	}

	[Test]
	public async Task Charge_sends_a_signed_order_with_the_signed_digits()
	{
		var (client, handler) = Create(ApprovedPayment());

		await client.Payments.ChargeAsync(Charge());

		var body = Sent(handler);
		Assert.That(handler.Requests[0].RequestUri!.ToString(), Is.EqualTo("https://api.wayforpay.com/api"));
		Assert.That((string?)body["transactionType"], Is.EqualTo("CHARGE"));
		Assert.That((string?)body["merchantAccount"], Is.EqualTo(Account));
		Assert.That((string?)body["merchantSignature"], Is.EqualTo(OrderSignature));
		Assert.That(handler.Bodies[0], Does.Contain("\"amount\":100.5,").And.Contain("\"productPrice\":[90,5.25]"));
		Assert.That(body["productName"]!.Values<string>(), Is.EqualTo(new[] { "Mug", "Стікер" }));
		Assert.That((string?)body["card"], Is.EqualTo("4111111111111111"));
		Assert.That((string?)body["cardCvv"], Is.EqualTo("111"));
		Assert.That((string?)body["clientAccountId"], Is.EqualTo("42"));
		Assert.That((string?)body["clientFirstName"], Is.EqualTo("Jane"));
		Assert.That((string?)body["clientIpAddress"], Is.EqualTo("192.0.2.1"));
		Assert.That(body.ContainsKey("recToken"), Is.False);
		Assert.That(body.ContainsKey("clientEmail"), Is.False);
		Assert.That(body.ContainsKey("Card"), Is.False);
	}

	[Test]
	public async Task Charge_takes_the_money_at_once_unless_told_otherwise()
	{
		var (client, handler) = Create(ApprovedPayment());

		await client.Payments.ChargeAsync(Charge());

		Assert.That((string?)Sent(handler)["merchantTransactionType"], Is.EqualTo("SALE"));
	}

	[Test]
	public async Task Approved_charge_with_a_valid_signature_succeeds()
	{
		var (client, _) = Create(ApprovedPayment());

		var response = await client.Payments.ChargeAsync(Charge());

		Assert.That(response.IsSuccess, Is.True, response.Error?.Message);
		Assert.That(response.Value!.Amount, Is.EqualTo(100m));
		Assert.That(response.Value.TransactionStatus, Is.EqualTo(WayForPayTransactionStatuses.Approved));
		Assert.That(response.Value.CreatedDate, Is.EqualTo(DateTimeOffset.FromUnixTimeSeconds(1415379863)));
		Assert.That(response.Value.ProcessingDate, Is.Null);
	}

	[TestCase("0123456789abcdef0123456789abcdef")]
	[TestCase("")]
	public async Task Approved_charge_with_a_wrong_or_missing_signature_fails(string signature)
	{
		var (client, _) = Create(ApprovedPayment(signature));

		var response = await client.Payments.ChargeAsync(Charge());

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Error!.InvalidSignature, Is.True);
		Assert.That(response.Value!.OrderReference, Is.EqualTo("order-1"));
	}

	[Test]
	public async Task Declined_charge_returns_the_reason()
	{
		var (client, _) = Create("{\"transactionStatus\":\"Declined\",\"reasonCode\":1104,\"reason\":\"Insufficient Funds\"}");

		var response = await client.Payments.ChargeAsync(Charge());

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Error!.Code, Is.EqualTo(WayForPayReasonCodes.InsufficientFunds));
		Assert.That(response.Error.ToString(), Is.EqualTo("1104 Insufficient Funds"));
		Assert.That(response.Value!.TransactionStatus, Is.EqualTo("Declined"));
	}

	[Test]
	public async Task Charge_waiting_for_3ds_succeeds()
	{
		var (client, _) = Create("{\"reasonCode\":5100,\"d3AcsUrl\":\"https://acs.example.com\",\"d3Md\":\"md\"," +
			"\"d3Pareq\":\"pareq\",\"authTicket\":\"ticket\"}");

		var response = await client.Payments.ChargeAsync(Charge());

		Assert.That(response.IsSuccess, Is.True);
		Assert.That(response.Value!.D3AcsUrl, Is.EqualTo("https://acs.example.com"));
		Assert.That(response.Value.D3Pareq, Is.EqualTo("pareq"));
		Assert.That(response.Value.AuthTicket, Is.EqualTo("ticket"));
	}

	[Test]
	public async Task Complete_3ds_sends_the_ticket_and_the_issuer_answer()
	{
		var (client, handler) = Create(ApprovedPayment());

		var response = await client.Payments.Complete3DsAsync("ticket", "md", "pares");

		var body = Sent(handler);
		Assert.That(response.IsSuccess, Is.True);
		Assert.That((string?)body["transactionType"], Is.EqualTo("COMPLETE_3DS"));
		Assert.That((string?)body["authorization_ticket"], Is.EqualTo("ticket"));
		Assert.That((string?)body["d3ds_md"], Is.EqualTo("md"));
		Assert.That((string?)body["d3ds_pares"], Is.EqualTo("pares"));
	}

	[Test]
	public void Charge_needs_a_card_or_a_token_and_a_product()
	{
		var (client, handler) = Create();
		var withoutCard = Order<WayForPayChargeRequest>();
		var withoutProduct = Charge();
		withoutProduct.Products.Clear();

		Assert.Throws<ArgumentException>(() => client.Payments.ChargeAsync(withoutCard));
		Assert.Throws<ArgumentException>(() => client.Payments.ChargeAsync(withoutProduct));
		Assert.That(handler.Requests, Is.Empty);
	}

	[Test]
	public async Task Status_succeeds_for_a_declined_payment()
	{
		var (client, handler) = Create("{\"orderReference\":\"order-1\",\"transactionStatus\":\"Declined\",\"reasonCode\":1101}");

		var response = await client.Payments.GetStatusAsync("order-1");

		Assert.That(response.IsSuccess, Is.True);
		Assert.That((string?)Sent(handler)["transactionType"], Is.EqualTo("CHECK_STATUS"));
		Assert.That((string?)Sent(handler)["merchantSignature"], Is.EqualTo("310baf0563ea0e254c06ea894e069713"));
	}

	[Test]
	public async Task Status_of_an_unknown_order_fails()
	{
		var (client, _) = Create("{\"reasonCode\":1127,\"reason\":\"Order Not Found\"}");

		var response = await client.Payments.GetStatusAsync("order-1");

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Error!.Code, Is.EqualTo(WayForPayReasonCodes.OrderNotFound));
	}

	[Test]
	public async Task Refund_checks_the_signature_of_the_short_answer()
	{
		var (client, handler) = Create("{\"merchantAccount\":\"test_merchant\",\"orderReference\":\"order-1\"," +
			"\"transactionStatus\":\"Refunded\",\"reasonCode\":1100,\"merchantSignature\":\"2278b360ff184e0596842470c7b277f1\"}");

		var response = await client.Payments.RefundAsync("order-1", 100.00m, "Returned goods");

		Assert.That(response.IsSuccess, Is.True, response.Error?.Message);
		Assert.That(handler.Bodies[0], Does.Contain("\"amount\":100,"));
		Assert.That((string?)Sent(handler)["comment"], Is.EqualTo("Returned goods"));
		Assert.That((string?)Sent(handler)["transactionType"], Is.EqualTo("REFUND"));
	}

	[Test]
	public async Task Settle_accepts_both_documented_signatures()
	{
		var shortAnswer = "{\"merchantAccount\":\"test_merchant\",\"orderReference\":\"order-1\"," +
			"\"transactionStatus\":\"Refunded\",\"reasonCode\":1100,\"merchantSignature\":\"2278b360ff184e0596842470c7b277f1\"}";

		foreach (var answer in new[] { shortAnswer, ApprovedPayment() })
		{
			var (client, handler) = Create(answer);

			var response = await client.Payments.SettleAsync("order-1", 100m);

			Assert.That(response.IsSuccess, Is.True, response.Error?.Message);
			Assert.That((string?)Sent(handler)["transactionType"], Is.EqualTo("SETTLE"));
		}
	}

	[Test]
	public async Task Transaction_list_reads_items_and_keeps_unlisted_fields()
	{
		var (client, handler) = Create("{\"reasonCode\":1100,\"transactionList\":[{\"orderReference\":\"order-1\"," +
			"\"amount\":1.5,\"createdDate\":\"1415379863\",\"regularCreated\":true}]}");

		var response = await client.Payments.ListAsync(DateTimeOffset.FromUnixTimeSeconds(100), DateTimeOffset.FromUnixTimeSeconds(200), 2);

		var item = response.Value!.TransactionList.Single();
		Assert.That(item.Amount, Is.EqualTo(1.5m));
		Assert.That(item.CreatedDate, Is.EqualTo(DateTimeOffset.FromUnixTimeSeconds(1415379863)));
		Assert.That((bool)item.AdditionalData["regularCreated"], Is.True);
		Assert.That((int?)Sent(handler)["dateBegin"], Is.EqualTo(100));
		Assert.That((int?)Sent(handler)["apiVersion"], Is.EqualTo(2));
	}

	[Test]
	public async Task Currency_rates_are_read_by_code()
	{
		var (client, handler) = Create("{\"reasonCode\":1100,\"ratesDate\":1415379863,\"rates\":{\"USD\":41.25,\"EUR\":45}}");

		var response = await client.Payments.GetCurrencyRatesAsync(DateTimeOffset.FromUnixTimeSeconds(1415379863));

		Assert.That(response.Value!.Rates["USD"], Is.EqualTo(41.25m));
		Assert.That(Sent(handler).ContainsKey("currency"), Is.False);
	}

	[TestCase("<html>Bad gateway</html>", HttpStatusCode.BadGateway, "<html>Bad gateway</html>")]
	[TestCase("", HttpStatusCode.ServiceUnavailable, "ServiceUnavailable")]
	public async Task Answer_that_is_not_json_is_an_error(string text, HttpStatusCode status, string message)
	{
		var (client, _) = Create(text, status);

		var response = await client.Payments.GetStatusAsync("order-1");

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.StatusCode, Is.EqualTo(status));
		Assert.That(response.Error!.Message, Is.EqualTo(message));
		Assert.That(response.Value, Is.Null);
	}
}

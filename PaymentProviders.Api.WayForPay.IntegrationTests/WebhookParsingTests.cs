using System.Security.Cryptography;
using System.Text;
using PaymentProviders.Api.WayForPay.Webhooks;

namespace PaymentProviders.Api.WayForPay.IntegrationTests;

/// <summary>
/// Notifications built here and signed with the secret key of the test merchant, so signature verification, parsing and
/// the answer to WayForPay are checked offline in the shape WayForPay posts them. Real deliveries are covered by
/// <see cref="WebhookDeliveryTests"/>, which needs a webhook inbox.
/// </summary>
public class WebhookParsingTests : TestsBase
{
	private WayForPayNotifications _notifications = null!;

	[SetUp]
	public void CreateNotifications()
	{
		_ = Api;
		_notifications = new WayForPayNotifications(WayForPayTestConfig.MerchantAccount!, WayForPayTestConfig.SecretKey!);
	}

	[Test]
	public void ApprovedNotification_IsVerifiedAndRead()
	{
		var body = Notification("order-1", "Approved", 1100, "Ok");

		Assert.That(_notifications.Verify(body), Is.True);
		var payment = WayForPayNotifications.Parse(body);
		Assert.That(payment.OrderReference, Is.EqualTo("order-1"));
		Assert.That(payment.TransactionStatus, Is.EqualTo(WayForPayTransactionStatuses.Approved));
		Assert.That(payment.Amount, Is.EqualTo(1.00m));
		Assert.That(payment.ReasonCode, Is.EqualTo(1100));
	}

	[TestCase("Declined", 1122, "Gate Declined")]
	[TestCase("Refunded", 1100, "Ok")]
	[TestCase("Expired", 1103, "Expired")]
	public void NotificationOfOtherStatus_IsVerifiedAndRead(string status, int code, string reason)
	{
		var body = Notification("order-2", status, code, reason);

		Assert.That(_notifications.Verify(body), Is.True);
		Assert.That(WayForPayNotifications.Parse(body).TransactionStatus, Is.EqualTo(status));
	}

	[Test]
	public void ChangedNotification_IsRejected()
	{
		var body = Notification("order-3", "Approved", 1100, "Ok");

		Assert.That(_notifications.Verify(body.Replace("\"amount\":1.00", "\"amount\":0.01")), Is.False);
		Assert.That(_notifications.Verify(body.Replace("Approved", "Declined")), Is.False);
	}

	[Test]
	public void NotificationOfOtherMerchant_IsRejected() =>
		Assert.That(new WayForPayNotifications("other_merchant", WayForPayTestConfig.SecretKey!).Verify(Notification("order-4", "Approved", 1100, "Ok")), Is.False);

	[Test]
	public void NotificationWithoutSignature_IsRejected() =>
		Assert.That(_notifications.Verify($"{{\"merchantAccount\":\"{WayForPayTestConfig.MerchantAccount}\",\"orderReference\":\"order-5\"}}"), Is.False);

	[Test]
	public void AnswerToWayForPay_IsSigned()
	{
		var time = DateTimeOffset.UtcNow;
		var answer = _notifications.Accept("order-6", time);

		Assert.That(answer, Does.Contain("\"status\":\"accept\"").And.Contain("\"orderReference\":\"order-6\""));
		Assert.That(answer, Does.Contain($"\"signature\":\"{Sign("order-6", "accept", time.ToUnixTimeSeconds().ToString())}\""));
	}

	private static string Notification(string reference, string status, int code, string reason)
	{
		var account = WayForPayTestConfig.MerchantAccount!;
		var signature = Sign(account, reference, "1.00", "UAH", "123456", "41****1111", status, code.ToString());
		return $"{{\"merchantAccount\":\"{account}\",\"orderReference\":\"{reference}\",\"merchantSignature\":\"{signature}\"," +
			$"\"amount\":1.00,\"currency\":\"UAH\",\"authCode\":\"123456\",\"email\":\"jane.doe@example.com\",\"phone\":\"380501234567\"," +
			$"\"createdDate\":1415379863,\"processingDate\":1415379880,\"cardPan\":\"41****1111\",\"cardType\":\"Visa\"," +
			$"\"issuerBankCountry\":\"Ukraine\",\"issuerBankName\":\"Bank\",\"recToken\":\"\",\"transactionStatus\":\"{status}\"," +
			$"\"reason\":\"{reason}\",\"reasonCode\":{code},\"fee\":0.02,\"paymentSystem\":\"card\"}}";
	}

	private static string Sign(params string[] values)
	{
		using var hmac = new HMACMD5(Encoding.UTF8.GetBytes(WayForPayTestConfig.SecretKey!));
		return Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(string.Join(";", values)))).ToLowerInvariant();
	}
}

using PaymentProviders.Api.WayForPay.Webhooks;

namespace PaymentProviders.Api.WayForPay.IntegrationTests;

/// <summary>
/// Real notifications WayForPay posts for what the tests do. A test merchant cannot get a payment approved, so each test charges the declined test card with a <c>serviceUrl</c>
/// that points at a channel of the webhook inbox, see <see cref="WebhookInbox"/>, waits for the delivery and checks its
/// signature. Skipped when no inbox is configured.
/// </summary>
public class WebhookDeliveryTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(2);

	private WebhookInbox _inbox = null!;

	[SetUp]
	public async Task Connect()
	{
		if (!WebhookInbox.IsConfigured)
			Assert.Ignore("Set WEBHOOK_INBOX_URL and WEBHOOK_INBOX_TOKEN to receive real deliveries.");
		_ = Api;
		_inbox = await WebhookInbox.ConnectAsync("wayforpay");
	}

	[TearDown]
	public async Task Disconnect()
	{
		if (_inbox != null)
			await _inbox.DisposeAsync();
	}

	[Test]
	public async Task DeclinedCharge_SendsSignedNotification()
	{
		var reference = Unique("notify");
		var charge = await ChargeAsync(reference, _inbox.Url, DeclinedCard);
		Assert.That(charge.Value, Is.Not.Null, Describe(charge));

		var delivery = await _inbox.WaitForAsync(candidate => candidate.Text.Contains(reference, StringComparison.Ordinal),
			Delivery, $"the notification of {reference}");

		var notifications = new WayForPayNotifications(WayForPayTestConfig.MerchantAccount!, WayForPayTestConfig.SecretKey!);
		Assert.That(notifications.Verify(delivery.Text), Is.True, "The signature of the delivery does not match.");
		Assert.That(WayForPayNotifications.Parse(delivery.Text).OrderReference, Is.EqualTo(reference));
	}
}

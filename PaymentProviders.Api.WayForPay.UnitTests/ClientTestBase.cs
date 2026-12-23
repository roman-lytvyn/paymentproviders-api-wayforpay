using System.Net;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.WayForPay.Models;

namespace PaymentProviders.Api.WayForPay.UnitTests;

public abstract class ClientTestBase
{
	protected const string Account = "test_merchant";
	protected const string Secret = "test-secret-key";
	protected const string Password = "test-password";

	/// <summary>Signature of the answer about an approved payment of 100.00 UAH for order-1.</summary>
	protected const string PaymentAnswerSignature = "9d725f0213d65a995c8b18fd9b7febd1";

	protected static string ApprovedPayment(string signature = PaymentAnswerSignature) =>
		"{\"merchantAccount\":\"test_merchant\",\"orderReference\":\"order-1\",\"amount\":100.00,\"currency\":\"UAH\"," +
		"\"authCode\":\"541963\",\"cardPan\":\"41****1111\",\"transactionStatus\":\"Approved\",\"reasonCode\":1100," +
		"\"reason\":\"Ok\",\"createdDate\":1415379863,\"processingDate\":\"\",\"merchantSignature\":\"" + signature + "\"}";

	protected static (WayForPayApiClient Client, StubHandler Handler) Create(string json = "{\"reasonCode\":1100,\"reason\":\"Ok\"}",
		HttpStatusCode status = HttpStatusCode.OK)
	{
		var handler = new StubHandler(_ => StubHandler.Json(status, json));
		var settings = new WayForPayApiSettings { MerchantAccount = Account, SecretKey = Secret, MerchantPassword = Password };
		return (new WayForPayApiClient(settings, innerHandler: handler), handler);
	}

	protected static JObject Sent(StubHandler handler) => JObject.Parse(handler.Bodies.Single());

	protected static T Order<T>() where T : WayForPayOrderRequest, new() => new()
	{
		MerchantDomainName = "shop.example.com",
		OrderReference = "order-1",
		OrderDate = DateTimeOffset.FromUnixTimeSeconds(1415379863),
		Amount = 100.50m,
		Currency = "UAH",
		Products = { new WayForPayProduct("Mug", 90.0m), new WayForPayProduct("Стікер", 5.25m, 2) }
	};

	protected const string OrderSignature = "8b95e718b639154114df9de0b3ff8f49";
}

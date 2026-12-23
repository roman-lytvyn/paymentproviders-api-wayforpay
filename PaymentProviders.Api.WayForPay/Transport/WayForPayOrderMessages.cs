using System.Globalization;
using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Transport.Messages;

namespace PaymentProviders.Api.WayForPay.Transport;

/// <summary>Turns an order request into the message WayForPay receives and the values its signature covers.</summary>
internal static class WayForPayOrderMessages
{
	private const string DateFormat = "dd.MM.yyyy";

	public static ChargeMessage Charge(WayForPayChargeRequest request, out List<string> signed)
	{
		var message = Order(new ChargeMessage(), request, out signed);
		message.MerchantTransactionType = request.MerchantTransactionType;
		message.MerchantTransactionSecureType = request.MerchantTransactionSecureType;
		message.RecToken = request.RecToken;
		message.ServiceUrl = request.ServiceUrl;
		message.HoldTimeout = request.HoldTimeout;
		message.SocialUri = request.SocialUri;
		if (request.Card is { } card)
		{
			message.Card = card.Number;
			message.ExpMonth = card.ExpMonth;
			message.ExpYear = card.ExpYear;
			message.CardCvv = card.Cvv;
			message.CardHolder = card.Holder;
		}

		return message;
	}

	public static InvoiceMessage Invoice(WayForPayInvoiceRequest request, out List<string> signed)
	{
		var message = Order(new InvoiceMessage(), request, out signed);
		message.Language = request.Language;
		message.ServiceUrl = request.ServiceUrl;
		message.ReturnUrl = request.ReturnUrl;
		message.AlternativeAmount = request.AlternativeAmount;
		message.AlternativeCurrency = request.AlternativeCurrency;
		message.HoldTimeout = request.HoldTimeout;
		message.OrderTimeout = request.OrderTimeout;
		message.PaymentSystems = request.PaymentSystems.Count > 0 ? string.Join(";", request.PaymentSystems) : null;
		message.DefaultPaymentSystem = request.DefaultPaymentSystem;
		return message;
	}

	public static PurchaseMessage Purchase(WayForPayPurchaseRequest request, out List<string> signed)
	{
		var message = Order(new PurchaseMessage(), request, out signed);
		message.MerchantTransactionType = request.MerchantTransactionType;
		message.MerchantTransactionSecureType = request.MerchantTransactionSecureType;
		message.Language = request.Language;
		message.ReturnUrl = request.ReturnUrl;
		message.ServiceUrl = request.ServiceUrl;
		message.OrderNo = request.OrderNo;
		message.AlternativeAmount = request.AlternativeAmount;
		message.AlternativeCurrency = request.AlternativeCurrency;
		message.HoldTimeout = request.HoldTimeout;
		message.OrderLifetime = request.OrderLifetime;
		message.OrderTimeout = request.OrderTimeout;
		message.RecToken = request.RecToken;
		message.SocialUri = request.SocialUri;
		message.PaymentSystems = request.PaymentSystems.Count > 0 ? string.Join(";", request.PaymentSystems) : null;
		message.DefaultPaymentSystem = request.DefaultPaymentSystem;
		message.ApiVersion = request.ApiVersion;
		if (request.Regular is { } regular)
		{
			message.RegularMode = regular.Modes.Count > 0 ? string.Join(";", regular.Modes) : null;
			message.RegularBehavior = regular.Behavior;
			message.RegularAmount = regular.Amount;
			message.DateNext = regular.DateNext?.ToString(DateFormat, CultureInfo.InvariantCulture);
			message.DateEnd = regular.DateEnd?.ToString(DateFormat, CultureInfo.InvariantCulture);
			message.RegularCount = regular.Count;
			message.RegularOn = regular.On == null ? null : regular.On.Value ? 1 : 0;
		}

		return message;
	}

	public static string Date(DateTime value) => value.ToString(DateFormat, CultureInfo.InvariantCulture);

	/// <summary>
	/// The order, the products and the buyer, and the values of the order that the signature covers.
	/// </summary>
	private static T Order<T>(T message, WayForPayOrderRequest request, out List<string> signed) where T : OrderMessage
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));
		if (string.IsNullOrWhiteSpace(request.MerchantDomainName))
			throw new ArgumentException("MerchantDomainName is required.", nameof(request.MerchantDomainName));
		if (string.IsNullOrWhiteSpace(request.OrderReference))
			throw new ArgumentException("OrderReference is required.", nameof(request.OrderReference));
		if (request.Products.Count == 0)
			throw new ArgumentException("At least one product is required.", nameof(request.Products));

		var date = (request.OrderDate ?? DateTimeOffset.UtcNow).ToUnixTimeSeconds();
		message.MerchantDomainName = request.MerchantDomainName;
		message.OrderReference = request.OrderReference;
		message.OrderDate = date;
		message.Amount = request.Amount;
		message.Currency = request.Currency;
		message.ProductName = request.Products.Select(product => product.Name).ToList();
		message.ProductCount = request.Products.Select(product => product.Count).ToList();
		message.ProductPrice = request.Products.Select(product => product.Price).ToList();

		if (request.Client is { } client)
		{
			message.ClientAccountId = client.AccountId;
			message.ClientFirstName = client.FirstName;
			message.ClientLastName = client.LastName;
			message.ClientEmail = client.Email;
			message.ClientPhone = client.Phone;
			message.ClientCountry = client.Country;
			message.ClientAddress = client.Address;
			message.ClientCity = client.City;
			message.ClientState = client.State;
			message.ClientZipCode = client.ZipCode;
			message.ClientIpAddress = client.IpAddress;
		}

		signed = new List<string>
		{
			request.MerchantDomainName, request.OrderReference, date.ToString(CultureInfo.InvariantCulture),
			WayForPaySignature.Number(request.Amount), request.Currency
		};
		signed.AddRange(request.Products.Select(product => product.Name));
		signed.AddRange(request.Products.Select(product => product.Count.ToString(CultureInfo.InvariantCulture)));
		signed.AddRange(request.Products.Select(product => WayForPaySignature.Number(product.Price)));
		return message;
	}
}

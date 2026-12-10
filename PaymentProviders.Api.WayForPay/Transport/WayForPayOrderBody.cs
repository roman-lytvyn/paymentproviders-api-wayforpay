using Newtonsoft.Json.Linq;
using PaymentProviders.Api.WayForPay.Models;

namespace PaymentProviders.Api.WayForPay.Transport;

/// <summary>Turns an order request into the fields WayForPay receives and the values its signature covers.</summary>
internal static class WayForPayOrderBody
{
	/// <summary>
	/// The properties of the request, the order and the buyer as fields, and the values of the order that the signature
	/// covers.
	/// </summary>
	public static JObject Create(WayForPayOrderRequest request, out List<string> signed)
	{
		if (string.IsNullOrWhiteSpace(request.MerchantDomainName))
			throw new ArgumentException("MerchantDomainName is required.", nameof(request.MerchantDomainName));
		if (string.IsNullOrWhiteSpace(request.OrderReference))
			throw new ArgumentException("OrderReference is required.", nameof(request.OrderReference));
		if (request.Products.Count == 0)
			throw new ArgumentException("At least one product is required.", nameof(request.Products));

		var date = (request.OrderDate ?? DateTimeOffset.UtcNow).ToUnixTimeSeconds();
		var body = WayForPayTransport.Body(request);
		body["merchantDomainName"] = request.MerchantDomainName;
		body["orderReference"] = request.OrderReference;
		body["orderDate"] = date;
		body["amount"] = WayForPayJson.Amount(request.Amount);
		body["currency"] = request.Currency;
		body["productName"] = new JArray(request.Products.Select(product => product.Name));
		body["productCount"] = new JArray(request.Products.Select(product => product.Count));
		body["productPrice"] = new JArray(request.Products.Select(product => WayForPayJson.Amount(product.Price)));

		if (request.Client != null)
		{
			foreach (var field in WayForPayTransport.Body(request.Client))
				body["client" + char.ToUpperInvariant(field.Key[0]) + field.Key.Substring(1)] = field.Value;
		}

		signed = new List<string>
		{
			request.MerchantDomainName, request.OrderReference, date.ToString(), WayForPaySignature.Number(request.Amount), request.Currency
		};
		signed.AddRange(request.Products.Select(product => product.Name));
		signed.AddRange(request.Products.Select(product => product.Count.ToString()));
		signed.AddRange(request.Products.Select(product => WayForPaySignature.Number(product.Price)));
		return body;
	}
}

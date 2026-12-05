using System.Globalization;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Transport;

namespace PaymentProviders.Api.WayForPay.Services;

/// <summary>Stores and partners of the account.</summary>
public sealed class AccountsService
{
	private readonly WayForPayTransport _transport;

	internal AccountsService(WayForPayTransport transport) => _transport = transport;

	/// <summary>Registers a store. The answer holds its secret key.</summary>
	public Task<WayForPayResponse<WayForPayStore>> AddStoreAsync(WayForPayStoreRequest request, CancellationToken cancellationToken = default)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));

		return SendAsync<WayForPayStore>("addMerchant.php", WayForPayTransport.Body(request),
			new[] { request.Site ?? "", request.Phone ?? "", request.Email ?? "" }, cancellationToken);
	}

	/// <summary>Registers a partner.</summary>
	public Task<WayForPayResponse<WayForPayStore>> AddPartnerAsync(WayForPayPartnerRequest request, CancellationToken cancellationToken = default)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));

		return SendAsync<WayForPayStore>("addPartner.php", WayForPayTransport.Body(request),
			new[] { request.PartnerCode, request.Phone ?? "", request.Email ?? "" }, cancellationToken);
	}

	/// <summary>Changes a partner.</summary>
	public Task<WayForPayResponse<WayForPayStore>> UpdatePartnerAsync(WayForPayPartnerRequest request, CancellationToken cancellationToken = default)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));

		return SendAsync<WayForPayStore>("updatePartner.php", WayForPayTransport.Body(request), new[] { request.PartnerCode },
			cancellationToken);
	}

	/// <summary>A partner by its code.</summary>
	public Task<WayForPayResponse<WayForPayStore>> GetPartnerAsync(string partnerCode, CancellationToken cancellationToken = default) =>
		SendAsync<WayForPayStore>("partnerInfo.php", new JObject { ["partnerCode"] = partnerCode }, new[] { partnerCode }, cancellationToken);

	/// <summary>The balance of the store, now or on a date.</summary>
	public Task<WayForPayResponse<WayForPayBalance>> GetBalanceAsync(DateTime? date = null, CancellationToken cancellationToken = default)
	{
		var body = new JObject();
		if (date != null)
			body["toDate"] = date.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

		return SendAsync<WayForPayBalance>("merchantBalance.php", body, Array.Empty<string>(), cancellationToken);
	}

	private Task<WayForPayResponse<T>> SendAsync<T>(string page, JObject body, string[] signed, CancellationToken cancellationToken)
		where T : class
	{
		body["merchantAccount"] = _transport.Settings.MerchantAccount;
		body["merchantSignature"] = _transport.Sign(signed);
		return _transport.SendAsync<T>(WayForPayTransport.ManagementUrl + page, body, WayForPayTransport.IsOk, cancellationToken);
	}
}

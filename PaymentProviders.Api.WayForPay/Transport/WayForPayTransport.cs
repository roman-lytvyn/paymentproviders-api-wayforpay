using System.Net;
using PaymentProviders.Api.WayForPay.Models;
using PaymentProviders.Api.WayForPay.Transport.Messages;
using Refit;

namespace PaymentProviders.Api.WayForPay.Transport;

internal sealed partial class WayForPayTransport
{
	public const string ApiClient = "api";
	public const string PageClient = "page";
	public const string ApiAddress = "https://api.wayforpay.com";
	public const string PageAddress = "https://secure.wayforpay.com";
	public const string PaymentPageUrl = PageAddress + "/pay";
	public const string VerificationPageUrl = PageAddress + "/verify";

	/// <summary>The fields signed in the answer about a payment.</summary>
	public static readonly string[] PaymentSignatureFields =
		{ "merchantAccount", "orderReference", "amount", "currency", "authCode", "cardPan", "transactionStatus", "reasonCode" };

	/// <summary>The fields signed in the answer about a change of a payment.</summary>
	public static readonly string[] StatusSignatureFields = { "merchantAccount", "orderReference", "transactionStatus", "reasonCode" };

	/// <summary>Statuses that say money was taken, held or returned.</summary>
	private static readonly string[] SignedStatuses = { "Approved", "WaitingAuthComplete", "Refunded", "Voided" };

	public WayForPayTransport(WayForPayApiSettings settings, Func<string, HttpClient> client)
	{
		Settings = settings;
		CreateApis(client, new RefitSettings { ContentSerializer = new NewtonsoftJsonContentSerializer(WayForPayJson.Settings) });
	}

	public WayForPayApiSettings Settings { get; }

	/// <summary>The signature of the merchant account followed by <paramref name="values"/>.</summary>
	public string Sign(IEnumerable<string> values) =>
		WayForPaySignature.Sign(Settings.SecretKey, new[] { Settings.MerchantAccount }.Concat(values));

	/// <summary>Fills the fields every signed request of the server API carries. <paramref name="signed"/> follows the merchant account in the signature.</summary>
	public T Message<T>(T message, string? transactionType, IEnumerable<string> signed, int apiVersion = 1) where T : WayForPayMessage
	{
		message.TransactionType = transactionType;
		message.MerchantAccount = Settings.MerchantAccount;
		message.ApiVersion = apiVersion;
		message.MerchantSignature = Sign(signed);
		return message;
	}

	/// <summary>Fills the account and the signature of a request to the management API.</summary>
	public T Management<T>(T message, IEnumerable<string> signed) where T : ManagementMessage
	{
		message.MerchantAccount = Settings.MerchantAccount;
		message.MerchantSignature = Sign(signed);
		return message;
	}

	/// <summary>Reads the answer of a call.</summary>
	/// <param name="call">The call.</param>
	/// <param name="succeeded">Tells whether the answer reports success.</param>
	/// <param name="signatures">
	/// The lists of fields the <c>merchantSignature</c> of the answer may cover; none when the answer is not checked.
	/// </param>
	public async Task<WayForPayResponse<T>> SendAsync<T>(Task<ApiResponse<T>> call, Func<T, bool> succeeded, params string[][] signatures)
		where T : WayForPayResult
	{
		using var response = await call.ConfigureAwait(false);

		var result = new WayForPayResponse<T> { StatusCode = response.StatusCode };
		var value = response.Content;
		if (response.Error != null)
		{
			var text = response.Error.Content;
			value ??= WayForPayJson.Parse<T>(text);
			if (response.IsSuccessStatusCode)
			{
				result.Value = value;
				result.Error = new WayForPayError
				{
					Code = value?.ReasonCode,
					Message = response.Error.InnerException?.Message ?? response.Error.Message
				};
				return result;
			}

			if (value == null)
			{
				result.Error = new WayForPayError { Message = string.IsNullOrWhiteSpace(text) ? response.StatusCode.ToString() : text };
				return result;
			}
		}

		result.Value = value;
		if (value == null)
		{
			result.Error = new WayForPayError { Message = response.StatusCode.ToString() };
			return result;
		}

		if (signatures.Length > 0 && !IsSignatureAccepted(value, signatures))
			result.Error = new WayForPayError { Message = "The signature of the answer is wrong or missing.", InvalidSignature = true };
		else if (!response.IsSuccessStatusCode || !succeeded(value))
			result.Error = new WayForPayError { Code = value.ReasonCode, Message = value.Reason ?? response.StatusCode.ToString() };

		return result;
	}

	/// <summary>A signature that is present has to match; an answer that reports money moved or held has to carry one.</summary>
	private bool IsSignatureAccepted(WayForPayResult answer, string[][] signatures)
	{
		if (answer is not ISignedAnswer signed)
			return true;

		if (string.IsNullOrEmpty(signed.Signature))
			return !SignedStatuses.Contains(signed.Value("transactionStatus"));

		return signatures.Any(fields => WayForPaySignature.Matches(Settings.SecretKey, signed, fields));
	}

	/// <summary>The operation was done.</summary>
	public static bool IsOk(WayForPayResult answer) => answer.ReasonCode == WayForPayReasonCodes.Ok;

	/// <summary>The operation on a regular payment was done.</summary>
	public static bool IsRegularOk(WayForPayResult answer) => answer.ReasonCode == WayForPayReasonCodes.RegularOk;

	/// <summary>The payment was not refused: it is done, waits for the cardholder or is still processed.</summary>
	public static bool IsAccepted(WayForPayResult answer) => answer.ReasonCode is
		WayForPayReasonCodes.Ok or WayForPayReasonCodes.RegularOk or WayForPayReasonCodes.Wait3DsData or
		WayForPayReasonCodes.TransactionInProcessing or WayForPayReasonCodes.TransactionDelayed or
		WayForPayReasonCodes.TransactionPending or WayForPayReasonCodes.RefundInProcessing or
		WayForPayReasonCodes.AwaitingDelivery or WayForPayReasonCodes.AwaitingCreditDecision;
}

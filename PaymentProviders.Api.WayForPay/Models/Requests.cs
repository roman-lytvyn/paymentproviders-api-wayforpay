using Newtonsoft.Json;

namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>A page that checks a card and returns its token.</summary>
public class WayForPayVerificationRequest
{
	/// <summary>Domain of your shop.</summary>
	public string MerchantDomainName { get; set; } = null!;

	public string OrderReference { get; set; } = null!;

	public decimal Amount { get; set; }

	public string Currency { get; set; } = "UAH";

	/// <summary>Where the buyer returns afterwards.</summary>
	public string? ReturnUrl { get; set; }

	/// <summary>Address that receives the notification.</summary>
	public string? ServiceUrl { get; set; }

	/// <summary>Further fields, such as <c>clientEmail</c>.</summary>
	[JsonIgnore]
	public Dictionary<string, string> AdditionalFields { get; set; } = new();
}

/// <summary>A transfer to a card. Give the card number or the card token of the recipient, not both.</summary>
public class WayForPayCardPayoutRequest
{
	public string OrderReference { get; set; } = null!;

	public decimal Amount { get; set; }

	public string Currency { get; set; } = "UAH";

	/// <summary>Card number of the recipient.</summary>
	public string? CardBeneficiary { get; set; }

	/// <summary>Token of the recipient's card.</summary>
	public string? Rec2Token { get; set; }

	public string? RecipientFirstName { get; set; }

	public string? RecipientLastName { get; set; }

	public string? RecipientPhone { get; set; }

	public string? RecipientEmail { get; set; }

	/// <summary>Address that receives the notification.</summary>
	public string? ServiceUrl { get; set; }
}

/// <summary>A transfer to a bank account.</summary>
public class WayForPayAccountPayoutRequest
{
	public string OrderReference { get; set; } = null!;

	public decimal Amount { get; set; }

	public string Currency { get; set; } = "UAH";

	public string Iban { get; set; } = null!;

	/// <summary>Registration number of the recipient.</summary>
	public string Okpo { get; set; } = null!;

	public string AccountName { get; set; } = null!;

	/// <summary>Purpose of the transfer.</summary>
	public string? Description { get; set; }

	public string? RecipientLastName { get; set; }

	public string? RecipientPhone { get; set; }

	public string? RecipientEmail { get; set; }

	/// <summary>Address that receives the notification.</summary>
	public string? ServiceUrl { get; set; }
}

/// <summary>New terms of a regular payment. All of them are required.</summary>
public class WayForPayRegularChangeRequest
{
	public string OrderReference { get; set; } = null!;

	/// <summary>See <see cref="WayForPayRegularModes"/>.</summary>
	public string RegularMode { get; set; } = null!;

	public decimal Amount { get; set; }

	public string Currency { get; set; } = "UAH";

	[JsonIgnore]
	public DateTime DateBegin { get; set; }

	[JsonIgnore]
	public DateTime DateEnd { get; set; }
}

/// <summary>Contacts of a store or partner and where its money goes.</summary>
public abstract class WayForPayStoreDetails
{
	public string? Site { get; set; }

	public string? Phone { get; set; }

	public string? Email { get; set; }

	public string? Description { get; set; }

	public string? CompensationCardNumber { get; set; }

	public string? CompensationCardExpYear { get; set; }

	public string? CompensationCardExpMonth { get; set; }

	public string? CompensationCardCvv { get; set; }

	public string? CompensationCardHolder { get; set; }

	public string? CompensationCardToken { get; set; }

	public string? CompensationAccount { get; set; }

	public string? CompensationAccountMfo { get; set; }

	public string? CompensationAccountOkpo { get; set; }

	public string? CompensationAccountName { get; set; }
}

/// <summary>A new store.</summary>
public class WayForPayStoreRequest : WayForPayStoreDetails
{
}

/// <summary>A new partner, or changes to one.</summary>
public class WayForPayPartnerRequest : WayForPayStoreDetails
{
	public string PartnerCode { get; set; } = null!;

	public string? CompensationAccountIban { get; set; }
}

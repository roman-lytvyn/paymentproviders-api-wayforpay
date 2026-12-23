namespace PaymentProviders.Api.WayForPay.Transport;

/// <summary>An answer or notification that carries a <c>merchantSignature</c> over some of its fields.</summary>
internal interface ISignedAnswer
{
	string? Signature { get; }

	/// <summary>The text of a field as it is signed; empty when the field is missing.</summary>
	string Value(string field);
}

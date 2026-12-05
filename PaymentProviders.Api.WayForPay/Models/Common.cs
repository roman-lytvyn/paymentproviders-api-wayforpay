namespace PaymentProviders.Api.WayForPay.Models;

/// <summary>One line of an order.</summary>
public class WayForPayProduct
{
	public WayForPayProduct()
	{
	}

	public WayForPayProduct(string name, decimal price, int count = 1)
	{
		Name = name;
		Price = price;
		Count = count;
	}

	public string Name { get; set; } = null!;

	/// <summary>Price of one item.</summary>
	public decimal Price { get; set; }

	public int Count { get; set; } = 1;
}

/// <summary>The buyer.</summary>
public class WayForPayClientInfo
{
	/// <summary>Identifier of the buyer in your shop.</summary>
	public string? AccountId { get; set; }

	public string? FirstName { get; set; }

	public string? LastName { get; set; }

	public string? Email { get; set; }

	public string? Phone { get; set; }

	/// <summary>Country as ISO 3166-1 alpha-3, for example <c>UKR</c>.</summary>
	public string? Country { get; set; }

	public string? Address { get; set; }

	public string? City { get; set; }

	public string? State { get; set; }

	public string? ZipCode { get; set; }

	public string? IpAddress { get; set; }
}

/// <summary>A card. Handling card numbers puts you in the scope of PCI DSS.</summary>
public class WayForPayCard
{
	/// <summary>The card number.</summary>
	public string Number { get; set; } = null!;

	/// <summary>Month of expiry, <c>MM</c>.</summary>
	public string ExpMonth { get; set; } = null!;

	/// <summary>Year of expiry.</summary>
	public string ExpYear { get; set; } = null!;

	public string Cvv { get; set; } = null!;

	public string Holder { get; set; } = null!;
}

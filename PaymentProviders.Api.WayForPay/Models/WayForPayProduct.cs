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

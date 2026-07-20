using Microsoft.eShopWeb.ApplicationCore.Entities.BasketAggregate;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.ApplicationCore.Entities.BasketTests;

public class BasketSetNewBuyerId
{
    private readonly string _initialBuyerId = "Initial buyerId";
    private readonly string _newBuyerId = "New buyerId";

    [Fact]
    public void UpdatesBuyerIdAfterSetNewBuyerId()
    {
        var basket = new Basket(_initialBuyerId);

        basket.SetNewBuyerId(_newBuyerId);

        Assert.Equal(_newBuyerId, basket.BuyerId);
    }
}

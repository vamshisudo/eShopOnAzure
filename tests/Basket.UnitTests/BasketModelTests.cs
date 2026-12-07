using System.ComponentModel.DataAnnotations;
using eShop.Basket.API.Model;

namespace eShop.Basket.UnitTests;

[TestClass]
public class BasketModelTests
{
    [TestMethod]
    public void CustomerBasketInitializesItemsAndBuyerId()
    {
        var basket = new CustomerBasket("buyer-1");

        Assert.AreEqual("buyer-1", basket.BuyerId);
        Assert.IsNotNull(basket.Items);
        Assert.AreEqual(0, basket.Items.Count);
    }

    [TestMethod]
    public void BasketItemValidationRejectsNonPositiveQuantity()
    {
        var item = new BasketItem { Quantity = 0 };

        var results = item.Validate(new ValidationContext(item)).ToList();

        Assert.AreEqual(1, results.Count);
        Assert.AreEqual("Invalid number of units", results[0].ErrorMessage);
        CollectionAssert.Contains(results[0].MemberNames.ToList(), nameof(BasketItem.Quantity));
    }

    [TestMethod]
    public void BasketItemValidationAcceptsPositiveQuantity()
    {
        var item = new BasketItem { Quantity = 1 };

        var results = item.Validate(new ValidationContext(item)).ToList();

        Assert.AreEqual(0, results.Count);
    }
}

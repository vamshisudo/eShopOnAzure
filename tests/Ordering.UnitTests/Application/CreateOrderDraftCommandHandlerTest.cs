using eShop.Ordering.API.Application.Commands;
using eShop.Ordering.API.Application.Models;

namespace eShop.Ordering.UnitTests.Application;

[TestClass]
public class CreateOrderDraftCommandHandlerTest
{
    [TestMethod]
    public async Task HandleMapsBasketItemsAndCalculatesTheDraftTotal()
    {
        var command = new CreateOrderDraftCommand(
            "buyer-1",
            [
                new BasketItem
                {
                    ProductId = 7,
                    ProductName = "Cup",
                    UnitPrice = 12.5m,
                    Quantity = 2,
                    PictureUrl = "cup.png"
                }
            ]);

        var result = await new CreateOrderDraftCommandHandler().Handle(command, CancellationToken.None);

        Assert.AreEqual(25m, result.Total);
        var item = result.OrderItems.Single();
        Assert.AreEqual(7, item.ProductId);
        Assert.AreEqual("Cup", item.ProductName);
        Assert.AreEqual(2, item.Units);
        Assert.AreEqual("cup.png", item.PictureUrl);
    }
}

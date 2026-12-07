using eShop.Catalog.API.Infrastructure.Exceptions;
using eShop.Catalog.API.Model;

namespace eShop.Catalog.FunctionalTests;

public sealed class CatalogItemTests
{
    [Fact]
    public void RemoveStockRejectsAnItemWithNoStock()
    {
        var item = new CatalogItem { Name = "Item", AvailableStock = 0 };

        Assert.Throws<CatalogDomainException>(() => item.RemoveStock(1));
    }

    [Fact]
    public void RemoveStockRequiresAPositiveQuantity()
    {
        var item = new CatalogItem { Name = "Item", AvailableStock = 5 };

        Assert.Throws<CatalogDomainException>(() => item.RemoveStock(0));
    }

    [Fact]
    public void RemoveStockReturnsOnlyTheRemainingStockWhenDemandIsHigher()
    {
        var item = new CatalogItem { AvailableStock = 3 };

        var removed = item.RemoveStock(5);

        Assert.Equal(3, removed);
        Assert.Equal(0, item.AvailableStock);
    }

    [Fact]
    public void RemoveStockRemovesTheRequestedQuantityWhenAvailable()
    {
        var item = new CatalogItem { AvailableStock = 5 };

        var removed = item.RemoveStock(2);

        Assert.Equal(2, removed);
        Assert.Equal(3, item.AvailableStock);
    }

    [Fact]
    public void AddStockCapsInventoryAtTheMaximumThreshold()
    {
        var item = new CatalogItem
        {
            AvailableStock = 8,
            MaxStockThreshold = 10,
            OnReorder = true
        };

        var added = item.AddStock(5);

        Assert.Equal(2, added);
        Assert.Equal(10, item.AvailableStock);
        Assert.False(item.OnReorder);
    }

    [Fact]
    public void AddStockAddsRequestedQuantityBelowTheMaximum()
    {
        var item = new CatalogItem
        {
            AvailableStock = 3,
            MaxStockThreshold = 10,
            OnReorder = true
        };

        var added = item.AddStock(2);

        Assert.Equal(2, added);
        Assert.Equal(5, item.AvailableStock);
        Assert.False(item.OnReorder);
    }
}

using eShop.Catalog.API;
using eShop.Catalog.API.IntegrationEvents;
using eShop.Catalog.API.Infrastructure;
using eShop.Catalog.API.Model;
using eShop.Catalog.API.Services;
using eShop.EventBus.Events;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace eShop.Catalog.FunctionalTests;

public sealed class CatalogApiUnitTests : IDisposable
{
    private readonly CatalogContext _context;
    private readonly ICatalogAI _catalogAI = Substitute.For<ICatalogAI>();
    private readonly ICatalogIntegrationEventService _eventService = Substitute.For<ICatalogIntegrationEventService>();

    public CatalogApiUnitTests()
    {
        var options = new DbContextOptionsBuilder<CatalogContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _context = new InMemoryCatalogContext(options);
        _context.CatalogBrands.AddRange(
            new CatalogBrand { Id = 1, Brand = "Brand One" },
            new CatalogBrand { Id = 2, Brand = "Brand Two" });
        _context.CatalogTypes.AddRange(
            new CatalogType { Id = 1, Type = "Type One" },
            new CatalogType { Id = 2, Type = "Type Two" });
        _context.CatalogItems.AddRange(
            CreateItem(1, "Alpine Boots", 1, 1, 12m),
            CreateItem(2, "Alpine Jacket", 2, 1, 24m),
            CreateItem(3, "Trail Shoes", 1, 2, 36m));
        _context.SaveChanges();
    }

    [Fact]
    public async Task GetAllItemsPaginatesAndOrdersItems()
    {
        var result = await CatalogApi.GetAllItems(
            new PaginationRequest(PageSize: 1, PageIndex: 1),
            CreateServices());

        var items = Assert.IsType<Ok<PaginatedItems<CatalogItem>>>(result.Result).Value;
        Assert.Equal(3, items.Count);
        Assert.Equal("Alpine Jacket", items.Data.Single().Name);
    }

    [Fact]
    public async Task GetItemsByIdsReturnsOnlyMatchingItems()
    {
        var result = await CatalogApi.GetItemsByIds(CreateServices(), [1, 3]);

        Assert.Equal(new[] { 1, 3 }, result.Value.Select(item => item.Id).OrderBy(id => id));
    }

    [Fact]
    public async Task GetItemByIdRejectsInvalidIdsAndReturnsNotFoundForMissingItems()
    {
        var services = CreateServices();

        var invalid = await CatalogApi.GetItemById(services, 0);
        var missing = await CatalogApi.GetItemById(services, 99);

        Assert.IsType<BadRequest<string>>(invalid.Result);
        Assert.IsType<NotFound>(missing.Result);
    }

    [Fact]
    public async Task GetItemByIdReturnsTheItemWithItsBrand()
    {
        var result = await CatalogApi.GetItemById(CreateServices(), 1);

        var item = Assert.IsType<Ok<CatalogItem>>(result.Result).Value;
        Assert.Equal("Brand One", item.CatalogBrand.Brand);
    }

    [Fact]
    public async Task GetItemsByNameFiltersAndPaginates()
    {
        var result = await CatalogApi.GetItemsByName(
            new PaginationRequest(PageSize: 1, PageIndex: 1),
            CreateServices(),
            "Alpine");

        Assert.Equal(2, result.Value.Count);
        Assert.Equal("Alpine Jacket", result.Value.Data.Single().Name);
    }

    [Fact]
    public async Task GetItemsBySemanticRelevanceFallsBackToNameSearchWhenAiIsDisabled()
    {
        var result = await CatalogApi.GetItemsBySemanticRelevance(
            new PaginationRequest(),
            CreateServices(),
            "Trail");

        var items = Assert.IsType<Ok<PaginatedItems<CatalogItem>>>(result.Result).Value;
        Assert.Equal("Trail Shoes", items.Data.Single().Name);
    }

    [Fact]
    public async Task GetItemsByBrandAndTypeFiltersByBothIds()
    {
        var result = await CatalogApi.GetItemsByBrandAndTypeId(
            new PaginationRequest(),
            CreateServices(),
            typeId: 1,
            brandId: 2);

        Assert.Equal(1, result.Value.Count);
        Assert.Equal(2, result.Value.Data.Single().Id);
    }

    [Fact]
    public async Task GetItemsByBrandAndTypeAllowsAnyBrand()
    {
        var result = await CatalogApi.GetItemsByBrandAndTypeId(
            new PaginationRequest(),
            CreateServices(),
            typeId: 1,
            brandId: null);

        Assert.Equal(2, result.Value.Count);
    }

    [Fact]
    public async Task GetItemsByBrandIdAllowsAnyBrand()
    {
        var result = await CatalogApi.GetItemsByBrandId(
            new PaginationRequest(),
            CreateServices(),
            brandId: null);

        Assert.Equal(3, result.Value.Count);
    }

    [Fact]
    public async Task CreateItemPersistsTheCatalogFields()
    {
        var item = CreateItem(4, "New Product", 1, 1, 48m);

        var result = await CatalogApi.CreateItem(CreateServices(), item);

        Assert.Equal("/api/catalog/items/4", result.Location);
        var saved = await _context.CatalogItems.FindAsync(4);
        Assert.NotNull(saved);
        Assert.Equal("New Product", saved.Name);
    }

    [Fact]
    public async Task UpdateItemReturnsNotFoundForUnknownId()
    {
        var result = await CatalogApi.UpdateItem(
            CreateServices(),
            CreateItem(99, "Missing Product", 1, 1, 10m));

        Assert.IsType<NotFound<string>>(result.Result);
    }

    [Fact]
    public async Task UpdateItemSavesChangesWithoutPublishingWhenPriceIsUnchanged()
    {
        var item = CreateItem(1, "Updated Boots", 1, 1, 12m);

        var result = await CatalogApi.UpdateItem(CreateServices(), item);

        Assert.IsType<Created>(result.Result);
        Assert.Equal("Updated Boots", (await _context.CatalogItems.FindAsync(1)).Name);
        await _eventService.DidNotReceive().PublishThroughEventBusAsync(Arg.Any<IntegrationEvent>());
    }

    [Fact]
    public async Task UpdateItemPublishesPriceChanges()
    {
        var item = CreateItem(1, "Alpine Boots", 1, 1, 15m);

        var result = await CatalogApi.UpdateItem(CreateServices(), item);

        Assert.IsType<Created>(result.Result);
        await _eventService.Received(1).SaveEventAndCatalogContextChangesAsync(Arg.Any<IntegrationEvent>());
        await _eventService.Received(1).PublishThroughEventBusAsync(Arg.Any<IntegrationEvent>());
    }

    [Fact]
    public async Task DeleteItemReturnsNotFoundForUnknownId()
    {
        var result = await CatalogApi.DeleteItemById(CreateServices(), 99);

        Assert.IsType<NotFound>(result.Result);
    }

    [Fact]
    public async Task DeleteItemRemovesAnExistingItem()
    {
        var result = await CatalogApi.DeleteItemById(CreateServices(), 1);

        Assert.IsType<NoContent>(result.Result);
        Assert.Null(await _context.CatalogItems.FindAsync(1));
    }

    public void Dispose() => _context.Dispose();

    private CatalogServices CreateServices() => new(
        _context,
        _catalogAI,
        Options.Create(new CatalogOptions()),
        NullLogger<CatalogServices>.Instance,
        _eventService);

    private static CatalogItem CreateItem(int id, string name, int brandId, int typeId, decimal price) => new()
    {
        Id = id,
        Name = name,
        CatalogBrandId = brandId,
        CatalogTypeId = typeId,
        Price = price,
        AvailableStock = 10,
        RestockThreshold = 2,
        MaxStockThreshold = 20
    };

    private sealed class InMemoryCatalogContext(DbContextOptions<CatalogContext> options)
        : CatalogContext(options, new ConfigurationBuilder().Build())
    {
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<CatalogItem>().Ignore(item => item.Embedding);
        }
    }
}

using eShop.Ordering.Infrastructure;
using eShop.Ordering.Infrastructure.Repositories;
using eShop.Ordering.UnitTests.Domain;
using Microsoft.EntityFrameworkCore;

namespace eShop.Ordering.UnitTests.Infrastructure;

[TestClass]
public class OrderingInfrastructureTests
{
    [TestMethod]
    public async Task BuyerRepositoryAddsAndFindsBuyersByIdentityAndId()
    {
        await using var context = CreateContext();
        var repository = new BuyerRepository(context);
        var buyer = new Buyer("identity", "Buyer");

        Assert.AreSame(buyer, repository.Add(buyer));
        await context.SaveChangesAsync();

        Assert.AreSame(buyer, repository.Add(buyer));
        Assert.AreEqual(buyer, await repository.FindAsync("identity"));
        Assert.AreEqual(buyer, await repository.FindByIdAsync(buyer.Id));
    }

    [TestMethod]
    public async Task BuyerRepositoryUpdateMarksTheBuyerModified()
    {
        await using var context = CreateContext();
        var repository = new BuyerRepository(context);
        var buyer = new Buyer("identity", "Buyer");
        context.Buyers.Add(buyer);
        await context.SaveChangesAsync();

        repository.Update(buyer);

        Assert.AreEqual(EntityState.Modified, context.Entry(buyer).State);
    }

    [TestMethod]
    public async Task BuyerRepositoryLoadsPaymentMethodsWhenFindingBuyer()
    {
        var buyerId = 0;
        var databaseName = Guid.NewGuid().ToString();
        await using (var context = CreateContext(databaseName: databaseName))
        {
            var buyer = new Buyer("identity", "Buyer");
            buyer.VerifyOrAddPaymentMethod(
                1, "Card", "123456789012", "123", "Buyer", DateTime.UtcNow.AddYears(1), 1);
            context.Buyers.Add(buyer);
            await context.SaveChangesAsync();
            buyerId = buyer.Id;
        }

        await using var freshContext = CreateContext(databaseName: databaseName);
        var found = await new BuyerRepository(freshContext).FindByIdAsync(buyerId);

        Assert.IsNotNull(found);
        Assert.AreEqual(1, found.PaymentMethods.Count());
    }

    [TestMethod]
    public async Task OrderRepositoryAddsUpdatesAndLoadsOrders()
    {
        await using var context = CreateContext();
        var repository = new OrderRepository(context);
        var order = new OrderBuilder(new AddressBuilder().Build())
            .AddOne(1, "Product", 10m, 0m, "product.png")
            .Build();

        Assert.AreSame(order, repository.Add(order));
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var loaded = await repository.GetAsync(order.Id);

        Assert.IsNotNull(loaded);
        Assert.AreEqual(1, loaded.OrderItems.Count);

        repository.Update(loaded);
        Assert.AreEqual(EntityState.Modified, context.Entry(loaded).State);
        Assert.IsNull(await repository.GetAsync(-1));
    }

    [TestMethod]
    public async Task RequestManagerCreatesRequestsAndRejectsDuplicateIds()
    {
        await using var context = CreateContext();
        var manager = new RequestManager(context);
        var requestId = Guid.NewGuid();

        Assert.IsFalse(await manager.ExistAsync(requestId));
        await manager.CreateRequestForCommandAsync<CreateOrderCommand>(requestId);

        Assert.IsTrue(await manager.ExistAsync(requestId));
        await Assert.ThrowsExceptionAsync<OrderingDomainException>(
            () => manager.CreateRequestForCommandAsync<CreateOrderCommand>(requestId));
    }

    [TestMethod]
    public async Task SaveEntitiesPersistsChangesWithoutDomainEvents()
    {
        await using var context = CreateContext(Substitute.For<IMediator>());
        context.Buyers.Add(new Buyer("identity", "Buyer"));

        Assert.IsTrue(await context.SaveEntitiesAsync());
        Assert.AreEqual(1, await context.Buyers.CountAsync());
    }

    private static OrderingContext CreateContext(IMediator mediator = null, string databaseName = null)
    {
        var options = new DbContextOptionsBuilder<OrderingContext>()
            .UseInMemoryDatabase(databaseName ?? Guid.NewGuid().ToString())
            .Options;

        return mediator is null
            ? new OrderingContext(options)
            : new OrderingContext(options, mediator);
    }
}

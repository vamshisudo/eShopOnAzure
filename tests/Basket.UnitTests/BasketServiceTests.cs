using System.Security.Claims;
using eShop.Basket.API.Repositories;
using eShop.Basket.API.Grpc;
using eShop.Basket.API.Model;
using eShop.Basket.UnitTests.Helpers;
using Grpc.Core;
using Microsoft.Extensions.Logging.Abstractions;
using BasketItem = eShop.Basket.API.Model.BasketItem;
using GrpcBasketItem = eShop.Basket.API.Grpc.BasketItem;

namespace eShop.Basket.UnitTests;

[TestClass]
public class BasketServiceTests
{
    [TestMethod]
    public async Task GetBasketReturnsEmptyForNoUser()
    {
        var mockRepository = Substitute.For<IBasketRepository>();
        var service = new BasketService(mockRepository, NullLogger<BasketService>.Instance);
        var serverCallContext = TestServerCallContext.Create();
        serverCallContext.SetUserState("__HttpContext", new DefaultHttpContext());

        var response = await service.GetBasket(new GetBasketRequest(), serverCallContext);

        Assert.IsInstanceOfType<CustomerBasketResponse>(response);
        Assert.AreEqual(response.Items.Count(), 0);
    }

    [TestMethod]
    public async Task GetBasketReturnsItemsForValidUserId()
    {
        var mockRepository = Substitute.For<IBasketRepository>();
        List<BasketItem> items = [new BasketItem { Id = "some-id", ProductId = 42, Quantity = 3 }];
        mockRepository.GetBasketAsync("1").Returns(Task.FromResult(new CustomerBasket { BuyerId = "1", Items = items }));
        var service = new BasketService(mockRepository, NullLogger<BasketService>.Instance);
        var serverCallContext = CreateCallContext("1");

        var response = await service.GetBasket(new GetBasketRequest(), serverCallContext);

        Assert.AreEqual(1, response.Items.Count);
        Assert.AreEqual(42, response.Items[0].ProductId);
        Assert.AreEqual(3, response.Items[0].Quantity);
        await mockRepository.Received(1).GetBasketAsync("1");
    }

    [TestMethod]
    public async Task GetBasketReturnsEmptyForInvalidUserId()
    {
        var mockRepository = Substitute.For<IBasketRepository>();
        List<BasketItem> items = [new BasketItem { Id = "some-id" }];
        mockRepository.GetBasketAsync("1").Returns(Task.FromResult(new CustomerBasket { BuyerId = "1", Items = items }));
        var service = new BasketService(mockRepository, NullLogger<BasketService>.Instance);
        var serverCallContext = TestServerCallContext.Create();
        serverCallContext.SetUserState("__HttpContext", new DefaultHttpContext());

        var response = await service.GetBasket(new GetBasketRequest(), serverCallContext);

        Assert.IsInstanceOfType<CustomerBasketResponse>(response);
        Assert.AreEqual(response.Items.Count(), 0);
        await mockRepository.DidNotReceive().GetBasketAsync(Arg.Any<string>());
    }

    [TestMethod]
    public async Task GetBasketReturnsEmptyWhenRepositoryHasNoBasket()
    {
        var repository = Substitute.For<IBasketRepository>();
        var service = new BasketService(repository, NullLogger<BasketService>.Instance);

        var response = await service.GetBasket(new GetBasketRequest(), CreateCallContext("buyer-1"));

        Assert.AreEqual(0, response.Items.Count);
    }

    [TestMethod]
    public async Task UpdateBasketPersistsMappedItemsForAuthenticatedUser()
    {
        var repository = Substitute.For<IBasketRepository>();
        var basket = new CustomerBasket
        {
            BuyerId = "buyer-1",
            Items = [new BasketItem { ProductId = 7, Quantity = 2 }]
        };
        repository.UpdateBasketAsync(Arg.Any<CustomerBasket>()).Returns(basket);
        var service = new BasketService(repository, NullLogger<BasketService>.Instance);
        var request = new UpdateBasketRequest();
        request.Items.Add(new GrpcBasketItem { ProductId = 7, Quantity = 2 });

        var response = await service.UpdateBasket(request, CreateCallContext("buyer-1"));

        Assert.AreEqual(1, response.Items.Count);
        Assert.AreEqual(7, response.Items[0].ProductId);
        Assert.AreEqual(2, response.Items[0].Quantity);
        await repository.Received(1).UpdateBasketAsync(Arg.Is<CustomerBasket>(value =>
            value.BuyerId == "buyer-1" &&
            value.Items.Count == 1 &&
            value.Items[0].ProductId == 7 &&
            value.Items[0].Quantity == 2));
    }

    [TestMethod]
    public async Task UpdateBasketRequiresAuthenticatedUser()
    {
        var repository = Substitute.For<IBasketRepository>();
        var service = new BasketService(repository, NullLogger<BasketService>.Instance);

        var exception = await Assert.ThrowsExceptionAsync<RpcException>(
            () => service.UpdateBasket(new UpdateBasketRequest(), CreateCallContext(null)));

        Assert.AreEqual(StatusCode.Unauthenticated, exception.StatusCode);
        await repository.DidNotReceive().UpdateBasketAsync(Arg.Any<CustomerBasket>());
    }

    [TestMethod]
    public async Task UpdateBasketThrowsNotFoundWhenRepositoryReturnsNull()
    {
        var repository = Substitute.For<IBasketRepository>();
        repository.UpdateBasketAsync(Arg.Any<CustomerBasket>()).Returns((CustomerBasket)null);
        var service = new BasketService(repository, NullLogger<BasketService>.Instance);

        var exception = await Assert.ThrowsExceptionAsync<RpcException>(
            () => service.UpdateBasket(new UpdateBasketRequest(), CreateCallContext("buyer-1")));

        Assert.AreEqual(StatusCode.NotFound, exception.StatusCode);
    }

    [TestMethod]
    public async Task DeleteBasketDeletesAuthenticatedUsersBasket()
    {
        var repository = Substitute.For<IBasketRepository>();
        var service = new BasketService(repository, NullLogger<BasketService>.Instance);

        var response = await service.DeleteBasket(new DeleteBasketRequest(), CreateCallContext("buyer-1"));

        Assert.IsNotNull(response);
        await repository.Received(1).DeleteBasketAsync("buyer-1");
    }

    [TestMethod]
    public async Task DeleteBasketRequiresAuthenticatedUser()
    {
        var repository = Substitute.For<IBasketRepository>();
        var service = new BasketService(repository, NullLogger<BasketService>.Instance);

        var exception = await Assert.ThrowsExceptionAsync<RpcException>(
            () => service.DeleteBasket(new DeleteBasketRequest(), CreateCallContext(null)));

        Assert.AreEqual(StatusCode.Unauthenticated, exception.StatusCode);
        await repository.DidNotReceive().DeleteBasketAsync(Arg.Any<string>());
    }

    private static TestServerCallContext CreateCallContext(string userId)
    {
        var httpContext = new DefaultHttpContext();
        if (userId is not null)
        {
            httpContext.User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("sub", userId)]));
        }

        var context = TestServerCallContext.Create();
        context.SetUserState("__HttpContext", httpContext);
        return context;
    }
}

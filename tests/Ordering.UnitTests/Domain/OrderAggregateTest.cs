namespace eShop.Ordering.UnitTests.Domain;

using eShop.Ordering.Domain.AggregatesModel.OrderAggregate;
using eShop.Ordering.UnitTests.Domain;

[TestClass]
public class OrderAggregateTest
{
    public OrderAggregateTest()
    { }

    [TestMethod]
    public void Create_order_item_success()
    {
        //Arrange    
        var productId = 1;
        var productName = "FakeProductName";
        var unitPrice = 12;
        var discount = 15;
        var pictureUrl = "FakeUrl";
        var units = 5;

        //Act 
        var fakeOrderItem = new OrderItem(productId, productName, unitPrice, discount, pictureUrl, units);

        //Assert
        Assert.IsNotNull(fakeOrderItem);
    }

    [TestMethod]
    public void Invalid_number_of_units()
    {
        //Arrange    
        var productId = 1;
        var productName = "FakeProductName";
        var unitPrice = 12;
        var discount = 15;
        var pictureUrl = "FakeUrl";
        var units = -1;

        //Act - Assert
        Assert.ThrowsException<OrderingDomainException>(() => new OrderItem(productId, productName, unitPrice, discount, pictureUrl, units));
    }

    [TestMethod]
    public void Invalid_total_of_order_item_lower_than_discount_applied()
    {
        //Arrange    
        var productId = 1;
        var productName = "FakeProductName";
        var unitPrice = 12;
        var discount = 15;
        var pictureUrl = "FakeUrl";
        var units = 1;
        
        //Act - Assert
        Assert.ThrowsException<OrderingDomainException>(() => new OrderItem(productId, productName, unitPrice, discount, pictureUrl, units));       
    }

    [TestMethod]
    public void Invalid_discount_setting()
    {
        //Arrange    
        var productId = 1;
        var productName = "FakeProductName";
        var unitPrice = 12;
        var discount = 15;
        var pictureUrl = "FakeUrl";
        var units = 5;

        //Act 
        var fakeOrderItem = new OrderItem(productId, productName, unitPrice, discount, pictureUrl, units);

        //Assert
        Assert.ThrowsException<OrderingDomainException>(() => fakeOrderItem.SetNewDiscount(-1));
    }

    [TestMethod]
    public void Invalid_units_setting()
    {
        //Arrange    
        var productId = 1;
        var productName = "FakeProductName";
        var unitPrice = 12;
        var discount = 15;
        var pictureUrl = "FakeUrl";
        var units = 5;

        //Act 
        var fakeOrderItem = new OrderItem(productId, productName, unitPrice, discount, pictureUrl, units);

        //Assert
        Assert.ThrowsException<OrderingDomainException>(() => fakeOrderItem.AddUnits(-1));
    }

    [TestMethod]
    public void when_add_two_times_on_the_same_item_then_the_total_of_order_should_be_the_sum_of_the_two_items()
    {
        var address = new AddressBuilder().Build();
        var order = new OrderBuilder(address)
            .AddOne(1, "cup", 10.0m, 0, string.Empty)
            .AddOne(1, "cup", 10.0m, 0, string.Empty)
            .Build();

        Assert.AreEqual(20.0m, order.GetTotal());
    }

    [TestMethod]
    public void Add_new_Order_raises_new_event()
    {
        //Arrange
        var street = "fakeStreet";
        var city = "FakeCity";
        var state = "fakeState";
        var country = "fakeCountry";
        var zipcode = "FakeZipCode";
        var cardTypeId = 5;
        var cardNumber = "12";
        var cardSecurityNumber = "123";
        var cardHolderName = "FakeName";
        var cardExpiration = DateTime.UtcNow.AddYears(1);
        var expectedResult = 1;

        //Act 
        var fakeOrder = new Order("1", "fakeName", new Address(street, city, state, country, zipcode), cardTypeId, cardNumber, cardSecurityNumber, cardHolderName, cardExpiration);

        //Assert
        Assert.AreEqual(fakeOrder.DomainEvents.Count, expectedResult);
    }

    [TestMethod]
    public void Add_event_Order_explicitly_raises_new_event()
    {
        //Arrange   
        var street = "fakeStreet";
        var city = "FakeCity";
        var state = "fakeState";
        var country = "fakeCountry";
        var zipcode = "FakeZipCode";
        var cardTypeId = 5;
        var cardNumber = "12";
        var cardSecurityNumber = "123";
        var cardHolderName = "FakeName";
        var cardExpiration = DateTime.UtcNow.AddYears(1);
        var expectedResult = 2;

        //Act 
        var fakeOrder = new Order("1", "fakeName", new Address(street, city, state, country, zipcode), cardTypeId, cardNumber, cardSecurityNumber, cardHolderName, cardExpiration);
        fakeOrder.AddDomainEvent(new OrderStartedDomainEvent(fakeOrder, "fakeName", "1", cardTypeId, cardNumber, cardSecurityNumber, cardHolderName, cardExpiration));
        //Assert
        Assert.AreEqual(fakeOrder.DomainEvents.Count, expectedResult);
    }

    [TestMethod]
    public void Remove_event_Order_explicitly()
    {
        //Arrange    
        var street = "fakeStreet";
        var city = "FakeCity";
        var state = "fakeState";
        var country = "fakeCountry";
        var zipcode = "FakeZipCode";
        var cardTypeId = 5;
        var cardNumber = "12";
        var cardSecurityNumber = "123";
        var cardHolderName = "FakeName";
        var cardExpiration = DateTime.UtcNow.AddYears(1);
        var fakeOrder = new Order("1", "fakeName", new Address(street, city, state, country, zipcode), cardTypeId, cardNumber, cardSecurityNumber, cardHolderName, cardExpiration);
        var @fakeEvent = new OrderStartedDomainEvent(fakeOrder, "1", "fakeName", cardTypeId, cardNumber, cardSecurityNumber, cardHolderName, cardExpiration);
        var expectedResult = 1;

        //Act         
        fakeOrder.AddDomainEvent(@fakeEvent);
        fakeOrder.RemoveDomainEvent(@fakeEvent);
        //Assert
        Assert.AreEqual(fakeOrder.DomainEvents.Count, expectedResult);
    }

    [TestMethod]
    public void Add_duplicate_order_item_adds_units_and_keeps_highest_discount()
    {
        var order = CreateOrder();

        order.AddOrderItem(1, "cup", 10m, 1m, "cup.png", 2);
        order.AddOrderItem(1, "cup", 10m, 3m, "cup.png", 1);

        var item = order.OrderItems.Single();
        Assert.AreEqual(3, item.Units);
        Assert.AreEqual(3m, item.Discount);
        Assert.AreEqual(30m, order.GetTotal());
    }

    [TestMethod]
    public void Awaiting_validation_transition_only_applies_from_submitted()
    {
        var order = CreateOrder();
        order.AddOrderItem(1, "cup", 10m, 0m, "cup.png");

        order.SetAwaitingValidationStatus();
        order.SetAwaitingValidationStatus();

        Assert.AreEqual(OrderStatus.AwaitingValidation, order.OrderStatus);
        Assert.AreEqual(2, order.DomainEvents.Count);
    }

    [TestMethod]
    public void Stock_confirmation_only_applies_after_validation()
    {
        var order = CreateOrder();

        order.SetStockConfirmedStatus();
        Assert.AreEqual(OrderStatus.Submitted, order.OrderStatus);

        order.SetAwaitingValidationStatus();
        order.SetStockConfirmedStatus();

        Assert.AreEqual(OrderStatus.StockConfirmed, order.OrderStatus);
        Assert.AreEqual("All the items were confirmed with available stock.", order.Description);
    }

    [TestMethod]
    public void Payment_only_applies_after_stock_confirmation()
    {
        var order = CreateOrder();

        order.SetPaidStatus();
        Assert.AreEqual(OrderStatus.Submitted, order.OrderStatus);

        order.SetAwaitingValidationStatus();
        order.SetStockConfirmedStatus();
        order.SetPaidStatus();

        Assert.AreEqual(OrderStatus.Paid, order.OrderStatus);
        Assert.IsTrue(order.Description.Contains("American Bank", StringComparison.Ordinal));
    }

    [TestMethod]
    public void Shipped_status_requires_paid_order()
    {
        var order = CreateOrder();

        Assert.ThrowsException<OrderingDomainException>(() => order.SetShippedStatus());

        order.SetAwaitingValidationStatus();
        order.SetStockConfirmedStatus();
        order.SetPaidStatus();
        order.SetShippedStatus();

        Assert.AreEqual(OrderStatus.Shipped, order.OrderStatus);
        Assert.AreEqual("The order was shipped.", order.Description);
    }

    [TestMethod]
    public void Paid_and_shipped_orders_cannot_be_cancelled()
    {
        var paidOrder = CreateOrder();
        paidOrder.SetAwaitingValidationStatus();
        paidOrder.SetStockConfirmedStatus();
        paidOrder.SetPaidStatus();

        Assert.ThrowsException<OrderingDomainException>(() => paidOrder.SetCancelledStatus());

        paidOrder.SetShippedStatus();
        Assert.ThrowsException<OrderingDomainException>(() => paidOrder.SetCancelledStatus());
    }

    [TestMethod]
    public void Cancellation_after_stock_rejection_lists_rejected_products()
    {
        var order = CreateOrder();
        order.AddOrderItem(7, "cup", 10m, 0m, "cup.png");
        order.AddOrderItem(8, "plate", 12m, 0m, "plate.png");
        order.SetAwaitingValidationStatus();

        order.SetCancelledStatusWhenStockIsRejected([8]);

        Assert.AreEqual(OrderStatus.Cancelled, order.OrderStatus);
        Assert.AreEqual("The product items don't have stock: (plate).", order.Description);
    }

    [TestMethod]
    public void Payment_method_verification_updates_buyer_and_payment_ids()
    {
        var order = CreateOrder();

        order.SetPaymentMethodVerified(17, 29);

        Assert.AreEqual(17, order.BuyerId);
        Assert.AreEqual(29, order.PaymentId);
    }

    private static Order CreateOrder() => new(
        "buyer-id",
        "buyer-name",
        new Address("street", "city", "state", "country", "zipcode"),
        1,
        "123456789012",
        "123",
        "buyer-name",
        DateTime.UtcNow.AddYears(1));
}

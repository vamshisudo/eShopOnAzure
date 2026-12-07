using eShop.Ordering.API.Application.Commands;
using eShop.Ordering.API.Application.Models;
using eShop.Ordering.API.Application.Validations;
using Microsoft.Extensions.Logging.Abstractions;

namespace eShop.Ordering.UnitTests.Application;

[TestClass]
public class CommandValidatorTests
{
    [TestMethod]
    public void CreateOrderCommandValidatorAcceptsAValidCommand()
    {
        var validator = new CreateOrderCommandValidator(NullLogger<CreateOrderCommandValidator>.Instance);

        var result = validator.Validate(CreateValidOrderCommand());

        Assert.IsTrue(result.IsValid);
    }

    [TestMethod]
    public void CreateOrderCommandValidatorReportsMissingRequiredFields()
    {
        var validator = new CreateOrderCommandValidator(NullLogger<CreateOrderCommandValidator>.Instance);

        var result = validator.Validate(new CreateOrderCommand());

        Assert.IsFalse(result.IsValid);
        Assert.IsTrue(result.Errors.Count >= 10);
    }

    [TestMethod]
    public void CreateOrderCommandValidatorRejectsExpiredCards()
    {
        var validator = new CreateOrderCommandValidator(NullLogger<CreateOrderCommandValidator>.Instance);

        var result = validator.Validate(CreateValidOrderCommand(cardExpiration: DateTime.UtcNow.AddDays(-1)));

        Assert.IsTrue(result.Errors.Any(error => error.ErrorMessage == "Please specify a valid card expiration date"));
    }

    [TestMethod]
    public void CancelAndShipValidatorsRequireAnOrderNumber()
    {
        var cancelValidator = new CancelOrderCommandValidator(NullLogger<CancelOrderCommandValidator>.Instance);
        var shipValidator = new ShipOrderCommandValidator(NullLogger<ShipOrderCommandValidator>.Instance);

        Assert.IsFalse(cancelValidator.Validate(new CancelOrderCommand(0)).IsValid);
        Assert.IsFalse(shipValidator.Validate(new ShipOrderCommand(0)).IsValid);
        Assert.IsTrue(cancelValidator.Validate(new CancelOrderCommand(1)).IsValid);
        Assert.IsTrue(shipValidator.Validate(new ShipOrderCommand(1)).IsValid);
    }

    [TestMethod]
    public void IdentifiedCommandValidatorRequiresARequestId()
    {
        var validator = new IdentifiedCommandValidator(NullLogger<IdentifiedCommandValidator>.Instance);
        var command = new IdentifiedCommand<CreateOrderCommand, bool>(CreateValidOrderCommand(), Guid.Empty);

        Assert.IsFalse(validator.Validate(command).IsValid);
    }

    private static CreateOrderCommand CreateValidOrderCommand(DateTime? cardExpiration = null) => new(
        [
            new BasketItem
            {
                ProductId = 1,
                ProductName = "Test product",
                UnitPrice = 10m,
                Quantity = 1
            }
        ],
        "buyer-1",
        "Test Buyer",
        "Seattle",
        "Main Street",
        "WA",
        "US",
        "98101",
        "123456789012",
        "Test Buyer",
        cardExpiration ?? DateTime.UtcNow.AddYears(1),
        "123",
        1);
}

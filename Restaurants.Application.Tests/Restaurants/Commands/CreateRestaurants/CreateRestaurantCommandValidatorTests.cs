using FluentValidation.TestHelper;
using Restaurants.Application.Restaurants.Commands.CreateRestaurants;
using Xunit;

namespace Restaurants.Application.Tests.Restaurants.Commands.CreateRestaurants;

public class CreateRestaurantCommandValidatorTests
{
    [Fact()]
    public void CreateRestaurantCommandValidator_ForValidInput_ShouldNotHaveAnyValidationErrors()
    {
        //arrange

        var command = new CreateRestaurantCommand
        { 
            Name = "Test Restaurant",
            Description = "A test restaurant",
            Category = "Test Category",
            ContactEmail = "test@test.com",
            PostalCode = "12-345"
        };

        var validator = new CreateRestaurantCommandValidator();
        //act

        var result = validator.TestValidate(command);

        //assert

        result.ShouldNotHaveAnyValidationErrors();

    }

    [Fact()]
    public void CreateRestaurantCommandValidator_ForInvalidInput_ShouldHaveValidationErrors()
    {
        //arrange

        var command = new CreateRestaurantCommand
        {
            Name = "T",
            Description = "",
            Category = "",
            ContactEmail = "tecom",
            PostalCode = "12-342225"
        };

        var validator = new CreateRestaurantCommandValidator();
        //act

        var result = validator.TestValidate(command);

        //assert

        result.ShouldHaveValidationErrorFor(c =>c.Name);
        result.ShouldHaveValidationErrorFor(c => c.Description);
        result.ShouldHaveValidationErrorFor(c => c.Category);
        result.ShouldHaveValidationErrorFor(c => c.ContactEmail);
        result.ShouldHaveValidationErrorFor(c => c.PostalCode);

    }
}
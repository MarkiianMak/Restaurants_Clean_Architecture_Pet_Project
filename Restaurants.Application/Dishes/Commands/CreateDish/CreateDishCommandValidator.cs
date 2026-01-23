using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Application.Dishes.Commands.CreateDish;

public class CreateDishCommandValidator : AbstractValidator<CreateDishCommand>
{
    public CreateDishCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Dish name is required.")
            .MaximumLength(100).WithMessage("Dish name must not exceed 100 characters.");
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Dish description is required.")
            .MaximumLength(500).WithMessage("Dish description must not exceed 500 characters.");
        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Dish price must be greater than zero.");
        RuleFor(x => x.KiloCalories)
            .GreaterThan(0).When(x => x.KiloCalories.HasValue).WithMessage("KiloCalories must be greater than zero if provided.");
    }
}

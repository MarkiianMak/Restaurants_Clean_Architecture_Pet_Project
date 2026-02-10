using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Users;

namespace Restaurants.Infrastucture.Authorization.Requirements;

public class MinimumAgeRequirementHandler(ILogger<MinimumAgeRequirementHandler> logger,
    IUserContext userContext) : AuthorizationHandler<MinimumAgeRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, MinimumAgeRequirement requirement)
    {
        var user = userContext.GetCurrentUser();
        logger.LogInformation("Checking minimum age requirement for user {UserEmail} with minimum age {MinimumAge}",
            user?.Email, user?.DateOfBirth);


        if(user.DateOfBirth == null)
        {
            logger.LogWarning("Authorization failed: Date of birth is not provided");
            context.Fail();
            return Task.CompletedTask;
        }

        if (user.DateOfBirth.Value.AddYears(requirement.MinimumAge) > DateOnly.FromDateTime(DateTime.Today))
        {
            logger.LogInformation("Authorization succsessfull");
            context.Succeed(requirement);
        }
        else
        {
            context.Fail();

        }

        return Task.CompletedTask;
    }
}

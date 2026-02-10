using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;

namespace Restaurants.Application.Users.Commands.AssignUserRole;

public class AssignUserRoleCommandHandler(ILogger<AssignUserRoleCommandHandler> logger,
                                          RoleManager<IdentityRole> roleManager,
                                          UserManager<User> userManager) : IRequestHandler<AssignUserRoleCommand>
{
    public async Task Handle(AssignUserRoleCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Assigning role {RoleName} to user {UserEmail}", request.RoleName, request.UserEmail);
        var user = await userManager.FindByEmailAsync(request.UserEmail);
        if (user == null)
        {
            throw new NotFoundException(nameof(User), request.UserEmail);            
        }
        var role = await roleManager.FindByNameAsync(request.RoleName.ToUpper());
        if(role == null)
        {
            throw new NotFoundException(nameof(IdentityRole), request.UserEmail);
        }

        await userManager.AddToRoleAsync(user, role.Name!);

    }
}

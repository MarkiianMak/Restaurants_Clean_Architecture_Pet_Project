using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;

namespace Restaurants.Application.Users.Commands.DeleteUserRole;

public class DeleteUserRoleHandler(ILogger<DeleteUserRoleHandler> logger,
                                   UserManager<User> userManager,
                                   RoleManager<IdentityRole> roleManager) : IRequestHandler<DeleteUserRoleCommand>
{
    public async Task Handle(DeleteUserRoleCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Deleting role {RoleName} from user {UserEmail}", request.RoleName, request.UserEmail);

        var user =  await userManager.FindByEmailAsync(request.UserEmail);
        if (user == null) {
            throw new NotFoundException(nameof(User), request.UserEmail);
        }
        var roles = await userManager.GetRolesAsync(user);
        if (!roles.Contains(request.RoleName)) {
            throw new NotFoundException(nameof(IdentityRole), request.RoleName);
        }   

        await userManager.RemoveFromRoleAsync(user, request.RoleName);
    }
}

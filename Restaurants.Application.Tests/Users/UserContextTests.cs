using Xunit;
using Restaurants.Application.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Moq;
using System.Security.Claims;
using Restaurants.Domain.Constants;
using FluentAssertions;

namespace Restaurants.Application.Users.Tests
{
    public class UserContextTests
    {
        [Fact()]
        public void GetCurrentUser_WithAuthenticatedUser_ShouldReturnCurrentUser()
        {


            //arrange
            var dateOfBirth = new DateOnly(1990, 1, 1);
            var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            var claims = new List<Claim>()
            {
                new(ClaimTypes.NameIdentifier, "1"),
                new(ClaimTypes.Email, "Test@test.com"),
                new(ClaimTypes.Role, UserRoles.Admin),
                new(ClaimTypes.Role, UserRoles.User),
                new("Nationality", "Ukrainian"),
                new("DateOfBirth", dateOfBirth.ToString("yyyy-MM-dd") )
            };

            var user = new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"));

            httpContextAccessorMock.Setup(x => x.HttpContext).Returns(new DefaultHttpContext()
            {
                User = user
            });

            var userContext = new UserContext(httpContextAccessorMock.Object);

            //act

            var currentUser = userContext.GetCurrentUser();

            //assertion

            currentUser.Should().NotBeNull();
            currentUser.Id.Should().Be("1");
            currentUser.Email.Should().Be("Test@test.com");
            currentUser.Roles.Should().Contain(UserRoles.Admin, UserRoles.User);
            currentUser.Nationality.Should().Be("Ukrainian");
            currentUser.DateOfBirth.Should().Be(dateOfBirth);


        }


        [Fact()]
        public void GetCurrentUser_WithoutAuthenticatedUser_ShouldReturnInvalidOperationException()
        {


            //arrange
            var httpContextAccessorMock = new Mock<IHttpContextAccessor>();

            httpContextAccessorMock.Setup(x => x.HttpContext).Returns((HttpContext)null);

            var userContext = new UserContext(httpContextAccessorMock.Object);

            //act

            Action currentUser = () => userContext.GetCurrentUser();

            //assertion

            currentUser.Should().Throw<InvalidOperationException>().WithMessage("User context is not present");


        }
    }
}
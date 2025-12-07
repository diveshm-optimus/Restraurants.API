using FluentAssertions;
using Restraurants.Domain.Constants;

namespace Restraurants.Application.Features.Users.Tests
{
    public class CurrentUserTests
    {
        [Theory()]
        [InlineData(UserRole.Admin)]
        [InlineData(UserRole.User)]

        public void IsInRole_WithMatchingRole_ShouldReturnTrue(string roleName)
        {

            // arrange or instantiate

            var curretUser = new CurrentUser(
                Id: "1",
                Email: "testUser@gmail.com",
                Roles: [UserRole.Admin, UserRole.User], null, null);

            // act on the instantiated object
            var isInRole = curretUser.IsInRole(roleName);

            // assert the result
            isInRole.Should().BeTrue();
        }

        [Fact()]
        public void IsInRole_WithNoMatchingRole_ShouldReturnFalse()
        {

            // arrange or instantiate

            var curretUser = new CurrentUser(
                Id: "1",
                Email: "testUser@gmail.com",
                Roles: [UserRole.Admin, UserRole.User], null, null);

            // act on the instantiated object
            var isInRole = curretUser.IsInRole(UserRole.Owner);

            // assert the result
            isInRole.Should().BeFalse();
        }

        [Fact()]
        public void IsInRole_WithNoMatchingRoleCase_ShouldReturnFalse()
        {

            // arrange or instantiate

            var curretUser = new CurrentUser(
                Id: "1",
                Email: "testUser@gmail.com",
                Roles: [UserRole.Admin, UserRole.User], null, null);

            // act on the instantiated object
            var isInRole = curretUser.IsInRole(UserRole.Admin.ToLower());//Case when the role case does not match

            // assert the result
            isInRole.Should().BeFalse();
        }
    }
}
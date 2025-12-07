using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using Restraurants.Domain.Constants;
using System.Security.Claims;
namespace Restraurants.Application.Features.Users.Tests
{
    public class UserContextTests
    {
        //private readonly Mock<IHttpContextAccessor> _httpContextAccessor;
        [Fact()]
        public void GetCurrentUser_WithAuthenticatedUser_ShouldReturnCurrentUser()
        {
            var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            //creating the  user properties to mock the httpcontext.
            var dob = new DateOnly(1990, 1, 1);
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "1"),
                new Claim(ClaimTypes.Email, "testUser@gmail.com"),
                new Claim(ClaimTypes.Role, "Admin"),    
                new Claim(ClaimTypes.Role, "User"),
                new Claim("Nationality", "German"),
                new Claim("DateOfBirth", dob.ToString("yyyy-MM-dd")),
            };

            var user = new ClaimsPrincipal(new ClaimsIdentity(claims, "Test" ));

            //set the context user
            httpContextAccessorMock.Setup(x => x.HttpContext).Returns(
              new DefaultHttpContext() { User = user }
              );
            
            var userContext = new UserContext(httpContextAccessorMock.Object);

            //act
            var CurrentUser = userContext.GetCurrentUser();

            //assert
            CurrentUser.Should().NotBeNull();
            CurrentUser.Id.Should().Be("1");
            CurrentUser.Email.Should().Be("testUser@gmail.com");
            CurrentUser.Roles.Should().ContainInOrder(UserRole.Admin, UserRole.User);
            CurrentUser.Nationality.Should().Be("German");
            CurrentUser.DateOfBirth.Should().Be(dob);

        }

        [Fact()]

        public void GetCurrentUser_WithUserContextNotPresent_ThrowInvalidOperationException()
        {
            var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            
            //set the context user
            httpContextAccessorMock.Setup(x => x.HttpContext).Returns(
              (HttpContext)null
              );
            var userContext = new UserContext(httpContextAccessorMock.Object);
            //act
            Action action = ()=> userContext.GetCurrentUser();
            //assert
            action.Should().Throw<InvalidOperationException>().WithMessage("User Context is not present");
        }
    }
}
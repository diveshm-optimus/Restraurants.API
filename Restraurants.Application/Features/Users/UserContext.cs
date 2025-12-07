using Microsoft.AspNetCore.Http;
using Restraurants.Application.Interfaces;
using System.Security.Claims;

namespace Restraurants.Application.Features.Users
{
    public class UserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
    {
        public CurrentUser? GetCurrentUser()
        {
            var user = httpContextAccessor.HttpContext?.User;

            if (user == null)
            {
                throw new InvalidOperationException("User Context is not present");
            }
            if (user.Identity == null || !user.Identity.IsAuthenticated)
            {
                return null;
            }
            // In a real application, this method would retrieve user information from the authentication context.
            // Here, we return a dummy user for demonstration purposes.

            var userId = user.FindFirst(c => c.Type == ClaimTypes.NameIdentifier)!.Value;

            var email = user.FindFirst(c => c.Type == ClaimTypes.Email)!.Value;
            var roles = user.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value);
            var nationality = user.FindFirst(c => c.Type == "Nationality")!.Value;
            var dobString = user.FindFirst(c => c.Type == "DateOfBirth")?.Value;
            var dob = dobString != null ? DateOnly.ParseExact(dobString, "yyyy-MM-dd") : (DateOnly?)null;
            return new CurrentUser(userId, email, roles.ToList(), nationality, dob);
        }
    }
}

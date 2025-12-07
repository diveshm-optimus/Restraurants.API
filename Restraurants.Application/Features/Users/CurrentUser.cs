namespace Restraurants.Application.Features.Users
{
    public record CurrentUser(string Id, string Email, List<string> Roles, string? Nationality, DateOnly? DateOfBirth)
    {
        public bool IsInRole(string role) => Roles.Contains(role);
    }
}

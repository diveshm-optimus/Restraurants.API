using Microsoft.AspNetCore.Http;
using Restraurants.Application.Features.Users;

namespace Restraurants.Application.Interfaces
{
    public interface IUserContext
    {
        public CurrentUser? GetCurrentUser();
    }
}
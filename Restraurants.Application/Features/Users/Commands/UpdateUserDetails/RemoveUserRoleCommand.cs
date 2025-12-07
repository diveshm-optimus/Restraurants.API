using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restraurants.Application.Features.Users.Commands.UpdateUserDetails
{
    public class RemoveUserRoleCommand : IRequest
    {
        public string Email { get; set; } = default!;
        public string Role { get; set; } = default!;
    }
}

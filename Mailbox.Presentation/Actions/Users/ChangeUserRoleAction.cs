using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Users
{
    public class ChangeUserRoleAction : IMenuAction
    {
        private readonly IUserService _userService;

        public ChangeUserRoleAction(IUserService userService)
        {
            _userService = userService;
        }

        public string Description => "Change user role";

        public bool Execute()
        {
            return false;
        }
    }
}

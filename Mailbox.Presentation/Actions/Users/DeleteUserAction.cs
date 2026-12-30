using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Users
{
    public class DeleteUserAction : IMenuAction
    {
        private readonly IUserService _userService;

        public DeleteUserAction(IUserService userService)
        {
            _userService = userService;
        }

        public string Description => "Delete user";

        public bool Execute()
        {
            return false;
        }
    }
}

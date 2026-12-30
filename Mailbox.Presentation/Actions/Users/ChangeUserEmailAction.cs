using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Users
{
    public class ChangeUserEmailAction : IMenuAction
    {
        private readonly IUserService _userService;

        public ChangeUserEmailAction(IUserService userService)
        {
            _userService = userService;
        }

        public string Description => "Change user email";

        public bool Execute()
        {
            return false;
        }
    }
}

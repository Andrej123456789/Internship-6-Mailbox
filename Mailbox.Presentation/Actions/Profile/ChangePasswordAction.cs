using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Profile
{
    public class ChangePasswordAction : IMenuAction
    {
        private readonly IUserService _userService;

        public ChangePasswordAction(IUserService userService)
        {
            _userService = userService;
        }

        public string Description => "Change password";

        public bool Execute()
        {
            return false;
        }
    }
}

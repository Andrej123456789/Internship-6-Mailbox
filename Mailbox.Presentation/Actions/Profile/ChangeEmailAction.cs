using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Profile
{
    public class ChangeEmailAction : IMenuAction
    {
        private readonly IUserService _userService;

        public ChangeEmailAction(IUserService userService)
        {
            _userService = userService;
        }

        public string Description => "Change email";

        public bool Execute()
        {
            return false;
        }
    }
}

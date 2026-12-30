using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Main
{
    public class ProfileSettingsAction : IMenuAction
    {
        private readonly IUserService _userService;

        public ProfileSettingsAction(IUserService userService)
        {
            _userService = userService;
        }

        public string Description => "Profile settings";

        public bool Execute()
        {
            return false;
        }
    }
}

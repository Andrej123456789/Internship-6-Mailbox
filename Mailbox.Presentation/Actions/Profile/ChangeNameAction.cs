using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Profile
{
    public class ChangeNameAction : IMenuAction
    {
        private readonly IUserService _userService;

        public ChangeNameAction(IUserService userService)
        {
            _userService = userService;
        }

        public string Description => "Change name";

        public bool Execute()
        {
            return false;
        }
    }
}

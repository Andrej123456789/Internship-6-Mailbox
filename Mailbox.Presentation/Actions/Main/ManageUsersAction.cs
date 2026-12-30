using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Main
{
    public class ManageUsersAction : IMenuAction
    {
        private readonly IUserService _userService;

        public ManageUsersAction(IUserService userService)
        {
            _userService = userService;
        }

        public string Description => "Manage users";

        public bool Execute()
        {
            return false;
        }
    }
}

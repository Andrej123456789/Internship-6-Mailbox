using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    public class UsersMenu : BaseMenu
    {
        private readonly IUserService _userService;

        public UsersMenu(IUserService userService)
        {
            _userService = userService;
        }

        protected override string Title => "Manage users";

        protected override void ShowContent()
        {
            throw new NotImplementedException();
        }

        protected override Dictionary<string, IMenuAction> BuildOptions() =>
            UsersActionsFactory.Create(_userService);
    }
}

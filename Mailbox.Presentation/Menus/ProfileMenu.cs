using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    public class ProfileMenu : BaseMenu
    {
        private readonly IUserService _userService;

        public ProfileMenu(IUserService userService)
        {
            _userService = userService;
        }

        protected override string Title => "Profile settings";

        protected override Dictionary<string, IMenuAction> BuildOptions() =>
            ProfileActionsFactory.Create(_userService);
    }
}

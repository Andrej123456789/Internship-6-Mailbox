using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Profile;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories
{
    public static class ProfileActionsFactory
    {
        public static Dictionary<string, IMenuAction> Create(IUserService userService)
        {
            return new MenuOptions()
                .AddOption("1", new ChangeNameAction(userService))
                .AddOption("2", new ChangePasswordAction(userService))
                .AddOption("3", new ChangeEmailAction(userService))
                .AddOption("0", new ExitAction("Back"))
                .Build();
        }
    }
}

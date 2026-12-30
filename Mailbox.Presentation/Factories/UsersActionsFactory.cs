using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Users;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories
{
    public static class UsersActionsFactory
    {
        public static Dictionary<string, IMenuAction> Create(IUserService userService)
        {
            return new MenuOptions()
                .AddOption("1", new DeleteUserAction(userService))
                .AddOption("2", new ChangeUserEmailAction(userService))
                .AddOption("3", new ChangeUserRoleAction(userService))
                .AddOption("0", new ExitAction("Back"))
                .Build();
        }
    }
}

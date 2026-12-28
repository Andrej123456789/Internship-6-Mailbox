using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Users;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories
{
    public static class UsersActionsFactory
    {
        public static Dictionary<string, IMenuAction> Create(IMailboxAuthService mailboxAuthService, IMailboxService mailboxService)
        {
            return new MenuOptions()
                .AddOption("1", new DeleteUserAction(mailboxAuthService, mailboxService))
                .AddOption("2", new EditUserEmailAction(mailboxAuthService, mailboxService))
                .AddOption("3", new ChangeUserRoleAction(mailboxAuthService, mailboxService))
                .AddOption("0", new ExitAction("Back"))
                .Build();
        }
    }
}

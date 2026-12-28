using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Auth;
using Mailbox.Presentation.Actions.Main;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories
{
    public class MailboxActionsFactory
    {
        public static Dictionary<string, IMenuAction> Create(IMailboxAuthService mailboxAuthService, IMailboxService mailboxService)
        {
            return new MenuOptions()
                .AddOption("1", new MyMailsAction(mailboxService))
                .AddOption("2", new NewMailAction(mailboxService))
                .AddOption("3", new ProfileSettingsAction(mailboxService))
                .AddOption("4", new ManageUsersAction(mailboxAuthService, mailboxService))
                .AddOption("0", new LogoutAction(mailboxAuthService))
                .Build();
        }
    }
}

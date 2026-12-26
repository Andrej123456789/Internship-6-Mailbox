using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Auth;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories
{
    public static class MailboxAuthActionsFactory
    {
        public static Dictionary<string, IMenuAction> Create(IMailboxAuthService mailboxAuthService)
        {
            return new MenuOptions()
                .AddOption("1", new LoginAction(mailboxAuthService))
                .AddOption("2", new SignupAction(mailboxAuthService))
                .AddOption("0", new ExitAction())
                .Build();
        }
    }
}

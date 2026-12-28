using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Profile;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories
{
    public static class ProfileActionsFactory
    {
        public static Dictionary<string, IMenuAction> Create(IMailboxService mailboxService)
        {
            return new MenuOptions()
                .AddOption("1", new ChangeNameAction(mailboxService))
                .AddOption("2", new ChangePasswordAction(mailboxService))
                .AddOption("3", new ChangeEmailAction(mailboxService))
                .AddOption("0", new ExitAction("Back"))
                .Build();
        }
    }
}

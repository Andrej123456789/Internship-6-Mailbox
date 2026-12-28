using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Mails;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories
{
    public static class MailActionsFactory
    {
        public static Dictionary<string, IMenuAction> Create(IMailboxService mailboxService, int mailId)
        {
            return new MenuOptions()
                .AddOption("1", new ReplyAction(mailboxService, mailId))
                .AddOption("2", new ToggleMarkAction(mailboxService, mailId))
                .AddOption("3", new MoveMailAction(mailboxService, mailId))
                .AddOption("4", new DeleteMailAction(mailboxService, mailId))
                .AddOption("0", new ExitAction("Back"))
                .Build();
        }
    }
}

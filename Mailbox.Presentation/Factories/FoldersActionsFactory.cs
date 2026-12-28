using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Folders;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories
{
    public static class FoldersActionsFactory
    {
        public static Dictionary<string, IMenuAction> Create(IMailboxService mailboxService)
        {
            return new MenuOptions()
                .AddOption("1", new OpenFolderAction(mailboxService))
                .AddOption("2", new CreateFolderAction(mailboxService))
                .AddOption("3", new DeleteFolderAction(mailboxService))
                .AddOption("0", new ExitAction("Back"))
                .Build();
        }
    }
}

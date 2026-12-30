using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Mails;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories
{
    public static class FolderActionsFactory
    {
        public static Dictionary<string, IMenuAction> Create(IMailService mailService, int folderId)
        {
            return new MenuOptions()
                .AddOption("1", new OpenMailAction(mailService, folderId))
                .AddOption("0", new ExitAction("Back"))
                .Build();
        }
    }
}

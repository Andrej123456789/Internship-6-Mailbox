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
    public static class MailActionsFactory
    {
        public static Dictionary<string, IMenuAction> Create(IMailService mailService, IFolderService folderService, int entryId)
        {
            return new MenuOptions()
                .AddOption("1", new ReplyAction(mailService, entryId))
                .AddOption("2", new ToggleMarkAction(mailService, entryId))
                .AddOption("3", new MoveMailAction(mailService, folderService, entryId))
                .AddOption("4", new DeleteMailAction(mailService, entryId))
                .AddOption("0", new ExitAction("Back"))
                .Build();
        }
    }
}

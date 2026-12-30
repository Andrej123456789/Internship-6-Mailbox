using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Folders;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories
{
    public static class FoldersActionsFactory
    {
        public static Dictionary<string, IMenuAction> Create(IFolderService folderService)
        {
            return new MenuOptions()
                .AddOption("1", new OpenFolderAction(folderService))
                .AddOption("2", new CreateFolderAction(folderService))
                .AddOption("3", new DeleteFolderAction(folderService))
                .AddOption("0", new ExitAction("Back"))
                .Build();
        }
    }
}

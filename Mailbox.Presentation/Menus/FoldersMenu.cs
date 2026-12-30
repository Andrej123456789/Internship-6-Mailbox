using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    public class FoldersMenu : BaseMenu
    {
        private readonly IFolderService _folderService;

        public FoldersMenu(IFolderService folderService)
        {
            _folderService = folderService;
        }

        protected override string Title => "My mails";

        protected override void ShowContent()
        {
            throw new NotImplementedException();
        }

        protected override Dictionary<string, IMenuAction> BuildOptions() =>
            FoldersActionsFactory.Create(_folderService);
    }
}

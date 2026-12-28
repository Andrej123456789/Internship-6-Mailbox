using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    public class FolderMenu : BaseMenu
    {
        private readonly IMailboxService _mailboxService;
        private readonly int _folderId;

        public FolderMenu(IMailboxService mailboxService, int folderId)
        {
            _mailboxService = mailboxService;
            _folderId = folderId;
        }

        protected override string Title => "Folder";

        protected override Dictionary<string, IMenuAction> BuildOptions() =>
            FolderActionsFactory.Create(_mailboxService, _folderId);
    }
}

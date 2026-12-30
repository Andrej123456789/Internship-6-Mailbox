using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    public class FolderMenu : BaseMenu
    {
        private readonly IMailService _mailService;
        private readonly int _folderId;

        public FolderMenu(IMailService mailService, int folderId)
        {
            _mailService = mailService;
            _folderId = folderId;
        }

        protected override string Title => "Folder";

        protected override void ShowContent()
        {
            throw new NotImplementedException();
        }

        protected override Dictionary<string, IMenuAction> BuildOptions() =>
            FolderActionsFactory.Create(_mailService, _folderId);
    }
}

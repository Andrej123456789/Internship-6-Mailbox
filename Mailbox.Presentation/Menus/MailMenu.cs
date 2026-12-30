using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    public class MailMenu : BaseMenu
    {
        private readonly IMailService _mailService;
        private readonly IFolderService _folderService;
        private readonly int _entryId;

        public MailMenu(IMailService mailService, IFolderService folderService, int entryId)
        {
            _mailService = mailService;
            _folderService = folderService;
            _entryId = entryId;
        }

        protected override string Title => "Mail";

        protected override void ShowContent()
        {
            throw new NotImplementedException();
        }

        protected override Dictionary<string, IMenuAction> BuildOptions() =>
            MailActionsFactory.Create(_mailService, _folderService, _entryId);
    }
}

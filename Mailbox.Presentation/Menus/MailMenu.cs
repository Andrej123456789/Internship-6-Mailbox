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
        private readonly int _mailId;

        public MailMenu(IMailService mailService, IFolderService folderService, int mailId)
        {
            _mailService = mailService;
            _folderService = folderService;
            _mailId = mailId;
        }

        protected override string Title => "Mail";

        protected override Dictionary<string, IMenuAction> BuildOptions() =>
            MailActionsFactory.Create(_mailService, _folderService, _mailId);
    }
}

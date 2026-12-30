using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Mails
{
    public class MoveMailAction : IMenuAction
    {
        private readonly IMailService _mailService;
        private readonly IFolderService _folderService;
        private readonly int _entryId;

        public MoveMailAction(IMailService mailService, IFolderService folderService, int entryId)
        {
            _mailService = mailService;
            _folderService = folderService;
            _entryId = entryId;
        }

        public string Description => "Move to folder";

        public bool Execute()
        {
            return false;
        }
    }
}

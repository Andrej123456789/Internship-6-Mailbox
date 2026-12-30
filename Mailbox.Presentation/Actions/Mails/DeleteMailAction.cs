using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Mails
{
    public class DeleteMailAction : IMenuAction
    {
        private readonly IMailService _mailService;
        private readonly int _entryId;

        public DeleteMailAction(IMailService mailService, int entryId)
        {
            _mailService = mailService;
            _entryId = entryId;
        }

        public string Description => "Delete";

        public bool Execute()
        {
            return false;
        }
    }
}

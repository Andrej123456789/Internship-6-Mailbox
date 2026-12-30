using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Data.Entities;
using Mailbox.Domain.Interfaces.Repositories;
using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Validation;

namespace Mailbox.Domain.Services
{
    internal sealed class MailService : IMailService
    {
        private readonly IMailRepository _mailRepository;
        private readonly IMailboxEntryRepository _mailboxEntryRepository;
        private readonly IFolderRepository _folderRepository;
        private readonly IUserRepository _userRepository;
        private readonly IAuthService _authService;

        public MailService(
            IMailRepository mailRepository,
            IMailboxEntryRepository mailboxEntryRepository,
            IFolderRepository folderRepository,
            IUserRepository userRepository,
            IAuthService authService)
        {
            _mailRepository = mailRepository;
            _mailboxEntryRepository = mailboxEntryRepository;
            _folderRepository = folderRepository;
            _userRepository = userRepository;
            _authService = authService;
        }

        public IEnumerable<MailboxEntry> GetMails(int folderId)
        {
            throw new NotImplementedException();
        }

        public MailboxEntry? OpenMail(int entryId)
        {
            throw new NotImplementedException();
        }

        public ResponseResult ValidateRecipients(IEnumerable<string> recipientEmails)
        {
            throw new NotImplementedException();
        }

        public ResponseResult SendMail(IEnumerable<string> recipientEmails, string subject, string body)
        {
            throw new NotImplementedException();
        }

        public ResponseResult Reply(int entryId, string body)
        {
            throw new NotImplementedException();
        }

        public ResponseResult ToggleStar(int entryId)
        {
            throw new NotImplementedException();
        }

        public ResponseResult MoveMail(int entryId, int folderId)
        {
            throw new NotImplementedException();
        }

        public ResponseResult DeleteMail(int entryId)
        {
            throw new NotImplementedException();
        }
    }
}

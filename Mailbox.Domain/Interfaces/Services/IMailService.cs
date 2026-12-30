using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Data.Entities;
using Mailbox.Domain.Validation;

namespace Mailbox.Domain.Interfaces.Services
{
    public interface IMailService
    {
        IEnumerable<MailboxEntry> GetMails(int folderId);
        MailboxEntry? OpenMail(int entryId);
        ResponseResult ValidateRecipients(IEnumerable<string> recipientEmails);
        ResponseResult SendMail(IEnumerable<string> recipientEmails, string subject, string body);
        ResponseResult Reply(int entryId, string body);
        ResponseResult ToggleStar(int entryId);
        ResponseResult MoveMail(int entryId, int folderId);
        ResponseResult DeleteMail(int entryId);
    }
}

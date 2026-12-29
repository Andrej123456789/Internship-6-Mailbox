using Mailbox.Data.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mailbox.Data.Entities
{
    public class User : BaseEntity
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public UserRole Role { get; set; } = UserRole.User;

        public ICollection<Folder> Folders { get; set; } = [];
        public ICollection<Mail> SentMails { get; set; } = [];
        public ICollection<MailRecipient> ReceivedMails { get; set; } = [];
    }
}

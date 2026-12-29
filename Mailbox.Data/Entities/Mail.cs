using System;
using System.Collections.Generic;
using System.Text;

namespace Mailbox.Data.Entities
{
    public class Mail : BaseEntity
    {
        public int SenderId { get; set; }
        public int? ReplyToMailId { get; set; }
        public string Subject { get; set; } = null!;
        public string Body { get; set; } = null!;
        public DateTime SentAt { get; set; }

        public User Sender { get; set; } = null!;
        public Mail? ReplyTo { get; set; }
        public ICollection<Mail> Replies { get; set; } = [];
        public ICollection<MailRecipient> Recipients { get; set; } = [];
        public ICollection<MailboxEntry> Entries { get; set; } = [];
    }
}

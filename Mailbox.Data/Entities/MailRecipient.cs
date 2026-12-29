using System;
using System.Collections.Generic;
using System.Text;

namespace Mailbox.Data.Entities
{
    public class MailRecipient : BaseEntity
    {
        public int MailId { get; set; }
        public int RecipientId { get; set; }

        public Mail Mail { get; set; } = null!;
        public User Recipient { get; set; } = null!;
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Mailbox.Data.Entities
{
    public class MailboxEntry : BaseEntity
    {
        public int MailId { get; set; }
        public int FolderId { get; set; }
        public bool IsRead { get; set; }
        public bool IsStarred { get; set; }

        public Mail Mail { get; set; } = null!;
        public Folder Folder { get; set; } = null!;
    }
}

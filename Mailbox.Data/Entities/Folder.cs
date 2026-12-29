using Mailbox.Data.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mailbox.Data.Entities
{
    public class Folder : BaseEntity
    {
        public int UserId { get; set; }
        public string Name { get; set; } = null!;
        public FolderType Type { get; set; } = FolderType.Custom;

        public User User { get; set; } = null!;
        public ICollection<MailboxEntry> Entries { get; set; } = [];
    }
}

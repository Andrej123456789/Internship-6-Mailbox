using System;
using System.Collections.Generic;
using System.Text;

namespace Mailbox.Data.Constants
{
    public static class EntityConstraints
    {
        public const int UserFullNameMaxLength = 100;
        public const int UserEmailMaxLength = 250;
        public const int UserPasswordMinLength = 8;
        public const int UserPasswordMaxLength = 20;
        public const int UserRoleMaxLength = 20;

        public const int FolderNameMaxLength = 50;
        public const int FolderTypeMaxLength = 20;

        public const int MailSubjectMaxLength = 200;
    }
}

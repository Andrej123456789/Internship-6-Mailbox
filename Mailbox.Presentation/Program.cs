using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Factories;

namespace Mailbox.Presentation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var mailboxAuthService = DbContext.CreateMailboxAuthService();
            var mailboxService = DbContext.CreateMailboxService();

            MenuFactory.Initialize(mailboxAuthService, mailboxService);
            MenuFactory.CreateAuthMenu().Run();
        }
    }
}

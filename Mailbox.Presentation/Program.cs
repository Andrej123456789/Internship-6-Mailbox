using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Factories;
using Mailbox.Presentation.Factories;

namespace Mailbox.Presentation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var authService = DbContext.CreateAuthService();
            var folderService = DbContext.CreateFolderService(authService);
            var mailService = DbContext.CreateMailService(authService);
            var userService = DbContext.CreateUserService(authService);

            MenuFactory.Initialize(authService, folderService, mailService, userService);
            MenuFactory.CreateAuthMenu().Run();
        }
    }
}

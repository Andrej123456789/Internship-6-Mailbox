using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Enums;

namespace Mailbox.Presentation.Helpers
{
    public static class FolderCommandParser
    {
        public const string CreateCommand = "stvori mapu";
        public const string DeleteCommand = "izbriši mapu";

        public static bool TryParse(string input, out FolderCommandType type, out string folderName)
        {
            throw new NotImplementedException();
        }
    }
}

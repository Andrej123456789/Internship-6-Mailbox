using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions
{
    public class ExitAction : IMenuAction
    {
        public ExitAction(string description = "Exit")
        {
            Description = description;
        }

        public string Description { get; }
        public bool Execute() => true;
    }
}

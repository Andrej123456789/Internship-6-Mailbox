using System;
using System.Collections.Generic;
using System.Text;

namespace Mailbox.Presentation.Interfaces
{
    public interface IMenuAction
    {
        string Description { get; }
        bool Execute();
    }
}

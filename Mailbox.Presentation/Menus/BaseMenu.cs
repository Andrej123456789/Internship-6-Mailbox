using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    public abstract class BaseMenu
    {
        protected abstract string Title { get; }
        protected abstract Dictionary<string, IMenuAction> BuildOptions();

        protected virtual void ShowContent() { }

        public void Run()
        {
            var options = BuildOptions();

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== {Title} ===");
                ShowContent();

                foreach (var (key, action) in options)
                {
                    Console.WriteLine($"{key} - {action.Description}");
                }

                var choice = Reader.ReadInput("Select an option: ");

                if (!options.TryGetValue(choice, out var selectedAction))
                {
                    Writer.Error($"Invalid option {choice}");
                    Reader.PressAnyKey();

                    continue;
                }

                if (selectedAction.Execute())
                {
                    return;
                }
            }
        }
    }
}

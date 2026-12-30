using System;
using System.Collections.Generic;
using System.Text;

namespace Mailbox.Presentation.Helpers
{
    public static class Reader
    {
        public const string ExitCommand = "/exit";

        public static string ReadInput(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine()?.Trim() ?? "";
        }

        public static int? ReadInt(string prompt)
        {
            var input = ReadInput(prompt);
            return int.TryParse(input, out var result) ? result : null;
        }

        public static bool Confirm(string prompt)
        {
            var input = ReadInput($"{prompt} (y/n): ");
            return input.Equals("y", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsExitCommand(string input)
        {
            return input.Equals(ExitCommand, StringComparison.OrdinalIgnoreCase);
        }

        public static string? ReadMultiline(string prompt)
        {
            throw new NotImplementedException();
        }

        public static void PressAnyKey()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey(intercept: true);
        }
    }
}

using MediaDevices;
using MediaManager.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaManager.Menu
{
    internal class MenuManager
    {
        private readonly ILogger log;
        private readonly IEnumerable<IMenuCommand> commandsSource;
        private readonly Dictionary<string, IMenuCommand> _commands;
        private bool _running = true;

        public MenuManager(ILogger logger, IEnumerable<IMenuCommand> commands)
        {
            log = logger ?? throw new ArgumentNullException(nameof(logger));
            commandsSource = commands ?? throw new ArgumentNullException(nameof(commands));

            _commands = new Dictionary<string, IMenuCommand>(StringComparer.OrdinalIgnoreCase);

            foreach (IMenuCommand command in commandsSource)
            {
                if (_commands.ContainsKey(command.Key))
                    throw new InvalidOperationException($"Duplicate menu key detected: '{command.Key}' is already in use.");

                _commands[command.Key] = command;
            }

            _commands.GetValueOrDefault("4").Execute();
        }

        public void Run()
        {
            PrintWithDelay("The art of storage is the science of peace. . . . .  \n\r\r\r\r\r\r\r\r\r\r\r"); // start up message

            while (_running)
            {
                Console.Clear();
                PrintHeader();
                PrintMenu();

                Console.Write("\nSelect an option: ");
                string? input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    PrintError("Input cannot be empty.");
                    WaitForUser();
                    continue;
                }

                if (_commands.TryGetValue(input, out IMenuCommand? command))
                {
                    try
                    {
                        command.Execute();
                    }
                    catch (Exception ex)
                    {
                        PrintError($"Unhandled error: {ex.Message}");
                    }
                }
                else
                {
                    PrintError("Invalid selection.");
                }

                WaitForUser();
            }
        }

        public void Stop() => _running = false;

        private static void PrintHeader()
        {
            Console.WriteLine("==================================");
            Console.WriteLine("         MEDIA MANAGER CLI        ");
            Console.WriteLine("==================================\n");
        }

        private void PrintMenu()
        {
            foreach (IMenuCommand command in _commands.Values)
                Console.WriteLine($"{command.Key}. {command.Description}");
        }

        private static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[Error] {message}");
            Console.ResetColor();
        }

        private void WaitForUser()
        {
            // Clear any leftover key presses from the input buffer to prevent buffer overflow
            while (Console.KeyAvailable)
                Console.ReadKey(intercept: true);

            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey(intercept: true);
        }

        private void PrintWithDelay(string text, int delayMs = 50)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                Task.Delay(delayMs).Wait();
            }
            Console.WriteLine();
        }
    }
}

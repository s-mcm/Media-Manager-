
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaManager.Menu.Commands
{
    public class CommandExit : IMenuCommand
    {
        public string Key => "0";
        public string Description => "Exit";

        public void Execute()
        {
            Console.WriteLine("Exiting...");
            Environment.Exit(0);
        }
    }
}

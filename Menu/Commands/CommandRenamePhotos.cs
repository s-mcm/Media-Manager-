using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaManager.Menu.Commands
{
    public class CommandRenamePhotos : IMenuCommand
    {
        public string Key => "3";
        public string Description => "Rename photos";

        public void Execute()
        {
            Console.WriteLine("Starting rename photos...");
            // TODO: Implement duplicate detection logic
        }
    }
}

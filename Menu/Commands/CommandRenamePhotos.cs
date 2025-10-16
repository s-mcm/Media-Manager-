using MediaManager.Logging;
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

        private readonly PhotoRenamer _renamer;

        public CommandRenamePhotos(ILogger logger)
        {
            _renamer = new PhotoRenamer("", logger);
        }

        public void Execute()
        {
            Console.WriteLine("Starting rename photos...");

            _renamer.Run();
        }
    }
}

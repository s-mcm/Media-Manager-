using MediaManager.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaManager.Menu.Commands
{
    public class CommandCompareDuplicateFolder : IMenuCommand
    {
        public string Key => "2";
        public string Description => "Compare two folders";

        private readonly FolderComparer _compare;

        public CommandCompareDuplicateFolder(ILogger logger)
        {
            _compare = new FolderComparer(logger);
        }

        public void Execute()
        {
            Console.WriteLine("Comparing folders...");

            _compare.Run();
        }
    }
}

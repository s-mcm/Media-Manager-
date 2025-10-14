using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaManager.Menu.Commands
{
    public class CommandDownloadFromIPhone : IMenuCommand
    {
        public string Key => "1";
        public string Description => "Download from iPhone";

        public void Execute()
        {
            Console.WriteLine("Starting iPhone download process...");
            // TODO: Implement MTP logic safely
        }
    }
}

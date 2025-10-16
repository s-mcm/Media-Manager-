using MediaManager.Logging;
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

        private readonly iPhoneManager _manager;

        public CommandDownloadFromIPhone(ILogger logger)
        {
            _manager = new iPhoneManager(logger);
        }

        public void Execute()
        {
            Console.WriteLine("Starting iPhone download process...");

            _manager.Run();
        }
    }
}

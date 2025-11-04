using MediaManager.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaManager.Menu.Commands
{
    internal class CommandTimestampAssigner : IMenuCommand
    {
        public string Key => "4";
        public string Description => "Hybrid Timestamp Assigner";

        private readonly HybridTimestampAssigner _assigner;

        public CommandTimestampAssigner(ILogger logger)
        {
            _assigner = new HybridTimestampAssigner(logger);
        }

        public void Execute()
        {
            Console.WriteLine("Starting timestamp assigner...");

            _assigner.Run();
        }
    }
}

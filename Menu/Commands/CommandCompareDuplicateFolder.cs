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

        public void Execute()
        {
            Console.WriteLine("Comparing folders...");
            // TODO: Implement folder diff logic
        }
    }
}

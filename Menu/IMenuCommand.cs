using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaManager.Menu
{
    public interface IMenuCommand
    {
        string Key { get; }
        string Description { get; }
        void Execute();
    }
}

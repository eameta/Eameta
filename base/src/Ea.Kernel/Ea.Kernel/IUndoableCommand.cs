using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public interface IUndoableCommand: ICommand
    {
        /// <summary>
        /// 
        /// </summary>
        void Undo();
    }
}

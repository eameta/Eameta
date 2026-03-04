using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Ea.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    sealed class FileMoveCommand: AbstractUndoableCommand
    {
        private readonly string @from;
        private readonly string to;
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        public FileMoveCommand(string @from, string to)
        {
            this.@from = @from;
            this.to = to;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            File.Move(@from, to);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Undo()
        {
            File.Move(to, @from);
        }
    }
}

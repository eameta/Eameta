namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractUndoableCommand : AbstractCommand, IUndoableCommand
    {
        /// <summary>
        /// 
        /// </summary>
        void IUndoableCommand.Undo()
        {
            Undo();
        }

        /// <summary>
        /// 
        /// </summary>
        protected abstract void Undo();
    }
}
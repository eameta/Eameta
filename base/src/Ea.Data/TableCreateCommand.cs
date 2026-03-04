using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class TableCreateCommand : AbstractUndoableCommand
    {
        private string entityName;
        private Entity entity;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        public TableCreateCommand(string entityName)
        {
            this.entityName = entityName;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            entity = Service<IEntityService>().Get(entityName);
            SchemaUtil.CreateTable(RunningContext, entity);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Undo()
        {
            if (entity != null)
            {
                SchemaUtil.DeleteTable(RunningContext, entity);
            }
        }
    }
}

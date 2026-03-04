using System;
using System.Data;

namespace Ea.Data.Importable.Source
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class ImportPlanSourceAccessObjectFactory : IActuatorFactory
    {
        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get { return typeof(ImportPlanSourceAccessObject); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="subkey"></param>
        /// <param name="startTransaction"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        public object Create(IRunningContext runningContext, object subkey, bool startTransaction, out ITransaction transaction)
        {
            Importion importion = (Importion)runningContext.GetObject(Importion.KEY_IMPORTION);

            ImportPlanSourceAccessObject idsao = new ImportPlanSourceAccessObject(runningContext, importion);
            if (startTransaction)
            {
                transaction = idsao.BeginTransaction(IsolationLevel.ReadUncommitted);
            }
            else
            {
                transaction = null;
            }
            return idsao;
        }
    }
}
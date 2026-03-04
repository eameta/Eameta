using System;

namespace Ea.Data.Importable.Source
{
    /// <summary>
    /// 导入数据的持久化数据层
    /// </summary>
    public sealed class ImportPlanSourcePersistence : SqlitePersistence
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="importPlan"></param>
        /// <param name="filePath"></param>
        /// <param name="initialized"></param>
        public ImportPlanSourcePersistence(IRunningContext runningContext, ImportPlan importPlan, string filePath, bool initialized)
           : base(runningContext, new Entity[] { importPlan.Source.CreateDataEntity() }, false, true, filePath)
        {
            ImportPlan = importPlan;
        }

        /// <summary>
        /// 
        /// </summary>
        public ImportPlan ImportPlan
        {
            get;
        }
    }
}
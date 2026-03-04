using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Expressive;

namespace Ea.Data.Triggering
{
    /// <summary>
    /// 
    /// </summary>
    public interface IDataTrigger
    {
        /// <summary>
        /// 标识
        /// </summary>
        Comb Id { get; }

        /// <summary>
        /// 数据表
        /// </summary>
        string EntityName { get; }

        /// <summary>
        /// 数据状态
        /// </summary>
        DataStatus DataStatus { get; }

        /// <summary>
        /// 触发时机
        /// </summary>
        DataTriggerStage Stage { get; }

        /// <summary>
        /// 来源主模型
        /// </summary>
        IPrimaryMetaModel SourceMetaModel
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string GetDesigningDisplayName(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string GetDesigningComment(IRunningContext runningContext);

        /// <summary>
        /// 触发
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        void Trigger(IRunningContext runningContext, Edata data);
    }
}

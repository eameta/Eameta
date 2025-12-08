using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Interactive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBfieldIntercomputationSource : IMetaModel
    {
        /// <summary>
        /// 来源数据源前缀
        /// </summary>
        string SourceSourcePrefix { get; }

        /// <summary>
        /// 来源表
        /// </summary>
        Bentity SourceBentity { get; }

        /// <summary>
        /// 来源表达式上下文（用于查询或估值来源数据）
        /// </summary>
        ExpressionResource SourceExpressionResource { get; }

        /// <summary>
        /// 尝试获取来源数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        bool TryGetSource(IRunningContext runningContext, Edata current, out Edata source);

        /// <summary>
        /// 处理来源数据查询，加上当前已选数据约束
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <param name="criteria"></param>
        void ProcessSourceCriteria(IRunningContext runningContext, Edata current, ICriteria criteria);

        /// <summary>
        /// 所属字段交互计算
        /// </summary>
        BfieldIntercomputation Intercomputation { get; }

        /// <summary>
        /// 
        /// </summary>
        BfieldIntercomputationItemCollection Items { get; }
    }
}

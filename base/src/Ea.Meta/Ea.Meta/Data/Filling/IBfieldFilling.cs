using System;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 字段装填应实现的接口
    /// </summary>
    public interface IBfieldFilling
    {
        /// <summary>
        /// 唯一标识
        /// </summary>
        Comb Id { get; }

        /// <summary>
        /// 来源字段类型
        /// </summary>
        Type SourceType { get; }

        /// <summary>
        /// 目标字段类型
        /// </summary>
        Type TargetType { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        string GetDisplayName(Kernel kernel);

        /// <summary>
        /// 指定来源字段与指定目标字段是否匹配
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceBfield"></param>
        /// <param name="targetBfield"></param>
        /// <returns></returns>
        bool IsMatch(IRunningContext runningContext, Bfield sourceBfield, Bfield targetBfield);

        /// <summary>
        /// 执行装填
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="fillingItem"></param>
        /// <param name="sourceBfield"></param>
        /// <param name="source"></param>
        /// <param name="targetBfield"></param>
        /// <param name="target"></param>
        void Fill(IRunningContext runningContext, ExpressionContext expressionContext, BfieldToBfieldFillingItem fillingItem, Bfield sourceBfield, Edata source, Bfield targetBfield, Edata target);
    }
}

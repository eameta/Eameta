using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Expressive;

namespace Ea.Data.Filling.Field
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("02588a03-4c17-42a7-ba34-e2de551174e9")] //038a5802174ca742ba34e2de551174e9
    public sealed class BiciteBfieldToSiciteBfield : AbstractBfieldFilling<AbstractBiciteBfield, AbstractSiciteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceBfield"></param>
        /// <param name="targetBfield"></param>
        /// <returns></returns>
        protected override bool IsMatch(IRunningContext runningContext, AbstractBiciteBfield sourceBfield, AbstractSiciteBfield targetBfield)
        {
            EntityBicite sourceBicite = sourceBfield.EntityBicite;
            EntitySicite targetSicite = targetBfield.EntitySicite;
            return sourceBicite.IsCompatible(targetSicite);
        }

        /// <summary>
        /// 数据转换装填
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="fillingItem"></param>
        /// <param name="sourceBfield"></param>
        /// <param name="sourceName"></param>
        /// <param name="sourceData"></param>
        /// <param name="targetBfield"></param>
        /// <param name="targetName"></param>
        /// <param name="targetData"></param>
        protected override void Fill(IRunningContext runningContext, ExpressionContext expressionContext, BfieldToBfieldFillingItem fillingItem, AbstractBiciteBfield sourceBfield, string sourceName, Edata sourceData, AbstractSiciteBfield targetBfield, string targetName, Edata targetData)
        {
            targetData.SetDataKey(targetBfield.EntitySicite, sourceData.GetDataKey(sourceBfield.EntityBicite));
        }
    }
}

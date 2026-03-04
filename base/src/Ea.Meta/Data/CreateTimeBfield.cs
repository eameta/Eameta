using System;
using System.Runtime.InteropServices;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 创建时间
    /// </summary>
    [Bfield(BfieldCategory.Auto, IsExclusive = true)]
    [XmlSerializable]
    [GuidAttribute("e0d57403-7b30-4e29-8d1f-b2cb36084303")] //0374d5e0307b294e8d1fb2cb36084303
    public sealed class CreateTimeBfield : AbstractSystemDateTimeBfield
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override bool GetIsInputable(IRunningContext runningContext)
        {
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="data"></param>
        /// <param name="initials"></param>
        protected override void FillInitialValue(IRunningContext runningContext, ExpressionContext expressionContext, Edata data, IDataIsland initials = null)
        {
            data[EntityFieldName] = DateTimeUtil.Round(runningContext.StartingTime);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void FillOnAdd(IRunningContext runningContext, Edata data)
        {
            data[EntityFieldName] = DateTimeUtil.Round(runningContext.StartingTime);
        }
    }
}
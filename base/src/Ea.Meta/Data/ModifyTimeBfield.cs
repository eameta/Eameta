using System;
using System.Runtime.InteropServices;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Auto, IsExclusive = true)]
    [XmlSerializable]
    [GuidAttribute("99d77403-6817-4686-ad42-88c6a230f02f")] //0374d79917688646ad4288c6a230f02f
    public sealed class ModifyTimeBfield : AbstractSystemDateTimeBfield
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
        /// <param name="data"></param>
        protected override void FillOnModify(IRunningContext runningContext, Edata data)
        {
            data[EntityFieldName] = DateTimeUtil.Round(runningContext.StartingTime);
        }
    }
}
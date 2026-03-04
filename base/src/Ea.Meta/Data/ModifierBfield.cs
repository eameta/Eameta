using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Ea.Authorization;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Auto, IsExclusive = true)]
    [XmlSerializable]
    [GuidAttribute("98d77403-90c7-44c2-8a68-3b721a97cef0")] //0374d798c790c2448a683b721a97cef0
    public sealed class ModifierBfield : AbstractUserBfield, IAutoBfield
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
            data.SetDataKey(EntityBicite, Principal.Current.Identity.UserKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void FillOnAdd(IRunningContext runningContext, Edata data)
        {
            data.SetDataKey(EntityBicite, Principal.Current.Identity.UserKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void FillOnModify(IRunningContext runningContext, Edata data)
        {
            data.SetDataKey(EntityBicite, Principal.Current.Identity.UserKey);
        }
    }
}

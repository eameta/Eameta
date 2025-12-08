using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Inner;
using Ea.Data.Island;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 调用公式计算
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("29758b03-1e82-40e4-aca8-0327a1e275fd")] //038b7529821ee440aca80327a1e275fd
    public sealed class InvokeFormulaeFillingItem: BentityFillingItem
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        /// <param name="settings"></param>
        protected override void Fill(IRunningContext runningContext, ExpressionContext expressionContext, string targetName, FillingSettings settings)
        {
            BentityInnercomputingBundle intercomputingBundle;
            if (!runningContext.Service<IInnercomputingService>().TryGet(Parent.TargetBentity.EntityName, out intercomputingBundle))
            {
                return;
            }

            Edata data = expressionContext.VariableSources.Get<Edata>(runningContext, Parent.TargetSourcePrefix);
            intercomputingBundle.ExecuteFormulae(runningContext, data);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        protected override void Empty(IRunningContext runningContext, ExpressionContext expressionContext, string targetName)
        {
        }
    }
}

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
    /// 调用交互计算
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("257e8b03-8cc6-4121-91d6-8769ef99f531")] //038b7e25c68c214191d68769ef99f531
    public sealed class InvokeIntercomputionsFillingItem: BentityFillingItem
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
            intercomputingBundle.ExecuteIntercomputions(runningContext, data, settings);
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

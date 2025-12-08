using System.Collections.Generic;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Command;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Acting
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [UsualMetaModel]
    [GuidAttribute("9dd77403-5de6-46ea-824c-c3a21d757a3e")] //0374d79de65dea46824cc3a21d757a3e
    public sealed class EdataDeletingAction : AbstractExistedEdataAction
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        protected override void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            expressionContext = new ExpressionContext(expressionContext, ExpressionResource);
            ICollection<Edata> targets = GetMultiple(runningContext, expressionContext);
            int index = 0;
            foreach (Edata target in targets)
            {
                ExpressionContext each = new ExpressionContext(expressionContext, ExpressionResource);
                each.VariableSources.Set(TargetDataItemResource.GlobalName, target);
                each.Parameters.Set(TargetTotalCount.GlobalName, targets.Count);
                each.Parameters.Set(TargetIndex.GlobalName, index);

                EdataDeleteCommand.Execute(runningContext, target.DataKey);
                index++;

                ExecuteChildrenImpl(runningContext, each);
            }
        }
    }
}
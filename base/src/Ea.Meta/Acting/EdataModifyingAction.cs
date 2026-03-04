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
    [GuidAttribute("9ed77403-2814-4a8e-be45-993d61e53a07")] //0374d79e14288e4abe45993d61e53a07
    public sealed class EdataModifyingAction : AbstractExistedEdataAction
    {
        private EdataModifyingActionFilling filling;

        /// <summary>
        /// 
        /// </summary>
        public EdataModifyingActionFilling Filling
        {
            get { return filling ??= new() { Parent = this }; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                filling = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeSelf(IRunningContext runningContext)
        {
            base.InitializeSelf(runningContext);
            if (Filling != null)
            {
                Filling.EnsureInitialized(runningContext);
            }
        }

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

                if (Filling != null && !Filling.IsEmpty)
                {
                    each.VariableSources.Set(TargetDataItemResource.GlobalName, target);
                    each.Parameters.Set(TargetTotalCount.GlobalName, targets.Count);
                    each.Parameters.Set(TargetIndex.GlobalName, index);
                    Filling.Fill(runningContext, each);
                }

                EdataModifyCommand.Execute(runningContext, target.DataKey);

                index++;

                ExecuteChildrenImpl(runningContext, each);
            }
        }
    }
}
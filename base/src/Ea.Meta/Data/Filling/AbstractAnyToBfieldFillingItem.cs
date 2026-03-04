using System;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractAnyToBfieldFillingItem : BentityFillingItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string TargetBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bfield TargetBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            TargetBfield = Parent.TargetBentity.Get(TargetBfieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        protected override void Empty(IRunningContext runningContext, ExpressionContext expressionContext, string targetName)
        {
            Edata target = expressionContext.VariableSources.Get<Edata>(runningContext, targetName);
            TargetBfield.Empty(target);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            if (string.IsNullOrEmpty(ModelComment))
            {
                return $"→ {TargetBfield.GetDesigningDisplayName(runningContext)}";
            }
            else
            {
                return $"→ {TargetBfield.GetDesigningDisplayName(runningContext)} | {ModelComment}";
            }
        }
    }
}
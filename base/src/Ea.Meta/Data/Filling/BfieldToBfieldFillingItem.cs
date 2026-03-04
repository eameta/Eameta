using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("c9d57403-6dba-4e76-b83d-248d1d71e9d6")] //0374d5c9ba6d764eb83d248d1d71e9d6
    public sealed class BfieldToBfieldFillingItem : AbstractBfieldToBfieldFillingItem
    {
        /// <summary>
        /// 字段装填模型
        /// </summary>
        [XmlIgnore]
        public IBfieldFilling BfieldFilling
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
            BfieldFilling = BfieldFillingManager.GetInstance(runningContext.Kernel).Get(BfieldFillingId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        /// <param name="settings"></param>
        protected override void Fill(IRunningContext runningContext, ExpressionContext expressionContext, string targetName, FillingSettings settings)
        {
            Edata sourceData;
            if (!TryGetSingleSource(runningContext, expressionContext, out sourceData))
            {
                return;
            }

            // 直接查询数据作为数据源的情况
            if (SourceDataItemResource != null)
            {
                expressionContext = new ExpressionContext(expressionContext, ExpressionResource);
                expressionContext.VariableSources.Set(SourceGlobalName, sourceData);
            }
            BfieldFilling.Fill(runningContext, expressionContext, this,
                SourceBfield, sourceData,
                TargetBfield, expressionContext.VariableSources.Get<Edata>(runningContext, targetName));
        }
    }
}

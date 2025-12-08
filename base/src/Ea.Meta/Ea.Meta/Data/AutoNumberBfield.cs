using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.AutoNumerical;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 自动编号字段
    /// </summary>
    [Bfield(BfieldCategory.Normal)]
    [XmlSerializable]
    [GuidAttribute("7fda6c03-d0ed-4678-bb3e-64ed1af0e617")] //036cda7fedd07846bb3e64ed1af0e617
    public sealed class AutoNumberBfield : AbstractTextBfield
    {
        /// <summary>
        /// 模版
        /// </summary>
        public string Pattern
        {
            get;
            set;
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
            base.FillInitialValue(runningContext, expressionContext, data);
            if (!String.IsNullOrEmpty(data.GetString(EntityFieldName)))
            {
                return;
            }

            if (initials != null && !data.DataKey.IsEmpty && initials.TryGet(data.DataKey, out DataIslandData islandData))
            {
                string initialValue = islandData[EntityFieldName] as string;
                if (!string.IsNullOrEmpty(initialValue))
                {
                    // 初始值已存在
                    return;
                }
            }

            AutoNumber autoNumber = runningContext.Service<IAutoNumberService>().Get(Parent.EntityName, Name);
            data[EntityFieldName] = autoNumber.Evaluate(runningContext, data);
        }
    }
}
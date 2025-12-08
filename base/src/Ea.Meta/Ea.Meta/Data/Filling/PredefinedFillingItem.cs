using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 预定义装填
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("cf308403-bf42-47e8-9c40-117a692b63b9")] //038430cf42bfe8479c40117a692b63b9
    public sealed class PredefinedFillingItem: BentityFillingItem
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private DataResourceMapping dataResourceMapping;

        /// <summary>
        /// 
        /// </summary>
        public Comb PredefinedFillingId
        {
            get;
            set;
        }

        /// <summary>
        /// 数据资源映射，将当前表达式上下文转换为预定义装填的表达式上下文
        /// </summary>
        public DataResourceMapping DataResourceMapping
        {
            get
            {
                if (dataResourceMapping == null)
                {
                    dataResourceMapping = new DataResourceMapping();
                    AfterSetDataResourceMapping(dataResourceMapping);
                }
                return dataResourceMapping;
            }
            set
            {
                dataResourceMapping = value;
                if (value != null)
                {
                    AfterSetDataResourceMapping(value);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        private void AfterSetDataResourceMapping(DataResourceMapping value)
        {
            value.PropertyName = nameof(DataResourceMapping);
            value.SetParentMetaModel(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        /// <param name="fillingSettings"></param>
        protected override void Fill(IRunningContext runningContext, ExpressionContext expressionContext, string targetName, FillingSettings fillingSettings)
        {
            if (PredefinedFillingId.IsEmpty)
            {
                return;
            }

            PredefinedFilling predefinedFilling;
            if (!runningContext.Service<IPredefinedFillingService>().TryGet(PredefinedFillingId, out predefinedFilling))
            {
                // 找不到预定义装填
                Logger.Warn($"Not found predefined filling (Id={PredefinedFillingId})");
                return;
            }

            ExpressionContext mappedExpressionContext = ExpressionContext.Create(expressionContext, DataResourceMapping);
            predefinedFilling.Fill(runningContext, mappedExpressionContext, fillingSettings);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        protected override void Empty(IRunningContext runningContext, ExpressionContext expressionContext, string targetName)
        {
            if (PredefinedFillingId.IsEmpty)
            {
                return;
            }

            PredefinedFilling predefinedFilling;
            if (!runningContext.Service<IPredefinedFillingService>().TryGet(PredefinedFillingId, out predefinedFilling))
            {
                return;
            }

            ExpressionContext newExpressionContext = ExpressionContext.Create(expressionContext, DataResourceMapping);
            predefinedFilling.Filling.Fill(runningContext, newExpressionContext);
        }
    }
}

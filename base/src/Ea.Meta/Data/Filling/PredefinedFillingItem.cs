// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Expressive;
using Ea.Meta;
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

        #region 分析模型的依赖情况

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected override (MetaModelDependentLevel Level, IMetaModel Model) ParseDependantImpl(IRunningContext runningContext, IMetaModel targetModel)
        {
            (MetaModelDependentLevel level, IMetaModel model) = base.ParseDependantImpl(runningContext, targetModel);
            if (level == MetaModelDependentLevel.Strong)
            {
                return (level, model);
            }

            // 引用的预定义装填属强依赖：预定义装填被删除后本装填项既不能装填也不能清空，只能删除装填项
            if (targetModel is PredefinedFilling predefinedFilling
                && !PredefinedFillingId.IsEmpty
                && predefinedFilling.Id == PredefinedFillingId)
            {
                return (MetaModelDependentLevel.Strong, this);
            }

            return (level, model);
        }

        #endregion
    }
}

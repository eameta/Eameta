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

using Ea.Data.Filling;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;

namespace Ea.Data.Importable
{
    /// <summary>
    /// 导入模版来源项到字段
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("1a2b3c4d-5e6f-4071-8293-a4b5c6d7e8f9")] //036f5e4d3c2b71048293a4b5c6d7e8f9
    public sealed class ImportPlanSourceItemToBfield : AbstractSuperExpressionToBfield
    {
        private ImportPlanSourceItem item;
        private Expression expression;

        /// <summary>
        /// 
        /// </summary>
        public Comb PlanId
        {
            get;
            set;
        }

        /// <summary>
        /// 来源项标识
        /// </summary>
        public Comb ItemId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override Expression Expression
        {
            get { return expression; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            // 从父链取所属导入模板（装填项 → ImportPlanFilling → ImportPlan）。
            // 不能用 Service<ImportPlanService>().Get(PlanId)：ImportPlanService 加载时是先 Initialize 后注册字典，
            // 此时按 PlanId 取不到（KeyNotFoundException），装填项会被 BentityFilling 当作无效项剔除（界面表现为“批量新增没生成装填项”）。
            ImportPlan plan = Parent == null ? null : Parent.ParentModel as ImportPlan;
            if (plan == null)
            {
                throw new MetaModelException(this, "装填项未关联到导入模板。");
            }

            item = plan.Source.Items.Get(ItemId);
            // 参数名使用数据项资源的全局名称，与运行时（Importion）注入来源列值所用的名称保持一致
            expression = new ParameterExpression(item.DataItemResource.GlobalName);
            base.Initialize(runningContext);
        }

        #region 引用多表和引用单表

        /// <summary>
        /// 引用多表和引用单表
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="island"></param>
        /// <param name="expressionContext"></param>
        /// <param name="target"></param>
        /// <param name="targetCiteBfield"></param>
        /// <param name="sourceValue"></param>
        private void Fill(IRunningContext runningContext, ExpressionContext expressionContext, Edata target, AbstractCiteBfield targetCiteBfield, object sourceValue)
        {
            if (targetCiteBfield is AbstractSiciteBfield)
            {
                Fill(runningContext, expressionContext, target, (AbstractSiciteBfield)targetCiteBfield, (string)sourceValue);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="target"></param>
        /// <param name="targetSiciteBfield"></param>
        /// <param name="sourceValue"></param>
        private void Fill(IRunningContext runningContext, ExpressionContext expressionContext, Edata target, AbstractSiciteBfield targetSiciteBfield, string sourceValue)
        {
            Bentity foreignBentity = targetSiciteBfield.TargetBentity;

            // 多级分类
            if (foreignBentity.Entity.Tree != null)
            {

            }

            // 普通表
        }

        #endregion

        #region 单字段

        /// <summary>
        /// 单字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="target"></param>
        /// <param name="targetFieldBfield"></param>
        /// <param name="sourceValue"></param>
        private void Fill(IRunningContext runningContext, ExpressionContext expressionContext, Edata target, AbstractFieldBfield targetFieldBfield, object sourceValue)
        {
            EntityField entityField = targetFieldBfield.EntityField;
            object value = sourceValue;
            if (entityField.DataType.NetType != sourceValue.GetType())
            {
                value = entityField.DataType.StringToObject(runningContext.Kernel, value.ToString());
            }

            target[entityField.Name] = value;
        }

        #endregion
    }
}
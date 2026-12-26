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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 表达式到字段装填
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("97d77403-af18-4537-b7c9-e48104ac2198")] //0374d79718af3745b7c9e48104ac2198
    public sealed class ExpressionToBfieldFillingItem: AbstractAnyToBfieldFillingItem
    {
        /// <summary>
        /// 
        /// </summary>
        public Expression Expression
        {
            get;
            set;
        }

        /// <summary>
        /// 精确收集表达式读取的目标字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fieldNames"></param>
        protected override void CollectTargetReadFieldNames(IRunningContext runningContext, ICollection<string> fieldNames)
        {
            MergeTargetExpressionFieldNames(runningContext, fieldNames, Expression);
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
            if (Expression == null || Expression.IsEmpty)
            {
                return;
            }

            Edata targetData = expressionContext.VariableSources.Get<Edata>(runningContext, targetName);
            if (TargetBfield is AbstractFieldBfield fieldBfield)
            {
                object result = Expression.Evaluate(runningContext, expressionContext, fieldBfield.EntityField.DataType.NetType);
                targetData[fieldBfield.EntityFieldName] = result;
            }
            else if (TargetBfield is AbstractIdCiteBfield idCiteBfield)
            {
                object result = Expression.Evaluate(runningContext, expressionContext, typeof(object));
                if (result is Comb comb)
                {
                    targetData[idCiteBfield.EntityIdCite.LocalIdFieldName] = comb;
                }
                else
                {
                    targetData.SetDataKey(idCiteBfield.EntityIdCite, (DataKey)result);
                }
            }
            else if (TargetBfield is IntCiteBfield intCiteBfield)
            {
                int result = Expression.Evaluate<int>(runningContext, expressionContext);
                targetData[intCiteBfield.EntityIntCite.LocalIdFieldName] = result;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="results"></param>
        protected override void CollectSourceValuesImpl(IRunningContext runningContext, ExpressionContext expressionContext, PlainDictionary results)
        {
            base.CollectSourceValuesImpl(runningContext, expressionContext, results);

            Expression.ForEach(Expression, expression =>
            {
                if (expression is VariableExpression variable)
                {
                    BentityFilling.CollectValues(runningContext, expressionContext, variable.VariableName.SourcePrefix, results);
                }
                else if (expression is ParameterExpression parameter)
                {
                    BentityFilling.CollectValues(runningContext, expressionContext, parameter.Name, results);
                }
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            string edt = Expression?.GetDisplayPlain(runningContext, ExpressionResource, TargetBfield as AbstractNativeBfield);
            if (string.IsNullOrEmpty(ModelComment))
            {
                return $"{edt} → {TargetBfield.DisplayName.Get(runningContext)}";
            }
            else
            {
                return $"{ModelComment} | {edt} → {TargetBfield.DisplayName.Get(runningContext)}";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            return $"{Expression} → {TargetBfield.GetDesigningDisplayName(runningContext)}";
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

            // 表达式中的字段引用属可断开依赖：调整表达式即可解除
            return Max((level, model), GetExpressionDependant(runningContext, targetModel, ExpressionResource, Expression));
        }

        #endregion
    }
}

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
using System.Runtime.InteropServices;
using System.Collections.Generic;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Confluences.Conversions
{
    /// <summary>
    /// 聚合（Sum/Avg/Min/Max/Count）→ 目标数值字段。
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("d5e8f1a3-f9b2-4ca6-9a7d-8e9f0a1b2c34")]
    public sealed class ConvergingToBfield : AbstractConfluentConversion
    {
        /// <summary>
        /// 聚合方式
        /// </summary>
        public ConvergingType ConvergingType { get; set; } = ConvergingType.Sum;

        /// <summary>
        /// 聚合参数：来源物理列名（Count 时忽略）
        /// </summary>
        public string SourceFieldName { get; set; }

        /// <summary>
        /// 聚合参数：表达式文本（非空时优先于 <see cref="SourceFieldName"/>）
        /// </summary>
        public Expression SourceExpression { get; set; }
        private Expression argument;
        private List<EntityField> sourceFields = new List<EntityField>();

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsConverging
        {
            get { return true; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override string Brief
        {
            get
            {
                string source = Expression.IsNullOrEmpty(this.SourceExpression)
                    ? this.SourceFieldName
                    : this.SourceExpression.ToString();
                return this.ConvergingType + "(" + source + ") → " + this.TargetBfieldName;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InnerInitialize(IRunningContext runningContext)
        {
            if (this.ConvergingType == ConvergingType.Count)
            {
                // 平台的 CountExpression 固定为 COUNT(*)，没有按字段计数的形态
                return;
            }

            if (!Expression.IsNullOrEmpty(this.SourceExpression))
            {
                this.argument = this.SourceExpression;
                return;
            }

            if (string.IsNullOrEmpty(this.SourceFieldName))
            {
                throw new ConfluenceException(
                    $"转换“{this.Key}”使用了聚合 {this.ConvergingType}，但未指定聚合字段或表达式。");
            }

            if (!this.Source.Bentity.Entity.Fields.TryGet(this.SourceFieldName, out EntityField field))
            {
                throw new ConfluenceException(
                    $"表“{this.Source.EntityName}”上不存在字段“{this.SourceFieldName}”。");
            }

            this.sourceFields.Add(field);
            this.argument = new VariableExpression(field.Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        internal override void Emit(ConfluentEmitContext context)
        {
            Expression value;
            switch (this.ConvergingType)
            {
                case ConvergingType.Sum:
                    value = new SumExpression(this.argument);
                    break;
                case ConvergingType.Avg:
                    value = new AvgExpression(this.argument);
                    break;
                case ConvergingType.Min:
                    value = new MinExpression(this.argument);
                    break;
                case ConvergingType.Max:
                    value = new MaxExpression(this.argument);
                    break;
                case ConvergingType.Count:
                    value = new CountExpression();
                    break;
                default:
                    throw new ConfluenceException($"未知的聚合方式：{this.ConvergingType}。");
            }

            this.SetTarget(context, 0, value);
            context.IsConverging = true;
            context.SetAggregation(this.TargetFields[0].Name, this.ConvergingType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal override IList<EntityField> GetSourceFields()
        {
            return this.sourceFields;
        }
    }
}

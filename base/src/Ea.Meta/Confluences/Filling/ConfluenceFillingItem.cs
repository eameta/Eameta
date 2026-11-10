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
using Ea.Data;
using Ea.Data.Filling;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Confluences.Filling
{
    /// <summary>
    /// 汇合数据源装填项：用已定义的汇合数据源填充目标表的一条数据。
    ///
    /// 注意：本装填项写入的是**整条目标数据的多列**（由数据源的转换集合决定），
    /// 而不是 <see cref="AbstractAnyToBfieldFillingItem.TargetBfield"/> 这一列。
    /// TargetBfield 只是给"装填目标影响字段"的依赖分析留一个锚点，请勿据此改成单列写入。
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("e2f4a7b9-53d1-4a08-9b6c-7d8e9f0a1b2c")]
    public sealed class ConfluenceFillingItem : AbstractAnyToBfieldFillingItem
    {
        /// <summary>
        /// 汇合数据源标识
        /// </summary>
        public Comb ConfluentSourceId
        {
            get;
            set;
        }

        /// <summary>
        /// 运行期解析出的数据源
        /// </summary>
        [XmlIgnore]
        public ConfluentSource Source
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

            string entityName = this.Parent.TargetBentity.EntityName;
            Confluence confluence = Confluence.Get(runningContext, entityName);

            if (!confluence.IsValidDefinition)
            {
                throw new ConfluenceException(
                    $"表“{entityName}”的汇合定义无效，无法使用汇合装填项。" + Environment.NewLine + confluence.Messages);
            }

            this.Source = confluence.Sources.Get(this.ConfluentSourceId);
            if (this.Source == null)
            {
                throw new ConfluenceException(
                    $"在表“{entityName}”的汇合定义中找不到标识为“{this.ConfluentSourceId}”的数据源。");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        /// <param name="settings"></param>
        protected override void Fill(
            IRunningContext runningContext,
            ExpressionContext expressionContext,
            string targetName,
            FillingSettings settings)
        {
            if (this.Source == null || this.Source.Conversions.Count == 0)
            {
                return;
            }

            Edata target = expressionContext.VariableSources.Get<Edata>(runningContext, targetName);
            Engine.ConfluentFiller.UpdateSingle(runningContext, this.Source, target);
        }

        /// <summary>
        /// 清空时把本数据源涉及的目标列都清掉（而不是只清 TargetBfield 一列）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        protected override void Empty(
            IRunningContext runningContext,
            ExpressionContext expressionContext,
            string targetName)
        {
            if (this.Source == null)
            {
                base.Empty(runningContext, expressionContext, targetName);
                return;
            }

            Edata target = expressionContext.VariableSources.Get<Edata>(runningContext, targetName);

            foreach (Conversions.AbstractConfluentConversion conversion in this.Source.Conversions)
            {
                string bfieldName = conversion.TargetBfieldName;
                if (string.IsNullOrEmpty(bfieldName) || !this.Parent.TargetBentity.Fields.Contains(bfieldName))
                {
                    continue;
                }

                this.Parent.TargetBentity.Get(bfieldName).Empty(target);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            string sourceName = this.Source != null ? this.Source.Brief : this.ConfluentSourceId.ToString();
            string targetName = this.TargetBfield != null
                ? this.TargetBfield.GetDesigningDisplayName(runningContext)
                : this.TargetBfieldName;

            return "汇合(" + sourceName + ") → " + targetName;
        }
    }
}

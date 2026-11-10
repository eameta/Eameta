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
using Ea.Xml;
using Ea.Expressive;

namespace Ea.Confluences.Conversions
{
    /// <summary>
    /// 整表引用 → 目标引用字段：第一列写来源实体名，第二列写来源主键。
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("f7a0b3c5-b1d4-4ec8-9c9f-0a1b2c3d4e56")]
    public sealed class TableToBfield : AbstractConfluentConversion
    {
        private EntityField idField;

        /// <summary>
        /// 
        /// </summary>
        public override string Brief
        {
            get { return this.Source?.EntityName + " → " + this.TargetBfieldName; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InnerInitialize(IRunningContext runningContext)
        {
            if (this.TargetFields.Count < 2)
            {
                throw new ConfluenceException(
                    $"转换“{this.Key}”写入引用字段，需要目标字段有“实体名 + 标识”两列，"
                    + $"实际只有 {this.TargetFields.Count} 列。");
            }

            Entity entity = this.Source.Bentity.Entity;
            if (!entity.HasIdField)
            {
                throw new ConfluenceException(
                    $"表“{this.Source.EntityName}”没有标识字段，无法作为整表引用。");
            }

            this.idField = entity.Fields[entity.IdFieldName];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        internal override void Emit(ConfluentEmitContext context)
        {
            this.SetTarget(context, 0, ValueExpression.Create(this.Source.EntityName));
            this.SetTarget(context, 1, new VariableExpression(this.idField.Name));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal override IList<EntityField> GetSourceFields()
        {
            return this.idField == null ? new List<EntityField>() : new List<EntityField> { this.idField };
        }
    }
}

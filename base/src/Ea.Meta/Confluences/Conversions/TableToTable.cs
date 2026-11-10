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
    /// 来源主键 → 目标主键（同表或衍生表场景）。
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("a8b1c4d6-c2e5-4fd9-8d0a-1b2c3d4e5f67")]
    public sealed class TableToTable : AbstractConfluentConversion
    {
        private EntityField idField;

        /// <summary>
        /// 
        /// </summary>
        public override string Brief
        {
            get { return this.Source?.EntityName + ".Id → " + this.TargetBfieldName; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InnerInitialize(IRunningContext runningContext)
        {
            Entity entity = this.Source.Bentity.Entity;
            if (!entity.HasIdField)
            {
                throw new ConfluenceException(
                    $"表“{this.Source.EntityName}”没有标识字段，无法映射主键。");
            }

            this.idField = entity.Fields[entity.IdFieldName];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        internal override void Emit(ConfluentEmitContext context)
        {
            this.SetTarget(context, 0, new VariableExpression(this.idField.Name));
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

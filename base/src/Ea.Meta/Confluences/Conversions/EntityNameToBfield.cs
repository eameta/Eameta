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
    /// 常量：来源实体名 → 目标业务字段（只写入目标的第一个物理列）。
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("e6f9a2b4-a0c3-4db7-8b8e-9f0a1b2c3d45")]
    public sealed class EntityNameToBfield : AbstractConfluentConversion
    {
        /// <summary>
        /// 
        /// </summary>
        public override string Brief
        {
            get { return "常量(" + this.Source?.EntityName + ") → " + this.TargetBfieldName; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InnerInitialize(IRunningContext runningContext)
        {
            // 无需额外解析：来源实体名由数据源提供
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        internal override void Emit(ConfluentEmitContext context)
        {
            this.SetTarget(context, 0, ValueExpression.Create(this.Source.EntityName));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal override IList<EntityField> GetSourceFields()
        {
            return new List<EntityField>();
        }
    }
}

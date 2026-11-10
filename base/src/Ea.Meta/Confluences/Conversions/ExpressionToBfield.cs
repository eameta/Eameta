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
    /// 表达式 → 目标业务字段（只写入目标的第一个物理列）。
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c4d7e0f2-e8a1-4b95-8f6c-7d8e9f0a1b23")]
    public sealed class ExpressionToBfield : AbstractConfluentConversion
    {
        /// <summary>
        /// 表达式文本（支持平台表达式语法，可含聚合函数）
        /// </summary>
        public Expression Expression { get; set; }

        /// <summary>
        /// 是否含聚合（配置项，用于分组校验）
        /// </summary>
        public bool Converging { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Ea.Xml.XmlIgnore]
        public override bool IsConverging
        {
            get { return this.Converging; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override string Brief
        {
            get { return this.Expression + " → " + this.TargetBfieldName; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InnerInitialize(IRunningContext runningContext)
        {
            if (Expression.IsNullOrEmpty(this.Expression))
            {
                throw new ConfluenceException($"转换“{this.Key}”未指定表达式。");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        internal override void Emit(ConfluentEmitContext context)
        {
            this.SetTarget(context, 0, this.Expression);

            if (this.Converging)
            {
                context.IsConverging = true;
            }
        }

        /// <summary>
        /// 侦听字段推导：取表达式里与来源表同名的变量所对应的物理列。
        /// 这是保守做法（只识别直接引用的字段），足以覆盖绝大多数配置；
        /// 计算型变量的依赖应由配置者显式补一条 BfieldToBfield 转换。
        /// </summary>
        /// <returns></returns>
        internal override IList<EntityField> GetSourceFields()
        {
            List<EntityField> results = new List<EntityField>();

            if (this.Source == null || this.Source.Bentity == null || this.Expression == null)
            {
                return results;
            }

            foreach (VariableExpression variable in VariableExpression.FindAll(this.Expression))
            {
                if (this.Source.Bentity.Entity.Fields.TryGet(variable.Name, out EntityField field))
                {
                    results.Add(field);
                }
            }

            return results;
        }
    }
}

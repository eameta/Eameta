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
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Confluences.Conversions
{
    /// <summary>
    /// 来源业务字段 → 目标业务字段（按物理列顺序一一配对）。
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("b3c6d9e1-d7f0-4a84-9e5b-6c7d8e9f0a12")]
    public sealed class BfieldToBfield : AbstractConfluentConversion
    {
        /// <summary>
        /// 来源业务字段名
        /// </summary>
        public string SourceBfieldName { get; set; }

        /// <summary>
        /// 来源关系前缀（暂不支持，配置后初始化会明确报错）
        /// </summary>
        public string SourceRelationPrefix { get; set; }
        private Bfield sourceBfield;
        private IList<EntityField> sourceFields;

        /// <summary>
        /// 
        /// </summary>
        public override string Brief
        {
            get { return this.SourceBfieldName + " → " + this.TargetBfieldName; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InnerInitialize(IRunningContext runningContext)
        {
            if (!string.IsNullOrEmpty(this.SourceRelationPrefix))
            {
                // 关系前缀需要 JoinSequence 参与查询构建，第一版未实现；
                // 明确报错，避免"配了但不生效"的静默错误。
                throw new ConfluenceException(
                    $"转换“{this.Key}”配置了来源关系前缀“{this.SourceRelationPrefix}”，当前版本不支持。");
            }

            if (string.IsNullOrEmpty(this.SourceBfieldName))
            {
                throw new ConfluenceException($"转换“{this.Key}”未指定来源字段。");
            }

            this.sourceBfield = this.Source.Bentity.Get(this.SourceBfieldName);
            this.sourceFields = this.sourceBfield.EntityFields;

            if (this.sourceFields == null || this.sourceFields.Count == 0)
            {
                throw new ConfluenceException(
                    $"来源字段“{this.SourceBfieldName}”没有对应的物理列。");
            }

            if (this.sourceFields.Count != this.TargetFields.Count)
            {
                throw new ConfluenceException(
                    $"来源字段“{this.SourceBfieldName}”({this.sourceFields.Count} 列) 与目标字段"
                    + $"“{this.TargetBfieldName}”({this.TargetFields.Count} 列) 的物理列数量不一致。");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        internal override void Emit(ConfluentEmitContext context)
        {
            for (int i = 0; i < this.TargetFields.Count; i++)
            {
                this.SetTarget(context, i, new VariableExpression(this.sourceFields[i].Name));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal override IList<EntityField> GetSourceFields()
        {
            return this.sourceFields ?? new List<EntityField>();
        }
    }
}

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
using Ea.Data;
using Ea.Meta;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Confluences.Conversions
{
    /// <summary>
    /// 汇合转换的基类：一条转换负责把来源表的一个（或一组）值写进目标表的若干物理列。
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    public abstract class AbstractConfluentConversion : SecondaryMetaModelWithCombIdentified
    {
        /// <summary>
        /// 元模型路径段（供设计期定位本子项）
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(ConfluentSource.Conversions), this.Id);
        }

        /// <summary>
        /// 目标业务字段名（Bfield 名）；派生类在 <see cref="Emit"/> 时按它的物理列逐个发射
        /// </summary>
        public string TargetBfieldName { get; set; }

        /// <summary>
        /// 是否作为合并基准项（决定摘要收敛时的分组列）
        /// </summary>
        public bool IsMergeReference { get; set; }

        /// <summary>
        /// 所属数据源
        /// </summary>
        [XmlIgnore]
        public ConfluentSource Source { get; internal set; }

        /// <summary>
        /// 是否含聚合
        /// </summary>
        [XmlIgnore]
        public virtual bool IsConverging
        {
            get { return false; }
        }

        /// <summary>
        /// 唯一标识（默认取目标字段名）
        /// </summary>
        [XmlIgnore]
        public virtual string Key
        {
            get { return this.TargetBfieldName; }
        }

        /// <summary>
        /// 简介（设计期显示）
        /// </summary>
        [XmlIgnore]
        public virtual string Brief
        {
            get { return this.TargetBfieldName; }
        }

        /// <summary>
        /// 目标字段对应的物理列（由 <see cref="Initialize"/> 解析）
        /// </summary>
        [XmlIgnore]
        protected IList<EntityField> TargetFields { get; private set; }

        /// <summary>
        /// 初始化（由数据源在初始化时调用）
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            if (this.Source == null || this.Source.Confluence == null)
            {
                throw new ConfluenceException("汇合转换未挂接到任何数据源。");
            }

            if (string.IsNullOrEmpty(this.TargetBfieldName))
            {
                throw new ConfluenceException("汇合转换未指定目标字段。");
            }

            Bentity targetBentity = this.Source.Confluence.TargetBentity;
            if (targetBentity == null)
            {
                throw new ConfluenceException("汇合转换所属的汇合定义没有目标表。");
            }

            Bfield targetBfield = targetBentity.Get(this.TargetBfieldName);
            IList<EntityField> targetFields = targetBfield.EntityFields;
            if (targetFields == null || targetFields.Count == 0)
            {
                throw new ConfluenceException(
                    $"目标字段“{this.TargetBfieldName}”没有对应的物理列。");
            }

            this.TargetFields = targetFields;
            this.InnerInitialize(runningContext);
        }

        /// <summary>
        /// 派生类初始化
        /// </summary>
        /// <param name="runningContext"></param>
        protected abstract void InnerInitialize(IRunningContext runningContext);

        /// <summary>
        /// 发射"目标物理列 → 取值表达式"
        /// </summary>
        /// <param name="context"></param>
        internal abstract void Emit(ConfluentEmitContext context);

        /// <summary>
        /// 本转换涉及的来源物理列（用于触发器侦听字段推导）
        /// </summary>
        /// <returns></returns>
        internal abstract IList<EntityField> GetSourceFields();

        /// <summary>
        /// 把第 index 个目标物理列登记到发射上下文
        /// </summary>
        /// <param name="context"></param>
        /// <param name="index"></param>
        /// <param name="expression"></param>
        protected void SetTarget(ConfluentEmitContext context, int index, Expression expression)
        {
            ArgumentValidation.CheckNull(nameof(context), context);

            if (index >= this.TargetFields.Count)
            {
                throw new ConfluenceException(
                    $"转换“{this.Key}”的目标物理列数量不足（需要 {index + 1} 列）。");
            }

            string fieldName = this.TargetFields[index].Name;
            context.Set(fieldName, expression);

            if (this.IsMergeReference)
            {
                context.AddMergeKey(fieldName);
                context.MergeKeyExpressions[fieldName] = expression;
            }
        }
    }
}

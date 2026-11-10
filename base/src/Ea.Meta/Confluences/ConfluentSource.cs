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
using Ea.Data;
using Ea.Meta;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Confluences
{
    /// <summary>
    /// 一个汇合数据源：从某张来源表按时段/条件取数，再按列级转换写入目标表。
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("c7d1e4f6-82a5-4b39-9e0c-1d2f3a4b5c6d")]
    public sealed class ConfluentSource : SecondaryMetaModelWithCombIdentified
    {
        /// <summary>
        /// 元模型路径段供设计期定位本子项）
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(Confluence.Sources), this.Id);
        }

        /// <summary>
        /// 来源表在表达式资源里的变量源键
        /// </summary>
        public const string SOURCE_KEY = "_SOURCE";

        /// <summary>
        /// 来源实体名
        /// </summary>
        public string EntityName { get; set; }

        /// <summary>
        /// 是否禁用
        /// </summary>
        public bool Disabled { get; set; }

        /// <summary>
        /// 来源条件表达式（直接存表达式对象，不再存文本再解析）
        /// </summary>
        public Expression Condition { get; set; }

        /// <summary>
        /// 来源排序条件（直接存集合对象，不再存文本再解析）
        /// </summary>
        public OrderCollection Orders { get; set; }

        /// <summary>
        /// 仅更新现有数据
        /// </summary>
        public bool UpdateExistOnly { get; set; }

        /// <summary>
        /// 允许不定义合并基准项
        /// </summary>
        public bool PermitNoFixedItem { get; set; }

        /// <summary>
        /// 摘要基准时间字段名（摘要表专用）
        /// </summary>
        public string DigestStandardTimeFieldName { get; set; }

        /// <summary>
        /// 列级转换集合
        /// </summary>
        public ConfluentConversionCollection Conversions
        {
            get { return this.conversions ??= new ConfluentConversionCollection(); }
        }

        private ConfluentConversionCollection conversions;

        /// <summary>
        /// 所属汇合定义
        /// </summary>
        [XmlIgnore]
        public Confluence Confluence { get; internal set; }

        /// <summary>
        /// 来源业务表
        /// </summary>
        [XmlIgnore]
        public Bentity Bentity { get; private set; }

        /// <summary>
        /// 触发器侦听的实体名（视图会回溯到主表）
        /// </summary>
        [XmlIgnore]
        public string ListenedEntityName { get; private set; }

        /// <summary>
        /// 条件中是否引用了目标表变量
        /// </summary>
        [XmlIgnore]
        public bool ContainsJoinTargetCondition { get; private set; }

        /// <summary>
        /// 是否含聚合转换
        /// </summary>
        [XmlIgnore]
        public bool IsConverging { get; private set; }

        /// <summary>
        /// 简介
        /// </summary>
        [XmlIgnore]
        public string Brief
        {
            get { return this.EntityName; }
        }

        /// <summary>
        /// "仅更新现有数据"的生效值：普通表恒为真（普通表只做就地填充，不新增数据）
        /// </summary>
        [XmlIgnore]
        public bool EffectiveUpdateExistOnly
        {
            get
            {
                if (this.UpdateExistOnly)
                {
                    return true;
                }

                return this.Confluence != null
                    && this.Confluence.TargetBentity != null
                    && this.Confluence.TargetBentity.Type != BentityType.Digest;
            }
        }

        /// <summary>
        /// 初始化数据源
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            if (string.IsNullOrEmpty(this.EntityName))
            {
                throw new ConfluenceException("汇合数据源未指定来源表。");
            }

            this.Bentity = runningContext.Service<IBentityService>().Get(this.EntityName);

            if (this.Bentity.Type == BentityType.View)
            {
                // 视图不产生数据变更事件，触发器只能侦听主表。
                // 当前版本不做视图 → 主表的字段回溯，明确报错而不是静默失效。
                throw new ConfluenceException(
                    $"来源表“{this.EntityName}”是视图，当前版本不支持视图作为汇合数据源。");
            }

            this.ListenedEntityName = this.EntityName;

            // 摘要基准时间字段必须真实存在，否则清空（避免脏配置让查询直接失败）
            if (!string.IsNullOrEmpty(this.DigestStandardTimeFieldName)
                && !this.Bentity.Entity.Fields.Contains(this.DigestStandardTimeFieldName))
            {
                this.DigestStandardTimeFieldName = null;
            }

            this.Conversions.SetOwner(this);

            this.IsConverging = false;
            foreach (Ea.Confluences.Conversions.AbstractConfluentConversion conversion in this.Conversions.ToArray())
            {
                try
                {
                    conversion.Source = this;
                    conversion.Initialize(runningContext);

                    if (conversion.IsConverging)
                    {
                        this.IsConverging = true;
                    }
                }
                catch (Exception ex)
                {
                    this.Conversions.Remove(conversion.Id);
                    this.Confluence?.AddMessage("数据源“" + this.EntityName + "”的转换被剔除：" + ex.Message);
                }
            }

            this.ContainsJoinTargetCondition = false;
            if (this.Condition != null)
            {
                foreach (VariableExpression variable in VariableExpression.FindAll(this.Condition))
                {
                    if (variable.Name.StartsWith(Confluence.SOURCE_PREFIX_OF_TARGET + ":", StringComparison.OrdinalIgnoreCase)
                        || variable.Name.StartsWith(Confluence.SOURCE_PREFIX_OF_TARGET + ".", StringComparison.OrdinalIgnoreCase))
                    {
                        this.ContainsJoinTargetCondition = true;
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// 追加摘要时间区间条件：基准时间字段 &gt;= Start 且 &lt;= End（闭区间）。
        /// 区间值走 <see cref="VariableExpression.Ge"/>/<see cref="VariableExpression.Le"/>，
        /// 平台会把它转成位置参数，双库安全且无需注册命名参数。
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="segment"></param>
        internal void AddSegmentTimeCondition(ICriteria criteria, DateTimeSegment segment)
        {
            ArgumentValidation.CheckNull(nameof(criteria), criteria);

            if (segment == null || string.IsNullOrEmpty(this.DigestStandardTimeFieldName))
            {
                return;
            }

            criteria.Add(VariableExpression.Ge(this.DigestStandardTimeFieldName, segment.Start));
            criteria.Add(VariableExpression.Le(this.DigestStandardTimeFieldName, segment.End));
        }

        /// <summary>
        /// 创建发射上下文（把本数据源的所有转换汇聚成"目标列 → 表达式"）
        /// </summary>
        /// <returns></returns>
        internal ConfluentEmitContext CreateEmitContext()
        {
            ConfluentEmitContext context = new ConfluentEmitContext(this);

            foreach (Ea.Confluences.Conversions.AbstractConfluentConversion conversion in this.Conversions)
            {
                conversion.Emit(context);
            }

            return context;
        }

        /// <summary>
        /// 计算该数据源在"被侦听的实体"上的侦听字段集合。
        /// 只返回 listenedEntity 自己的物理列。
        /// </summary>
        /// <param name="listenedEntity"></param>
        /// <returns></returns>
        internal IList<EntityField> GetListenEntityFields(Entity listenedEntity)
        {
            List<EntityField> results = new List<EntityField>();

            if (listenedEntity == null)
            {
                return results;
            }

            foreach (Ea.Confluences.Conversions.AbstractConfluentConversion conversion in this.Conversions)
            {
                foreach (EntityField field in conversion.GetSourceFields())
                {
                    // EntityField 不记录所属实体，按名字在侦听实体上定位
                    if (field != null && listenedEntity.Fields.Contains(field.Name))
                    {
                        results.Add(listenedEntity.Fields[field.Name]);
                    }
                }
            }

            if (this.Condition != null)
            {
                foreach (VariableExpression variable in VariableExpression.FindAll(this.Condition))
                {
                    if (listenedEntity.Fields.TryGet(variable.Name, out EntityField field))
                    {
                        results.Add(field);
                    }
                }
            }

            if (this.Orders != null)
            {
                foreach (Order order in this.Orders)
                {
                    foreach (VariableExpression variable in VariableExpression.FindAll(order.Expression))
                    {
                        if (listenedEntity.Fields.TryGet(variable.Name, out EntityField field))
                        {
                            results.Add(field);
                        }
                    }
                }
            }

            // 摘要基准时间字段：即使它没有参与任何列映射也必须侦听。
            // 修改它会让"旧时间所属的片段"残留脏数据，而 DigestDirtyTrigger 的旧值标脏逻辑
            // 依赖触发器先被启动——不侦听就永远不会标脏。
            if (!string.IsNullOrEmpty(this.DigestStandardTimeFieldName)
                && listenedEntity.Fields.TryGet(this.DigestStandardTimeFieldName, out EntityField standardTimeField))
            {
                results.Add(standardTimeField);
            }

            return Distinct(results);
        }

        private static IList<EntityField> Distinct(IList<EntityField> fields)
        {
            List<EntityField> results = new List<EntityField>();
            HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (EntityField field in fields)
            {
                if (names.Add(field.Name))
                {
                    results.Add(field);
                }
            }

            return results;
        }
    }
}

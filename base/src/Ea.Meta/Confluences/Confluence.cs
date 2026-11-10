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
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Confluences
{
    /// <summary>
    /// 数据汇合定义：一条"从若干来源表按时段/条件取数，按列级映射写入目标表"的规则。
    /// 定义与目标表一一对应（<see cref="BuildMetaPath"/> 使用目标表名）。
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("6f1c1a52-3a41-4c8a-9d2e-5d7f0c2a1b01")]
    [MetaModelRequires(typeof(Bentity))]
    public sealed class Confluence : PrimaryMetaModel
    {
        /// <summary>
        /// 汇合定义的元数据根路径
        /// </summary>
        public const string DEFINITION_ROOT = @"Data\Confluence";

        /// <summary>
        /// 目标表的片段起始时间字段名。
        /// 必须满足变量名规范 ^[a-zA-Z][_a-zA-Z0-9]*$（Bfield.ValidateMetaModel 会校验），
        /// 所以不能用下划线开头；Digest 前缀用于避开用户自建的同名字段。
        /// </summary>
        public const string ITEM_OF_STARTING_TIME = "DigestStartingTime";

        /// <summary>
        /// 目标表的片段结束时间字段名（约束同 <see cref="ITEM_OF_STARTING_TIME"/>）
        /// </summary>
        public const string ITEM_OF_END_TIME = "DigestEndingTime";

        /// <summary>
        /// 目标表变量前缀（来源条件中引用目标表时使用，语法如 _TARGET:FieldName）
        /// </summary>
        public const string SOURCE_PREFIX_OF_TARGET = "_TARGET";

        private readonly List<string> messages = new List<string>();

        private ConfluentSourceCollection sources;

        /// <summary>
        /// 摘要周期
        /// </summary>
        public DigestPeriod DigestPeriod { get; set; } = DigestPeriod.Month;

        /// <summary>
        /// 忽略边界时间问题（为真时不记录边界时间的告警；无论取值如何都不标脏）
        /// </summary>
        public bool IgnoreMarginDateTime { get; set; } = true;

        /// <summary>
        /// 结果表实体名
        /// </summary>
        public string TargetEntityName { get; set; }

        /// <summary>
        /// 数据源集合
        /// </summary>
        public ConfluentSourceCollection Sources
        {
            get { return this.sources ??= new ConfluentSourceCollection(); }
        }

        /// <summary>
        /// 备注
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// 目标业务表
        /// </summary>
        [XmlIgnore]
        public Bentity TargetBentity { get; private set; }

        /// <summary>
        /// 定义是否有效（为假时调用方应跳过汇合，而不是抛异常）
        /// </summary>
        [XmlIgnore]
        public bool IsValidDefinition { get; private set; } = true;

        /// <summary>
        /// 是否没有任何数据源
        /// </summary>
        [XmlIgnore]
        public bool IsEmpty
        {
            get { return this.Sources.Count == 0; }
        }

        /// <summary>
        /// 目标表是否摘要表
        /// </summary>
        [XmlIgnore]
        public bool IsDigest
        {
            get { return this.TargetBentity != null && this.TargetBentity.Type == BentityType.Digest; }
        }

        /// <summary>
        /// 初始化过程中的提示信息（被剔除的数据源/转换、配置告警等）
        /// </summary>
        [XmlIgnore]
        public string Messages
        {
            get { return string.Join(Environment.NewLine, this.messages); }
        }

        /// <summary>
        /// 追加一条提示信息
        /// </summary>
        /// <param name="message"></param>
        public void AddMessage(string message)
        {
            if (!string.IsNullOrEmpty(message))
            {
                this.messages.Add(message);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(DEFINITION_ROOT, this.TargetEntityName ?? string.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            this.messages.Clear();
            this.IsValidDefinition = true;

            if (string.IsNullOrEmpty(this.TargetEntityName))
            {
                this.IsValidDefinition = false;
                this.AddMessage("汇合定义未指定目标表。");
                return;
            }

            this.TargetBentity = runningContext.Service<IBentityService>().Get(this.TargetEntityName);

            if (this.IsDigest)
            {
                this.ValidateDigestTarget();
            }

            // 逐个初始化数据源，容错剔除坏源：单个数据源配置错误不应让整张表不可用
            this.Sources.SetOwner(this);

            foreach (ConfluentSource source in this.Sources.ToArray())
            {

                try
                {
                    source.Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    this.Sources.Remove(source.Id);
                    this.AddMessage(
                        $"数据源“{source.EntityName ?? source.Id.ToString()}”被剔除：" + ex.Message);
                }
            }

            if (this.Sources.Count == 0)
            {
                this.IsValidDefinition = false;
            }
        }

        /// <summary>
        /// 摘要目标表的结构校验。
        /// 时间字段必须由设计期建表产生（运行期补 Bfield 不会生成物理列），
        /// 标识字段必须不存在（INSERT...SELECT 不产生标识值，多行会主键冲突）。
        /// </summary>
        private void ValidateDigestTarget()
        {
            Entity entity = this.TargetBentity.Entity;

            if (!entity.Fields.Contains(ITEM_OF_STARTING_TIME) || !entity.Fields.Contains(ITEM_OF_END_TIME))
            {
                this.IsValidDefinition = false;
                this.AddMessage(
                    $"摘要表“{this.TargetEntityName}”缺少系统字段“{ITEM_OF_STARTING_TIME}”/“{ITEM_OF_END_TIME}”，"
                    + "请先在设计期给该表加上这两个时间字段。");
            }

            if (entity.HasIdField)
            {
                this.IsValidDefinition = false;
                this.AddMessage(
                    $"摘要表“{this.TargetEntityName}”含有标识字段“{entity.IdFieldName}”。"
                    + "摘要表的数据由批量插入产生、没有标识值，请改为无标识表。");
            }
        }

        /// <summary>
        /// 取指定目标表的汇合定义；没有定义时返回空定义（不抛异常）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public static Confluence Get(IRunningContext runningContext, string entityName)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return runningContext.Service<IConfluenceService>().Get(entityName);
        }

        /// <summary>
        /// 用全部数据源就地填充单条目标数据（不保存）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="target"></param>
        public static void UpdateSingle(IRunningContext runningContext, Edata target)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(target), target);

            Confluence confluence = Get(runningContext, target.EntityName);
            if (!confluence.IsValidDefinition || confluence.Sources.Count == 0)
            {
                return;
            }

            foreach (ConfluentSource source in confluence.Sources)
            {
                if (source.Disabled)
                {
                    continue;
                }

                Engine.ConfluentFiller.UpdateSingle(runningContext, source, target);
            }
        }

        /// <summary>
        /// 重算一个时间段（摘要片段）的全部数据。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="segment"></param>
        /// <returns>写入目标表的行数</returns>
        public int Merge(IRunningContext runningContext, DateTimeSegment segment)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(segment), segment);

            if (!this.IsValidDefinition)
            {
                throw new ConfluenceException(
                    $"汇合定义“{this.TargetEntityName}”无效，无法执行合并。" + Environment.NewLine + this.Messages);
            }

            if (!this.IsDigest)
            {
                throw new ConfluenceException(
                    $"表“{this.TargetEntityName}”不是摘要表，不能执行片段合并。");
            }

            return Engine.ConfluenceMerger.Merge(runningContext, this, segment);
        }

        /// <summary>
        /// 普通表的批量刷新：把满足条件的目标数据全部按汇合重算一遍（逐条就地填充后保存）。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetCriterion"></param>
        /// <returns>被更新的行数</returns>
        public int RefreshAll(IRunningContext runningContext, Expression targetCriterion)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            if (!this.IsValidDefinition)
            {
                throw new ConfluenceException(
                    $"汇合定义“{this.TargetEntityName}”无效，无法执行汇合。" + Environment.NewLine + this.Messages);
            }

            if (this.IsDigest)
            {
                throw new ConfluenceException(
                    $"表“{this.TargetEntityName}”是摘要表，请按片段重算而不是逐条刷新。");
            }

            return Engine.ConfluentFiller.RefreshAll(runningContext, this, targetCriterion);
        }
    }
}

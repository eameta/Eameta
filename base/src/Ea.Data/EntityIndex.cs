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

using Ea.Data.Expressive;
using Ea.Data.Primitive;
using Ea.Data.Properties;
using Ea.Expressive;
using Ea.Security;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 实体索引
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("f01f7903-b0c7-43ce-83f6-4c6ab3abf1d7")] //03791ff0c7b0ce4383f64c6ab3abf1d7
    public sealed class EntityIndex : PrimaryMetaModelWithCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = @"Data\EntityIndex";

        private EntityIndexFieldCollection fields;

        /// <summary>
        /// 
        /// </summary>
        public EntityIndex()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isAuto"></param>
        public EntityIndex(bool isAuto)
        {
            IsAutoModel = isAuto;
        }

        /// <summary>
        /// 来源模型标识
        /// </summary>
        [XmlIgnore]
        public MetaModelKey SourceKey
        {
            get;
            private set;
        }

        /// <summary>
        /// 设置来源模型标识
        /// </summary>
        /// <param name="sourceKey"></param>
        public void SetSourceKey(MetaModelKey sourceKey)
        {
            SourceKey = sourceKey;
            IsAutoModel = true;
        }

        /// <summary>
        /// 来源模型路径（MetaUtil.BuildKey(model).WithoutDesigning().ToString()）
        /// <para>
        /// 常规索引记录触发它的模型（如数据源、装填项、联动模型等），便于追溯；
        /// 多个来源时只记录第一个。自动索引仍使用 <see cref="SourceKey"/>，不写本字段。
        /// </para>
        /// </summary>
        [XmlIgnoreValue("")]
        public string SourceMetaPath
        {
            get;
            set;
        }

        /// <summary>
        /// 实体名
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 物理名
        /// </summary>
        [XmlIgnore]
        public string PhysicalName
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityIndexFieldCollection Fields
        {
            get { return fields ??= new EntityIndexFieldCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public string[] Includes
        {
            get;
            set;
        }

        /// <summary>
        /// 已检查
        /// </summary>
        public bool IsChecked
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public DateTimeOffset? CheckAt
        {
            get;
            private set;
        }

        /// <summary>
        /// 耗时
        /// </summary>
        public TimeSpan? Timeconsuming
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns>是否发生了创建</returns>
        public bool EnsureBuild(IRunningContext runningContext)
        {
            if (IsChecked)
            {
                return false;
            }

            IDao dao = runningContext.Actuator<IDao>();
            Stopwatch stopwatch = Stopwatch.StartNew();
            bool building = dao.Driver.EnsureBuildIndex(dao, this);
            stopwatch.Stop();
            CheckAt = DateTimeOffset.Now;
            if (building)
            {
                Timeconsuming = stopwatch.Elapsed;
            }
            return (IsChecked = true);
        }

        /// <summary>
        /// 确保清理索引
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        public static void EnsureClear(IRunningContext runningContext, string entityName)
        {
            string physicalPrefix = GetPhysicalPrefix(runningContext, entityName);
            IDao dao = runningContext.Actuator<IDao>();
            dao.Driver.ClearIndexes(dao, entityName, physicalPrefix, runningContext.Service<IEntityIndexService>().GetAllByEntity(entityName));
        }

        /// <summary>
        /// 前缀，用于判断平台建立的索引，方便清理
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        private static string GetPhysicalPrefix(IRunningContext runningContext, string entityName)
        {
            Entity entity = runningContext.Service<IEntityService>().Get(entityName);
            return $"EaIdx_{entity.Sn}_";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            string physicalPrefix = GetPhysicalPrefix(runningContext, EntityName);

            StringBuilder builder = new StringBuilder();
            Fields.AddFields(builder);
            if (Includes != null && Includes.Length > 0)
            {
                builder.AppendLine("#");
                foreach(string include in Includes)
                {
                    builder.AppendLine(include);
                }
            }
            // PostgreSQL索引名称的长度不能超过63个字符
            // MySql索引名称的长度不能超过64字符
            // SQL SERVER的索引名称的长度限制是128个字符
            // 为了减少索引名称长度，所以对Hash值进行截短
            PhysicalName = $"{physicalPrefix}{HashUtil.Compute(HashType.Md5, BinaryFormatType.ZBase32, builder.ToString())}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, EntityName, Id.ToString());
        }

        /// <summary>
        /// 不采用动态表达式资源，因为动态表达式资源依赖表、表规格等
        /// </summary>
        protected override bool IsDynamicExpressionResource => false;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Inspect()
        {
            List<string> items = new List<string>();
            foreach (EntityIndexField indexField in Fields)
            {
                items.Add(indexField.FieldName + (indexField.IsDesc ? "↓" : string.Empty));
            }

            if (Includes != null && Includes.Length > 0)
            {
                foreach (string include in Includes)
                {
                    items.Add(include + "*");
                }
            }

            StringBuilder builder = new StringBuilder();
            builder.Append(EntityName).Append("(").Append(CUtil.Join(items, Formatter.COMMA_SPACE)).Append(")");

            return builder.ToString();
        }
    }
}
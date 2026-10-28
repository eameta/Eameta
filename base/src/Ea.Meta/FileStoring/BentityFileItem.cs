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
using System.Text;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Xml;

namespace Ea.FileStoring
{
    /// <summary>
    /// 表文件项：按来源数据（数据源或数据表）取指定文件字段的文件内容
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("2b7d9c03-4e6f-4a82-8d57-8b1e3c9f6a42")] //039c7d2b6f4e824a8d578b1e3c9f6a42
    public sealed class BentityFileItem : FileItem
    {
        /// <summary>
        /// 来源数据的表达式资源键
        /// </summary>
        public const string SOURCE_ITEM_KEY = "ItemSource";

        private JoinSequence sourceJoinSequence;
        private Bentity sourceBentity;
        private Bfield sourceFileBfield;
        private ExpressionResource expressionResource;

        /// <summary>
        /// 来源数据源前缀（为空表示直接查询来源数据表）
        /// </summary>
        public string SourceSourcePrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 来源关联关系
        /// </summary>
        public string SourceJoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public JoinSequence SourceJoinSequence
        {
            get { return sourceJoinSequence; }
        }

        /// <summary>
        /// 来源数据表名称（直接查询方式）
        /// </summary>
        [XmlIgnoreValue("")]
        public string SourceEntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 来源数据表
        /// </summary>
        [XmlIgnore]
        public Bentity SourceBentity
        {
            get { return sourceBentity; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public string SourceGlobalName
        {
            get => SourceDataItemResource?.GlobalName;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public DataItemResource SourceDataItemResource
        {
            get;
            private set;
        }

        /// <summary>
        /// 来源表的数据资源（适合于查询方式和关系方式）
        /// </summary>
        [XmlIgnore]
        public ExpressionResource SourceQueryExpressionResource
        {
            get;
            private set;
        }

        /// <summary>
        /// 来源文件字段名
        /// </summary>
        [XmlIgnoreValue("")]
        public string SourceFileBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 来源文件字段
        /// </summary>
        [XmlIgnore]
        public Bfield SourceFileBfield
        {
            get { return sourceFileBfield; }
        }

        /// <summary>
        /// 来源数据筛选条件
        /// </summary>
        public Expression SourceCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 来源数据排序条件
        /// </summary>
        public OrderCollection SourceOrders
        {
            get;
            set;
        }

        /// <summary>
        /// 来源数据随机排序
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool SourceRandomOrder
        {
            get;
            set;
        }

        /// <summary>
        /// 来源数据条数上限
        /// </summary>
        [XmlIgnore]
        public Expression SourceUpperLimit
        {
            get;
            set;
        } = ValueExpression.Create(1);

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => expressionResource ?? base.ExpressionResource;

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeSelf(IRunningContext runningContext)
        {
            base.InitializeSelf(runningContext);

            if (!String.IsNullOrEmpty(SourceEntityName))
            {
                // 直接数据表查询方式
                sourceBentity = runningContext.Service<IBentityService>().Get(SourceEntityName);
            }
            else if (!String.IsNullOrEmpty(SourceSourcePrefix))
            {
                // 已有数据源，根据关联关系找到目的表
                ExpressionResource parentExpressionResource = ParentModel?.ExpressionResource;
                DataItemResource startResource = parentExpressionResource?.GetBySourcePrefix(SourceSourcePrefix);
                if (startResource != null && startResource.TryGetSpec(out Bentity startBentity))
                {
                    if (String.IsNullOrEmpty(SourceJoinPrefix))
                    {
                        sourceBentity = startBentity;
                        sourceJoinSequence = new JoinSequence(sourceBentity.Entity);
                    }
                    else
                    {
                        sourceJoinSequence = JoinSequence.Parse(runningContext, startBentity.EntityName, SourceJoinPrefix);
                        sourceBentity = runningContext.Service<IBentityService>().Get(sourceJoinSequence.EndEntity.Name);
                    }
                }
            }

            if (sourceBentity != null && !String.IsNullOrEmpty(SourceFileBfieldName))
            {
                sourceFileBfield = sourceBentity.Get(SourceFileBfieldName);
            }

            if (sourceBentity == null)
            {
                return;
            }

            SourceDataItemResource = DataItemResource.Create<Edata>(false, Id, SOURCE_ITEM_KEY, String.Empty)
                .AddSpecs(sourceBentity.ToSpecs())
                .AddDisplayName(new PlainMultilingualText("来源"));
            expressionResource = new ExpressionResource(base.ExpressionResource);
            expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext, new string[] { nameof(SourceDataItemResource) }, null));

            SourceQueryExpressionResource = new ExpressionResource(ExpressionResource);
            SourceQueryExpressionResource.Queriables.Set(SourceDataItemResource.GlobalName);
        }

        #endregion

        #region 获取文件内容

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override IReadOnlyList<FileContent> GetFilesImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            if (!(sourceFileBfield is IFileBfield fileBfield))
            {
                return Array.Empty<FileContent>();
            }

            ICollection<Edata> sources = GetSources(runningContext, expressionContext);
            if (sources == null || sources.Count == 0)
            {
                return Array.Empty<FileContent>();
            }

            List<FileContent> contents = new List<FileContent>();
            foreach (Edata source in sources)
            {
                contents.AddRange(FileContentReader.ReadAll(runningContext, source, fileBfield));
            }
            return contents;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private ICollection<Edata> GetSources(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            int sourceUpperLimit = 0;
            if (!Expression.IsNullOrEmpty(SourceUpperLimit))
            {
                sourceUpperLimit = SourceUpperLimit.Evaluate<int>(runningContext, expressionContext);
            }

            return String.IsNullOrEmpty(SourceSourcePrefix)
                         ? GetDirectSources(runningContext, expressionContext, sourceUpperLimit)
                         : GetRelationalSources(runningContext, expressionContext);
        }

        /// <summary>
        /// 关系定位方式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private ICollection<Edata> GetRelationalSources(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            Edata sourceStart = expressionContext.VariableSources.Get<Edata>(runningContext, SourceSourcePrefix);

            ICollection<Edata> results;
            if (String.IsNullOrEmpty(SourceJoinPrefix))
            {
                results = new Edata[] { sourceStart };
            }
            else
            {
                JoinSequence joinSequence = JoinSequence.Parse(runningContext.Service<IEntityService>().Configurator, sourceStart.EntityName, SourceJoinPrefix);
                results = new DataIslandInquiry(runningContext).GetJoinings(runningContext, sourceStart.DataKey, joinSequence);
            }

            // 筛选条件为空的情况
            if (SourceCondition == null)
            {
                return results;
            }

            // 采用筛选条件来筛选
            List<Edata> filtered = new List<Edata>();
            ExpressionContext resultExpressionContext = new ExpressionContext(expressionContext, SourceQueryExpressionResource);
            foreach (Edata data in results)
            {
                resultExpressionContext.VariableSources.Set(SourceGlobalName, data);
                if (SourceCondition.Evaluate<bool>(runningContext, resultExpressionContext))
                {
                    filtered.Add(data);
                }
            }
            return filtered;
        }

        /// <summary>
        /// 直接查询方式（不通过关联查询）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        private ICollection<Edata> GetDirectSources(IRunningContext runningContext, ExpressionContext expressionContext, int limit)
        {
            ExpressionContext queryExpressionContext = new ExpressionContext(expressionContext, SourceQueryExpressionResource);

            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(queryExpressionContext, true);
            if (limit > 0 && limit < int.MaxValue)
            {
                criteria.SetMaxResults(limit);
            }
            if (SourceOrders != null)
            {
                criteria.AddOrder(SourceOrders);
            }
            criteria.Add(SourceCondition, true);
            return criteria.List();
        }

        #endregion

        #region 设计态说明

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private string GetSourceDesigningDisplayName(IRunningContext runningContext)
        {
            if (sourceBentity == null)
            {
                return String.Empty;
            }

            if (String.IsNullOrEmpty(SourceSourcePrefix))
            {
                return sourceBentity.DisplayName.Get(runningContext);
            }

            StringBuilder builder = new StringBuilder();
            builder.Append(ExpressionResource.GetBySourcePrefix(SourceSourcePrefix)?.DisplayName.Get(runningContext) ?? SourceSourcePrefix);
            if (SourceJoinSequence == null || SourceJoinSequence.IsEmpty)
            {
                builder.Append(".")
                    .Append(sourceBentity.DisplayName.Get(runningContext));
            }
            else
            {
                builder.Append(string.Format("[{0}]{1}", JoinSequenceUtil.GetDisplayName(runningContext, SourceJoinSequence),
                                            sourceBentity.DisplayName.Get(runningContext)));
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private string GetSourceDesigningPrompt(IRunningContext runningContext)
        {
            if (sourceBentity == null)
            {
                return String.Empty;
            }

            if (String.IsNullOrEmpty(SourceSourcePrefix))
            {
                return sourceBentity.GetDesigningDisplayName(runningContext);
            }

            StringBuilder builder = new StringBuilder();
            builder.Append(ExpressionResource.GetBySourcePrefix(SourceSourcePrefix)?.DisplayName.Get(runningContext) ?? SourceSourcePrefix);
            if (SourceJoinSequence == null || SourceJoinSequence.IsEmpty)
            {
                builder.Append(".")
                    .Append(sourceBentity.GetDesigningDisplayName(runningContext));
            }
            else
            {
                builder.Append(string.Format("[{0}]{1}", JoinSequenceUtil.GetDisplayName(runningContext, SourceJoinSequence),
                                            sourceBentity.GetDesigningDisplayName(runningContext)));
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            string sourceName = GetSourceDesigningDisplayName(runningContext);
            string fileBfieldName = sourceFileBfield?.DisplayName.Get(runningContext) ?? SourceFileBfieldName;
            if (String.IsNullOrEmpty(sourceName))
            {
                return ModelComment ?? base.InnerGetDesigningDisplayName(runningContext);
            }
            if (String.IsNullOrEmpty(ModelComment))
            {
                return $"{sourceName}.{fileBfieldName}";
            }
            return $"{ModelComment} | {sourceName}.{fileBfieldName}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            string sourceName = GetSourceDesigningPrompt(runningContext);
            if (String.IsNullOrEmpty(sourceName))
            {
                return base.InnerGetDesigningPrompt(runningContext);
            }
            return $"{sourceName}.{sourceFileBfield?.GetDesigningDisplayName(runningContext) ?? SourceFileBfieldName}";
        }

        #endregion
    }
}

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
using System.Collections;
using System.Collections.Generic;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data.Source
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class DataSources : SecondaryMetaModel, IXmlIgnoreDynamic
    {
        private DataSourceCollection items;
        private ExpressionResource expressionResource;

        /// <summary>
        /// 
        /// </summary>
        public DataSourceCollection Items
        {
            get { return items ??= new DataSourceCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsEmpty
        {
            get => Items.Count == 0;
        }

        /// <summary>
        /// 是否允许多数据源
        /// </summary>
        public abstract bool EnableMultiple { get; }

        /// <summary>
        /// 
        /// </summary>
        public abstract Comb DataResourceOwnerId
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsMultiple
        {
            get { return Items.IsMultiple; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public DataItemResource TotalCount
        {
            get;
            private set;
        }

        /// <summary>
        /// 已初始化
        /// </summary>
        [XmlIgnore]
        public bool Initialized
        {
            get;
            private set;
        }

        /// <summary>
        /// 索引数
        /// </summary>
        [XmlIgnore]
        public DataItemResource Index
        {
            get;
            private set;
        }

        /// <summary>
        /// 序数（从1开始）
        /// </summary>
        [XmlIgnore]
        public DataItemResource Ordinal
        {
            get;
            private set;
        }

        /// <summary>
        /// 反向序数
        /// </summary>
        [XmlIgnore]
        public DataItemResource ReverseOrdinal
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => expressionResource ?? base.ExpressionResource;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Initialize(IRunningContext runningContext)
        {
            if (Initialized)
            {
                // 不重复初始化，因为会导致资源项和提供器重复
                return;
            }

            Kernel kernel = runningContext.Kernel;
            Initialized = true;

            if (IsMultiple)
            {
                string parentDisplayName = ParentModel.GetDesigningDisplayName(runningContext);

                string totalCountDisplayName = $"{parentDisplayName}.{kernel.Resource.GetString(typeof(DataSources))}.{kernel.Resource.GetPropertyString(typeof(DataSources), nameof(TotalCount))}";
                TotalCount = DataItemResource.Create<int>(false, DataResourceOwnerId, nameof(TotalCount))
                    .AddDisplayName(rc => totalCountDisplayName);

                string indexDisplayName = $"{parentDisplayName}.{kernel.Resource.GetString(typeof(DataSources))}.{kernel.Resource.GetPropertyString(typeof(DataSources), nameof(Index))}";
                Index = DataItemResource.Create<int>(false, DataResourceOwnerId, nameof(Index))
                    .AddDisplayName(rc => indexDisplayName);

                string ordinalDisplayName = $"{parentDisplayName}.{kernel.Resource.GetString(typeof(DataSources))}.{kernel.Resource.GetPropertyString(typeof(DataSources), nameof(Ordinal))}";
                Ordinal = DataItemResource.Create<int>(false, DataResourceOwnerId, nameof(Ordinal))
                    .AddDisplayName(rc => ordinalDisplayName);

                string reverseOrdinalDisplayName = $"{parentDisplayName}.{kernel.Resource.GetString(typeof(DataSources))}.{kernel.Resource.GetPropertyString(typeof(DataSources), nameof(ReverseOrdinal))}";
                ReverseOrdinal = DataItemResource.Create<int>(false, DataResourceOwnerId, nameof(ReverseOrdinal))
                    .AddDisplayName(rc => reverseOrdinalDisplayName);

                expressionResource = CreateExpressionResource(runningContext);
                expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext, null, new string[] { nameof(TotalCount), nameof(Index), nameof(Ordinal), nameof(ReverseOrdinal) }));
            }
            else
            {
                expressionResource = CreateExpressionResource(runningContext);
            }

            foreach (DataSource dataSource in Items)
            {
                dataSource.InternalIntialize(runningContext);  
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual ExpressionResource CreateExpressionResource(IRunningContext runningContext)
        {
            if (base.ExpressionResource != null)
            {
                return new ExpressionResource(base.ExpressionResource);
            }
            else
            {
                return ExpressionResource.Create(runningContext);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            return Formatter.String(runningContext.Kernel, UsualTextTemplate.Items, Items.Count);
        }

        /// <summary>
        /// 准备数据上下文
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataContext"></param>
        /// <param name="expressionContext"></param>
        public void Prepare(IRunningContext runningContext, DataContext dataContext, ExpressionContext expressionContext)
        {
            foreach (DataSource dataSource in Items)
            {
                dataSource.InternalPrepare(runningContext, dataContext, expressionContext);
            }
        }

        #region 表达式上下文处理

        /// <summary>
        /// 准备表达式上下文（适合于单数据源）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public ExpressionContext Prepare(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            if (IsMultiple)
            {
                throw new NotSupportedException($"Please invoke other method: {nameof(CreateMultiple)}.");
            }

            if (Items.Count == 0)
            {
                return expressionContext;
            }

            expressionContext = new ExpressionContext(expressionContext, ExpressionResource);
            foreach (DataSource dataSource in Items)
            {
                dataSource.InternalPrepare(runningContext, expressionContext);
            }
            return expressionContext;
        }

        /// <summary>
        /// 创建多表达式上下文（适合于多数据源）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public List<ExpressionContext> CreateMultiple(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            expressionContext = new ExpressionContext(expressionContext, ExpressionResource);

            List<ExpressionContext> expressionContextList = null;
            foreach (DataSource dataSource in Items)
            {
                if (dataSource.IsMultiple)
                {
                    if (expressionContextList == null)
                    {
                        expressionContextList = dataSource.InternalCreateMultiple(runningContext, expressionContext);
                    }
                    else
                    {
                        dataSource.InternalPrepareMultiple(runningContext, expressionContext, expressionContextList);
                    }
                }
                else
                {
                    dataSource.InternalPrepare(runningContext, expressionContext);
                }
            }

            // 索引数、总数
            int index = 0;
            foreach(ExpressionContext one in expressionContextList)
            {
                one.Parameters.Set(ReverseOrdinal.GlobalName, expressionContextList.Count - index);
                one.Parameters.Set(Index.GlobalName, index++);
                one.Parameters.Set(Ordinal.GlobalName, index);
            }
            expressionContext.Parameters.Set(TotalCount.GlobalName, expressionContextList.Count);

            return expressionContextList;
        }

        #endregion

        #region 表达式资源处理

        /// <summary>
        /// 准备表达式资源（适合于单数据源和多数据源的情况）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        public ExpressionResource Prepare(IRunningContext runningContext, ExpressionResource expressionResource)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(expressionResource), expressionResource);

            if (IsEmpty)
            {
                return expressionResource;
            }

            expressionResource = new ExpressionResource(expressionResource);

            if (IsMultiple)
            {
                // 总数量、当前索引
                expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext, null, new string[] { nameof(TotalCount), nameof(Index), nameof(Ordinal), nameof(ReverseOrdinal) }));
            }

            foreach (DataSource source in Items)
            {
                expressionResource = source.Prepare(runningContext, expressionResource);
            }

            return expressionResource;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataResource"></param>
        public void AddTo(IRunningContext runningContext, DataResource dataResource)
        {
            Initialize(runningContext);
            foreach (DataSource item in Items)
            {
                dataResource.Items.Add(item.DataItemResource);
            }
        }

        #region IXmlIgnoreDynamic 成员

        /// <summary>
        /// 
        /// </summary>
        bool IXmlIgnoreDynamic.IsXmlIgnore => IsEmpty;

        #endregion
    }
}
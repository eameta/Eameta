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
using System.Xml.Linq;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Source
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class DataSource : SecondaryMetaModelWithCombIdentified
    {
        private DataSources parent;
        private IExpressionResourceProvider expressionResourceProvider;
        private ExpressionResource expressionResource;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public DataSources Parent
        {
            get { return parent; }
            internal set
            {
                parent = value;
                SetParentMetaModel(value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool IsMultiple
        {
            get;
            set;
        }

        /// <summary>
        /// 数据项资源
        /// </summary>
        /// <returns></returns>
        public DataItemResource DataItemResource
        {
            get;
            protected set;
        }

        /// <summary>
        /// 前一条数据项资源
        /// </summary>
        /// <returns></returns>
        public DataItemResource Previous
        {
            get;
            protected set;
        }

        /// <summary>
        /// 后一条数据项资源
        /// </summary>
        /// <returns></returns>
        public DataItemResource Next
        {
            get;
            protected set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected DataItemResourceMap VariableDataItemResources
        {
            get;
        } = new();

        /// <summary>
        /// 
        /// </summary>
        protected DataItemResourceMap ParameterDataItemResources
        {
            get;
        } = new();

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public IExpressionResourceProvider ExpressionResourceProvider
        {
            get { return expressionResourceProvider; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string GlobalName
        {
            get { return DataItemResource.GlobalName; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => expressionResource;

        /// <summary>
        /// 顺序数，用于辅助排序
        /// </summary>
        [XmlIgnore]
        internal int Ordinal
        {
            get;
            set;
        }

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalIntialize(IRunningContext runningContext)
        {
            Initialize(runningContext);
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void Initialize(IRunningContext runningContext)
        {
            expressionResource = new ExpressionResource(base.ExpressionResource);
            expressionResourceProvider = new DataSourceExpressionResourceProvider(runningContext, this);
            expressionResource.Providers.Add(expressionResourceProvider);
        }

        #endregion

        #region 准备单数据上下文

        /// <summary>
        /// 准备单数据上下文
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        internal void InternalPrepare(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            expressionContext.Resource.Providers.Add(ExpressionResourceProvider);
            object data = GetSingleData(runningContext, expressionContext);
            if (data == null)
            {
                return;
            }

            if (DataItemResource.IsVariableSource)
            {
                expressionContext.VariableSources.Set(DataItemResource.GlobalName, (IVariableSource) data);
            }
            else
            {
                expressionContext.Parameters.Set(DataItemResource.GlobalName, data);
            }
        }

        /// <summary>
        /// 准备单数据上下文
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataContext"></param>
        /// <param name="expressionContext"></param>
        internal void InternalPrepare(IRunningContext runningContext, DataContext dataContext, ExpressionContext expressionContext)
        {
            // 某些情况下，设置值先于准备初值，这种情况下跳过初值即可
            // 比如：控件设置初值在回发情况下，就可能先于初值设置运行
            if (dataContext.InternalContains(DataItemResource.Type, DataItemResource.ItemKey))
            {
                return;
            }

            object data = GetSingleData(runningContext, expressionContext);
            if (data == null)
            {
                return;
            }

            dataContext.InternalSet(DataItemResource.Type, DataItemResource.ItemKey, data);
        }

        /// <summary>
        /// 获取单个数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected abstract object GetSingleData(IRunningContext runningContext, ExpressionContext expressionContext);

        #endregion

        #region 多数据源方法

        #region 准备多数据上下文

        /// <summary>
        /// 创建多数据上下文
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        internal List<ExpressionContext> InternalCreateMultiple(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            ICollection dataList = GetMultipleData(runningContext, expressionContext);
            int count = dataList.Count;
            List<ExpressionContext> expressionContextList = new List<ExpressionContext>(count);
            if (count > 0)
            {
                List<object> previouses;
                List<object> nexts;
                BuildPreviousAndNexts(dataList, out previouses, out nexts);
                int index = 0;
                foreach(object data in dataList)
                {
                    object previous = previouses[index];
                    object next = nexts[index];
                    ExpressionContext clonedExpressionContext = new( expressionContext, ExpressionResource);
                    if (DataItemResource.IsVariableSource)
                    {
                        clonedExpressionContext.VariableSources.Set(DataItemResource.GlobalName, (IVariableSource) data);
                        // 前一条
                        if (previous != null)
                        {
                            clonedExpressionContext.VariableSources.Set(Previous.GlobalName, (IVariableSource)previous);
                        }
                        // 后一条
                        if (next != null)
                        {
                            clonedExpressionContext.VariableSources.Set(Next.GlobalName, (IVariableSource)next);
                        }
                    }
                    else
                    {
                        clonedExpressionContext.Parameters.Set(DataItemResource.GlobalName, data);
                        // 前一条
                        if (previous != null)
                        {
                            clonedExpressionContext.Parameters.Set(Previous.GlobalName, previous);
                        }
                        // 后一条
                        if (next != null)
                        {
                            clonedExpressionContext.Parameters.Set(Next.GlobalName, next);
                        }
                    }
                    expressionContextList.Add(clonedExpressionContext);
                    index++;
                }
            }
            return expressionContextList;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="currents"></param>
        /// <param name="previouses"></param>
        /// <param name="nexts"></param>
        private static void BuildPreviousAndNexts(ICollection currents, out List<object> previouses, out List<object> nexts)
        {
            int count = currents.Count;
            previouses = new List<object>(count);
            nexts = new List<object>(count);
            if (count == 0)
            {
                return;
            }

            foreach(object item in currents)
            {
                previouses.Add(item);
                nexts.Add(item);
            }
            previouses.Insert(0, null);
            previouses.RemoveAt(previouses.Count - 1);
            nexts.RemoveAt(nexts.Count - 1);
            nexts.Add(null);
        }

        /// <summary>
        /// 准备多数据上下文
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="singleExpressionContext"></param>
        /// <param name="expressionContextList"></param>
        /// <returns></returns>
        internal void InternalPrepareMultiple(IRunningContext runningContext, ExpressionContext singleExpressionContext, List<ExpressionContext> expressionContextList)
        {
            ICollection dataList = GetMultipleData(runningContext, singleExpressionContext);
            if (dataList.Count != expressionContextList.Count)
            {
                return;
            }

            int index = 0;
            foreach (object data in dataList)
            {
                ExpressionContext expressionContext = expressionContextList[index++];
                expressionContext.Resource.Providers.Add(ExpressionResourceProvider);
                if (DataItemResource.IsVariableSource)
                {
                    expressionContext.VariableSources.Set(DataItemResource.GlobalName, (IVariableSource) data);
                }
                else
                {
                    expressionContext.Parameters.Set(DataItemResource.GlobalName, data);
                }
            }
        }

        #endregion

        /// <summary>
        /// 获取多个数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected abstract ICollection GetMultipleData(IRunningContext runningContext, ExpressionContext expressionContext);

        #endregion

        #region 准备表达式资源

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        internal virtual ExpressionResource Prepare(IRunningContext runningContext, ExpressionResource expressionResource)
        {
            expressionResource = new(expressionResource);
            expressionResource.Providers.Add(expressionResourceProvider);
            return expressionResource;
        }

        #endregion

        #region 表达式资源提供器

        /// <summary>
        /// 表达式资源提供器
        /// </summary>
        internal sealed class DataSourceExpressionResourceProvider : AbstractMetaModelExpressionResourceProvider<DataSource>
        {
            /// <summary>
            /// 
            /// </summary>
            public DataSourceExpressionResourceProvider()
            {
            }

            /// <summary>
            /// 提高效率的初始化方法，同时也可以避免服务启动时调用导致的服务循环启动错误。
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="dataSource"></param>
            public DataSourceExpressionResourceProvider(IRunningContext runningContext, DataSource dataSource)
                : base(runningContext, dataSource)
            {
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="metaModel"></param>
            /// <returns></returns>
            protected override IVariableSourceResourceProvider CreateVariableSource(IRunningContext runningContext, DataSource metaModel)
            {
                return new VariableSourceResourceProvider(metaModel);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="metaModel"></param>
            /// <returns></returns>
            protected override IParameterResourceProvider CreateParameter(IRunningContext runningContext, DataSource metaModel)
            {
                return new ParameterResourceProvider(metaModel);
            }

            #region 变量源提供器

            /// <summary>
            /// 
            /// </summary>
            private sealed class VariableSourceResourceProvider : DataItemResourceVariableSourceProvider
            {
                private readonly DataSource dataSource;

                /// <summary>
                /// 
                /// </summary>
                /// <param name="dataSource"></param>
                public VariableSourceResourceProvider(DataSource dataSource)
                {
                    this.dataSource = dataSource;
                }

                /// <summary>
                /// 获取指定数据源前缀的数据项资源
                /// </summary>
                /// <param name="sourcePrefix"></param>
                /// <param name="dataItemResource"></param>
                /// <returns></returns>
                protected override bool TryGet(string sourcePrefix, out DataItemResource dataItemResource)
                {
                    return dataSource.VariableDataItemResources.TryGetValue(sourcePrefix, out dataItemResource);
                }

                /// <summary>
                ///
                /// </summary>
                /// <returns></returns>
                protected override IEnumerator<DataItemResource> GetEnumerator()
                {
                    return dataSource.VariableDataItemResources.GetEnumerator();
                }
            }

            #endregion

            #region 参数源提供器

            /// <summary>
            /// 
            /// </summary>
            private sealed class ParameterResourceProvider : DataItemResourceParameterProvider
            {
                private readonly DataSource dataSource;

                /// <summary>
                /// 参数源提供器
                /// </summary>
                /// <param name="dataSource"></param>
                public ParameterResourceProvider(DataSource dataSource)
                {
                    this.dataSource = dataSource;
                }

                /// <summary>
                /// 
                /// </summary>
                /// <param name="name"></param>
                /// <param name="dataItemResource"></param>
                /// <returns></returns>
                protected override bool TryGet(string name, out DataItemResource dataItemResource)
                {
                    return dataSource.ParameterDataItemResources.TryGetValue(name, out dataItemResource);
                }

                /// <summary>
                /// 
                /// </summary>
                /// <returns></returns>
                protected override IEnumerator<IParameter> GetEnumerator()
                {
                    return dataSource.ParameterDataItemResources.GetParameterEnumerator();
                }
            }

            #endregion
        }

        #endregion

        #region 模型方法

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(DataSources.Items), Id);
        }

        #endregion
    }
}
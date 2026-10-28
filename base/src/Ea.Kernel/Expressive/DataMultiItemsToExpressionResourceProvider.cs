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
using Ea.Data;

namespace Ea.Expressive
{
    /// <summary>
    /// 多项数据资源项转换表达式资源提供器（默认多项数据资源项不转换为表达式资源，提供此类是为了描述查询量）
    /// </summary>
    public abstract class DataMultiItemsToExpressionResourceProvider : AbstractExpressionResourceProvider
    {
        private VariableSourceResourceProvider variableSources;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected abstract DataResource DataResource { get; }

        /// <summary>
        /// 可查询量集合
        /// </summary>
        protected abstract string QueriableSource { get; }

        /// <summary>
        /// 
        /// </summary>
        public override IVariableSourceResourceProvider VariableSources
        {
            get { return variableSources ??= new VariableSourceResourceProvider(DataResource, QueriableSource); }
        }

        /// <summary>
        /// 
        /// </summary>
        public override IParameterResourceProvider Parameters
        {
            get { return null; }
        }

        #region 变量资源提供器

        /// <summary>
        /// 变量资源提供器
        /// </summary>
        private sealed class VariableSourceResourceProvider : DataItemResourceVariableSourceProvider
        {
            private readonly DataResource dataResource;
            private readonly string globalName;
            private readonly string alias;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="dataResource"></param>
            /// <param name="globalName"></param>
            public VariableSourceResourceProvider(DataResource dataResource, string globalName)
            {
                this.dataResource = dataResource;
                this.globalName = globalName;
                DataItemResource dataItemResource;
                if (dataResource.MultiItems.TryGetByGlobal(globalName, out dataItemResource))
                {
                    alias = dataItemResource.Alias;
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="sourcePrefix"></param>
            /// <param name="dataItemResource"></param>
            /// <returns></returns>
            protected override bool TryGet(string sourcePrefix, out DataItemResource dataItemResource)
            {
                if (globalName == sourcePrefix || alias == sourcePrefix)
                {
                    return dataResource.MultiItems.TryGetByGlobal(sourcePrefix, out dataItemResource);
                }

                dataItemResource = null;
                return false;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            protected override IEnumerator<DataItemResource> GetEnumerator()
            {
                return new Enumerator(dataResource, globalName);
            }

            /// <summary>
            /// 
            /// </summary>
            private sealed class Enumerator : IEnumerator<DataItemResource>
            {
                private readonly DataResource dataResource;
                private readonly string globalName;
                private int index = -1;
                private DataItemResource current;

                /// <summary>
                /// 
                /// </summary>
                /// <param name="dataResource"></param>
                /// <param name="globalName"></param>
                public Enumerator(DataResource dataResource, string globalName)
                {
                    this.dataResource = dataResource;
                    this.globalName = globalName;
                }

                /// <summary>
                /// 
                /// </summary>
                DataItemResource IEnumerator<DataItemResource>.Current
                {
                    get { return current; }
                }

                /// <summary>
                /// 
                /// </summary>
                object IEnumerator.Current
                {
                    get { return current; }
                }

                /// <summary>
                /// 
                /// </summary>
                /// <returns></returns>
                bool IEnumerator.MoveNext()
                {
                    index++;
                    if (index < 1)
                    {
                        string globalName = this.globalName;
                        if (dataResource.MultiItems.TryGetByGlobal(globalName, out current))
                        {
                            return true;
                        }
                        throw new DataContextException(string.Format("Cannot find MultiItem from DataResource by GlobalName \"{0}\"", globalName));
                    }
                    return false;
                }

                /// <summary>
                /// 
                /// </summary>
                void IEnumerator.Reset()
                {
                    index = -1;
                    current = null;
                }

                /// <summary>
                /// 
                /// </summary>
                void IDisposable.Dispose()
                {
                }
            }
        }

        #endregion
    }
}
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
    /// 封装数据资源为表达式资源基类
    /// </summary>
    public abstract class DataResourceToExpressionResourceProvider: AbstractExpressionResourceProvider
    {
        private VariableSourceResourceProvider variableSources;
        private ParameterResourceProvider parameters;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected abstract DataResource DataResource { get; }

        /// <summary>
        /// 
        /// </summary>
        public override IVariableSourceResourceProvider VariableSources
        {
            get { return variableSources ??= new VariableSourceResourceProvider(DataResource); }
        }

        /// <summary>
        /// 
        /// </summary>
        public override IParameterResourceProvider Parameters
        {
            get { return parameters ??= new ParameterResourceProvider(DataResource); }
        }

        #region 变量资源提供器

        /// <summary>
        /// 变量资源提供器
        /// </summary>
        private sealed class VariableSourceResourceProvider : DataItemResourceVariableSourceProvider
        {
            private readonly DataResource dataResource;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="dataResource"></param>
            public VariableSourceResourceProvider(DataResource dataResource)
            {
                this.dataResource = dataResource;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="sourcePrefix"></param>
            /// <param name="dataItemResource"></param>
            /// <returns></returns>
            protected override bool TryGet(string sourcePrefix, out DataItemResource dataItemResource)
            {
                return dataResource.Items.TryGetByGlobal(sourcePrefix, out dataItemResource);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            protected override IEnumerator<DataItemResource> GetEnumerator()
            {
                return new DataItemResourceVariableSourceEnumerator(dataResource.Items.GetRecursiveEnumerator());
            }
        }

        #endregion

        #region 参数资源提供器

        /// <summary>
        /// 
        /// </summary>
        private sealed class ParameterResourceProvider : DataItemResourceParameterProvider
        {
            private readonly DataResource dataResource;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="dataResource"></param>
            public ParameterResourceProvider(DataResource dataResource)
            {
                this.dataResource = dataResource;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="name"></param>
            /// <param name="dataItemResource"></param>
            /// <returns></returns>
            protected override bool TryGet(string name, out DataItemResource dataItemResource)
            {
                return dataResource.Items.TryGetByGlobal(name, out dataItemResource);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            protected override IEnumerator<IParameter> GetEnumerator()
            {
                return new DataItemResourceParameterEnumerator(dataResource.Items.GetRecursiveEnumerator());
            }
        }

        #endregion
    }
}
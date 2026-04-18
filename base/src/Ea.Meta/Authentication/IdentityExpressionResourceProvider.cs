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

using Ea.Data;
using Ea.Expressive;
using System.Collections;
using System.Collections.Generic;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class IdentityExpressionResourceProvider : AbstractExpressionResourceProvider
    {
        private IdentityResourceProvider variables;

        /// <summary>
        /// 
        /// </summary>
        public override IVariableSourceResourceProvider VariableSources
        {
            get { return variables; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InnerInitialize(IRunningContext runningContext)
        {
            base.InnerInitialize(runningContext);
            variables = new IdentityResourceProvider(runningContext);
        }

        #region 内嵌类 - 身份证明资源提供器

        /// <summary>
        /// 身份证明资源提供器
        /// </summary>
        private sealed class IdentityResourceProvider : IVariableSourceResourceProvider
        {
            readonly DataItemResource current;
            private readonly List<DataItemResource> list;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            public IdentityResourceProvider(IRunningContext runningContext)
            {
                list = new List<DataItemResource>();
                IdentityBentitySpec bentitySpec;
                if (BentitySpec.TryGetValid<IdentityBentitySpec>(runningContext, out bentitySpec))
                {
                    current = bentitySpec.RunningDataItemResource;
                    list.Add(current);
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="sourcePrefix"></param>
            /// <param name="dataItemResource"></param>
            /// <returns></returns>
            bool IVariableSourceResourceProvider.TryGet(string sourcePrefix, out DataItemResource dataItemResource)
            {
                if (current == null)
                {
                    dataItemResource = null;
                    return false;
                }

                if (sourcePrefix == current.GlobalName || sourcePrefix == current.Alias)
                {
                    dataItemResource = current;
                    return true;
                }

                dataItemResource = null;
                return false;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            IEnumerator<DataItemResource> IEnumerable<DataItemResource>.GetEnumerator()
            {
                return list.GetEnumerator();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public IEnumerator GetEnumerator()
            {
                return list.GetEnumerator();
            }
        }

        #endregion
    }
}
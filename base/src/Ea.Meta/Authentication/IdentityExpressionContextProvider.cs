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
using System.Text;
using Ea.Authorization;
using Ea.Data;
using Ea.Expressive;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    sealed class IdentityExpressionContextProvider: IExpressionContextProvider
    {
        private readonly IdentityProvider variables = new IdentityProvider();

        /// <summary>
        /// 
        /// </summary>
        IVariableSourceProvider IExpressionContextProvider.VariableSources
        {
            get { return variables; }
        }

        /// <summary>
        /// 
        /// </summary>
        IParameterProvider IExpressionContextProvider.Parameters
        {
            get { return null; }
        }

        #region 身份证明提供器

        /// <summary>
        /// 
        /// </summary>
        sealed class IdentityProvider : IVariableSourceProvider
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="sourcePrefix"></param>
            /// <param name="variableSource"></param>
            /// <returns></returns>
            public bool TryGet(IRunningContext runningContext, string sourcePrefix, out IVariableSource variableSource)
            {
                IdentityBentitySpec spec = BentitySpec.Get<IdentityBentitySpec>(runningContext);
                DataItemResource dir = spec.RunningDataItemResource;

                if (sourcePrefix != dir.GlobalName && sourcePrefix != dir.Alias)
                {
                    variableSource = null;
                    return false;
                }

                Identity identity = Principal.Current.Identity;
                if (identity.Id.IsEmpty)
                {
                    // 未登录
                    variableSource = new Edata(spec.Bentity.Entity);
                }
                else
                {
                    Edata data;
                    if (Inquiry.TryGet(runningContext, spec.EntityName, identity.Id, out data))
                    {
                        variableSource = data;
                    }
                    else
                    {
                        // 已失效
                        variableSource = new Edata(spec.Bentity.Entity);
                    }
                }

                return true;
            }
        }

        #endregion
    }
}

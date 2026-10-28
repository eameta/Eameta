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
using Ea.Data;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class SystemParameterExpressionContextProvider: IExpressionContextProvider
    {
        private readonly SystemParameterProvider parameters = new SystemParameterProvider();

        IVariableSourceProvider IExpressionContextProvider.VariableSources
        {
            get { return null; }
        }

        IParameterProvider IExpressionContextProvider.Parameters
        {
            get { return parameters; }
        }

        #region 参数提供器

        /// <summary>
        /// 
        /// </summary>
        sealed class SystemParameterProvider : IParameterProvider
        {
            bool IParameterProvider.TryGet(IRunningContext runningContext, string name, out object value)
            {
                IParameter parameter;
                if (SystemParameterManager.GetManager(runningContext.Kernel).TryGet(name, out parameter))
                {
                    value = parameter.GetValue(runningContext, null);
                    return true;
                }

                value = null;
                return false;
            }
        }

        #endregion
    }
}

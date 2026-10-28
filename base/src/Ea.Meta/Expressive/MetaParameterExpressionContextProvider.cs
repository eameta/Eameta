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
using Ea.Customization;
using Ea.Data;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class MetaParameterExpressionContextProvider: IExpressionContextProvider
    {
        private readonly MetaParameterProvider parameters = new MetaParameterProvider();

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
        sealed class MetaParameterProvider : IParameterProvider
        {
            bool IParameterProvider.TryGet(IRunningContext runningContext, string name, out object value)
            {
                if (name.StartsWith(AbstractMetaParameter.META_PREFIX))
                {
                    Comb id = Plain.DeserializeComb(name.Substring(AbstractMetaParameter.META_PREFIX.Length));
                    MetaParameterValueCustom metaParameterValue;
                    if (runningContext.Service<ICustomService>().TryGet(runningContext, id.ToString(), out metaParameterValue))
                    {
                        value = metaParameterValue.TypedValue;
                        return true;
                    }

                    if (runningContext.Service<IMetaParameterService>().TryGet(id, out AbstractMetaParameter metaParameter))
                    {
                        value = metaParameter.GetDefaultValue(runningContext);
                        return true;
                    }
                }

                value = null;
                return false;
            }
        }

        #endregion
    }
}

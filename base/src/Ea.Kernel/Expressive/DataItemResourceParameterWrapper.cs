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
    public sealed class DataItemResourceParameterWrapper : IParameter
    {
        private readonly DataItemResource dataItemResource;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataItemResource"></param>
        public DataItemResourceParameterWrapper(DataItemResource dataItemResource)
        {
            ArgumentValidation.CheckNull(nameof(dataItemResource), dataItemResource);
            this.dataItemResource = dataItemResource;
        }

        /// <summary>
        /// 
        /// </summary>
        string IParameter.Name
        {
            get { return dataItemResource.GlobalName; }
        }

        /// <summary>
        /// 
        /// </summary>
        ParameterType IParameter.ParameterType
        {
            get { return ParameterType.Var; }
        }

        /// <summary>
        /// 是否是全局参数
        /// </summary>
        public bool IsGlobal
        {
            get { return false; }
        }

        /// <summary>
        /// 
        /// </summary>
        string IParameter.FriendlyName
        {
            get { return null; }
        }

        /// <summary>
        /// 
        /// </summary>
        Type IParameter.Type
        {
            get { return dataItemResource.Type; }
        }

        /// <summary>
        /// 获取数据类型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public DataType GetDataType(IRunningContext runningContext)
        {
            if (dataItemResource.TryGetSpec<DataType>(out DataType dataType))
            {
                return dataType;
            }
            else
            {
                return DataTypeFactory.Instance.Get(dataItemResource.Type, 0, 0, 0);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        object IParameter.GetValue(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return expressionContext.Parameters.Get(runningContext, dataItemResource.GlobalName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string IParameter.GetDisplayName(IRunningContext runningContext)
        {
            return dataItemResource.DisplayName.Get(runningContext);
        }
    }
}

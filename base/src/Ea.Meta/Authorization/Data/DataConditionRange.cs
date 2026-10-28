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
using Ea.Expressive;
using Ea.Globalization;
using Ea.Meta;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Authorization.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("f8599203-819c-4f1d-91e7-86ad75d8745d")] //039259f89c811d4f91e786ad75d8745d
    public sealed class DataConditionRange : DataRange
    {
        /// <summary>
        /// 筛选条件
        /// </summary>
        public Expression FilterCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override Expression GetCondition()
        {
            return FilterCondition;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            if (!Expression.IsNullOrEmpty(FilterCondition))
            {
                return FilterCondition.GetDisplayPlain(runningContext, Bentity.GetDynamicExpressionResource(runningContext));
            }
            return base.InnerGetDesigningPrompt(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnSetting(IRunningContext runningContext)
        {
            base.OnSetting(runningContext);

            if (Expression.IsNullOrEmpty(FilterCondition))
            {
                throw new ValidatingException(Resources.Ex_Ea_Authorization_Data_DataConditionRange_FilterConditionIsNull);
            }
        }
    }
}

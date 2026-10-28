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
using Ea.Data.Primitive;
using Ea.Xml;

namespace Ea.Expressive.MetaParameters
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("de177703-5b70-450e-9af1-e9860c170082")] //037717de705b0e459af1e9860c170082
    public sealed class BooleanMetaParameter : AbstractMetaParameter<Boolean>
    {
        /// <summary>
        /// 
        /// </summary>
        public BooleanMeaning Meaning
        {
            get;
            set;
        }

        /// <summary>
        /// 获取数据类型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override DataType GetDataType(IRunningContext runningContext)
        {
            return BooleanType.Default;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override string GetDefaultValueDisplayText(IRunningContext runningContext)
        {
            return GetValueDisplayText(runningContext, (bool)GetDefaultValue(runningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public override string GetValueDisplayText(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return GetValueDisplayText(runningContext, (bool)GetValue(runningContext, expressionContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private string GetValueDisplayText(IRunningContext runningContext, bool value)
        {
            return BooleanUtil.GetDisplayName(runningContext.Kernel, Meaning, value);
        }
    }
}

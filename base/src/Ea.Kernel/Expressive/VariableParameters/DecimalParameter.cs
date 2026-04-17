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
using Ea.Data.Primitive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive.VariableParameters
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DecimalParameter : AbstractVariableParameter
    {
        readonly DecimalType dataType;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="localName"></param>
        /// <param name="displayName"></param>
        /// <param name="precision"></param>
        /// <param name="scale"></param>
        public DecimalParameter(string localName, string displayName, byte precision, byte scale) : base(localName, displayName)
        {
            dataType = new DecimalType(precision, scale);
        }

        /// <summary>
        /// 
        /// </summary>
        public override Type Type => BaseTypeUtil.TypeDecimal;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override DataType GetDataType(IRunningContext runningContext)
        {
            // 分析小数位
            return dataType;
        }
    }
}

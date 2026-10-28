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
using Ea.Expressive;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    abstract class AbstractDateTimeOffsetBfieldExpressionShortcutSelect<TF> : AbstractFieldBfieldExpressionShortcutSelect<TF> where TF: AbstractFieldBfield
    {
        /// <summary>
        /// 绝对时间区分低精度与高精度，长度不一致的参数不能作为该字段的比较值
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        protected override bool IsMatch(IParameter parameter)
        {
            if (!base.IsMatch(parameter))
            {
                return false;
            }

            DataType bfieldDataType = Bfield.EntityField.DataType;
            DataType parameterDataType = parameter.GetDataType(RunningContext);
            if (bfieldDataType.LengthBased && parameterDataType.LengthBased)
            {
                return bfieldDataType.Length == parameterDataType.Length;
            }
            return true;
        }
    }
}

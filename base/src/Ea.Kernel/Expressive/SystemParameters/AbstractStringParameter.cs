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

namespace Ea.Expressive.SystemParameters
{
    /// <summary>
    /// 整数参数基类
    /// </summary>
    public abstract class AbstractStringParameter : AbstractSystemParameter
    {
        /// <summary>
        /// 数据类型
        /// </summary>
        public override sealed Type Type
        {
            get { return BaseTypeUtil.TypeString; }
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual int Length
        {
            get;
        }

        /// <summary>
        /// 获取数据类型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override sealed DataType GetDataType(IRunningContext runningContext)
        {
            return new StringType(Length);
        }
    }
}

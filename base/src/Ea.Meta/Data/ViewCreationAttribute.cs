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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class ViewCreationAttribute: Attribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        public ViewCreationAttribute(Type dataType)
        {
            DataType = dataType;
        }

        /// <summary>
        /// 精度位数
        /// </summary>
        public Type DataType
        {
            get;
        }

        /// <summary>
        /// 长度
        /// </summary>
        public int Length
        {
            get;
            set;
        }

        /// <summary>
        /// 精度
        /// </summary>
        public int Precision
        {
            get;
            set;
        }

        /// <summary>
        /// 小数位
        /// </summary>
        public int Scale
        {
            get;
            set;
        }
    }
}

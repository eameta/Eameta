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

using Ea.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class ApiAttribute: Attribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="method"></param>
        /// <param name="inputType">输入类型</param>
        /// <param name="outputType">输出类型</param>
        public ApiAttribute(WebRequestMethod method, Type inputType, Type outputType)
        {
            Method = method;
            InputType = inputType;
            OutputType = outputType;
        }

        /// <summary>
        /// 请求方式
        /// </summary>
        public WebRequestMethod Method
        {
            get;
        }

        /// <summary>
        /// 输入类型
        /// </summary>
        public Type InputType
        {
            get;
        }

        /// <summary>
        /// 输出类型
        /// </summary>
        public Type OutputType
        {
            get;
        }

        /// <summary>
        /// 输入的Json格式范例获取器类型，必须实现接口<see cref="IKernelGetter"/>
        /// </summary>
        public Type InputJsonGetterType
        {
            get;
            set;
        }

        /// <summary>
        /// 输出的Json格式范例获取器类型，必须实现接口<see cref="IKernelGetter"/>
        /// </summary>
        public Type OutputJsonGetterType
        {
            get;
            set;
        }
    }
}

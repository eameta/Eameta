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

namespace Ea.Expressive
{
    /// <summary>
    /// 函数表达式描述
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class FunctionExpressionAttribute: Attribute
    {
        /// <summary>
        /// 函数表达式描述
        /// </summary>
        /// <param name="token"></param>
        public FunctionExpressionAttribute(string token): this(token, typeof(object))
        {
        }

        /// <summary>
        /// 函数表达式描述
        /// </summary>
        /// <param name="token"></param>
        /// <param name="resultType"></param>
        public FunctionExpressionAttribute(string token, Type resultType)
        {
            Token = token;
            ResultType = resultType;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Token
        {
            get;
        }

        /// <summary>
        /// 返回值类型
        /// </summary>
        public Type ResultType
        {
            get;
        }

        /// <summary>
        /// 固定参数数量（<0表示参数无限，-1表示参数为0至无限；-2表示参数为1至无限）
        /// </summary>
        public int ArgCount
        {
            get;
            set;
        } = -1;

        /// <summary>
        /// 可选参数数量，即存在末尾参数可选参数，该参数的数量
        /// </summary>
        public int ArgOptional
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public FunctionCategory Category
        {
            get;
            set;
        } = FunctionCategory.Other;
    }
}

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

namespace Ea.Expressive
{
    /// <summary>
    /// 函数信息
    /// </summary>
    public sealed class FunctionInfo
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="attr"></param>
        internal FunctionInfo(Type type, FunctionExpressionAttribute attr)
        {
            Category = attr.Category;
            Type = type;
            Token = attr.Token;
            ResultType = attr.ResultType;
            ArgCount = attr.ArgCount;
            if (ArgCount >= 0)
            {
                ArgOptional = attr.ArgOptional;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public FunctionCategory Category
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Token
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type ResultType
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public int ArgCount
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public int ArgOptional
        {
            get;
        }
    }
}

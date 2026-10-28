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
using System.Threading;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 标记页面对应的操作类型
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class OperationResponderExtensionAttribute: Attribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        public OperationResponderExtensionAttribute(Type type)
        {
            Type = type;
        }

        /// <summary>
        /// 操作类型
        /// </summary>
        public Type Type
        {
            get;
        }
    }
}

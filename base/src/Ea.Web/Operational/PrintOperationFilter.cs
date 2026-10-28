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
using Ea.Data.Printing;
using Ea.Operational;

namespace Ea.Web.Operational
{
    /// <summary>
    /// 打印操作过滤器：属性选择器里只列出打印操作，可限定归属表。
    /// <para>
    /// 打印模板必须选择所属的打印操作，因此模板的设计页面用本过滤器给出候选
    /// （限定表时只列该表上的打印操作，避免选到别的表）。
    /// </para>
    /// </summary>
    public sealed class PrintOperationFilter : OperationFilter
    {
        /// <summary>
        /// 限定归属表（为空时不限）
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="args"></param>
        public override void AppendArgs(Kernel kernel, Stack<string> args)
        {
            base.AppendArgs(kernel, args);
            args.Push(EntityName ?? String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="args"></param>
        public override void LoadArgs(Kernel kernel, Stack<string> args)
        {
            base.LoadArgs(kernel, args);
            EntityName = args.Pop();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="operation"></param>
        /// <returns></returns>
        public override bool IsMatch(IRunningContext runningContext, Operation operation)
        {
            if (!(operation is PrintOperation printOperation))
            {
                return false;
            }

            return String.IsNullOrEmpty(EntityName) || printOperation.EntityName == EntityName;
        }
    }
}

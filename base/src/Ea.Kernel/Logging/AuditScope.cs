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

namespace Ea.Logging
{
    /// <summary>
    /// 审核日志作用域：把一段时间内的数据变更归入某个操作类型（例如导入）。
    /// </summary>
    public sealed class AuditScope : IDisposable
    {
        private static readonly AsyncLocal<AuditScope> current = new AsyncLocal<AuditScope>();

        private readonly AuditScope parent;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="action"></param>
        /// <param name="quantity"></param>
        /// <param name="detail"></param>
        private AuditScope(AuditAction action, int quantity, string detail)
        {
            Action = action;
            Quantity = quantity;
            Detail = detail;
            parent = current.Value;
        }

        /// <summary>
        /// 作用域内的操作类型
        /// </summary>
        public AuditAction Action
        {
            get;
        }

        /// <summary>
        /// 作用域内的数量
        /// </summary>
        public int Quantity
        {
            get;
        }

        /// <summary>
        /// 作用域说明
        /// </summary>
        public string Detail
        {
            get;
        }

        /// <summary>
        /// 当前异步流的作用域
        /// </summary>
        public static AuditScope Current
        {
            get { return current.Value; }
        }

        /// <summary>
        /// 进入作用域
        /// </summary>
        /// <param name="action"></param>
        /// <param name="quantity"></param>
        /// <param name="detail"></param>
        /// <returns></returns>
        public static AuditScope Begin(AuditAction action, int quantity = 1, string detail = null)
        {
            AuditScope scope = new AuditScope(action, quantity, detail);
            current.Value = scope;
            return scope;
        }

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
            current.Value = parent;
        }
    }
}

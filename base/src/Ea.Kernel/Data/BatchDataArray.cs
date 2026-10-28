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

using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 分批数据数组基类
    /// </summary>
    /// <typeparam name="TD">数组数据类型</typeparam>
    /// <typeparam name="TK">定位键类型</typeparam>
    public abstract class BatchDataArray<TD, TK>
    {
        private int total;
        private int count;
        private TK next;
        private TD[] items;

        /// <summary>
        /// 
        /// </summary>
        public int Total
        {
            get { return total; }
            set { total = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return count; }
            set { count = value; }
        }

        /// <summary>
        /// 下一批次定位键值
        /// </summary>
        public TK Next
        {
            get { return next; }
            set { next = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual TD[] Items
        {
            get { return items ??= new TD[0]; }
            set { items = value; }
        }

        /// <summary>
        /// 备注
        /// </summary>
        public string Comment
        {
            get;
            set;
        }
    }
}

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
using System.Threading.Tasks;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class UrlRewritingInfo
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="urlRewriting"></param>
        private UrlRewritingInfo(UrlRewriting urlRewriting)
        {
            LastModifyAt = urlRewriting.LastModifyAt;
            Hash = urlRewriting.Hash;
            ItemCount = urlRewriting.Items.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        public DateTime LastModifyAt
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Hash
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public int ItemCount
        {
            get;
        }

        /// <summary>
        /// 设置为运行状态，用于判断当前是否应该对路径进行重写
        /// </summary>
        /// <param name="urlRewriting"></param>
        internal static void SetRunning(UrlRewriting urlRewriting)
        {
            Running = new UrlRewritingInfo(urlRewriting);
        }

        /// <summary>
        /// 
        /// </summary>
        public static UrlRewritingInfo Running
        {
            get;
            private set;
        }
    }
}

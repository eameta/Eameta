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
using System.Diagnostics;
using System.Text;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 行选择
    /// </summary>
    [DebuggerDisplay( "First = {First}, Size = {Size}, TimeOut={Timeout}" )]
    public sealed class RowSelection
    {
        /// <summary>
        /// 未设定值
        /// </summary>
        public static readonly int NoValue = -1;
        
        private int first;
        private int size = NoValue;
        private int timeout = NoValue;

        /// <summary>
        /// 首行位置
        /// </summary>
        public int First
        {
            get { return first; }
            set { first = value; }
        }

        /// <summary>
        /// 最大行数
        /// </summary>
        public int Size
        {
            get { return size; }
            set { size = value; }
        }

        /// <summary>
        /// 超时
        /// </summary>
        public int Timeout
        {
            get { return timeout; }
            set { timeout = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Inspect()
        {
            StringBuilder builder = new StringBuilder();
            builder.Append( "from " ).Append( first )
                .Append( " limit " ).Append( size )
                .Append( " timeout " ).Append( timeout );
            return builder.ToString();
        }
    }
}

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
using System.Threading;

namespace Ea.Logging.Log4Net
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class LogLevelInfo
    {
        private long counter;
        private int error;
        private int fatal;

        /// <summary>
        /// 
        /// </summary>
        public long Counter
        {
            get { return counter; }
            set { counter = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Error
        {
            get { return error; }
            set { error = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Fatal
        {
            get { return fatal; }
            set { fatal = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal void Add()
        {
            counter++;
        }

        /// <summary>
        /// 
        /// </summary>
        internal void AddError()
        {
            Interlocked.Increment(ref counter);
            error++;
        }

        /// <summary>
        /// 
        /// </summary>
        internal void AddFatal()
        {
            Interlocked.Increment(ref counter);
            fatal++;
        }
    }
}

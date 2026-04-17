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

namespace Ea.Concurrent
{
    /// <summary>
    /// 支持并发且Lock-Free的计数器（Int64类型）
    /// </summary>
    [Serializable]
    public sealed class ConcurrentInt64Counter
    {
        private long value;

        /// <summary>
        /// 支持并发且Lock-Free的计数器（Int64类型）
        /// </summary>
        public ConcurrentInt64Counter() : this( 0L )
        {
        }

        /// <summary>
        /// 支持并发且Lock-Free的计数器（Int64类型）
        /// </summary>
        /// <param name="initial"></param>
        public ConcurrentInt64Counter(long initial)
        {
            value = initial;
        }

        /// <summary>
        /// 值
        /// </summary>
        public long Value
        {
            get { return value; }
        }

        /// <summary>
        /// 偏移指定量
        /// </summary>
        /// <param name="offset"></param>
        /// <returns></returns>
        public long Add(long offset)
        {
            long result = value;
            if (offset > 0L)
            {
                // 递增
                for(long i = 0; i < offset; i++)
                {
                    result = Interlocked.Increment(ref value);
                }
            }
            else if (offset < 0L)
            {
                // 递减
                long positiveOffset = -offset;
                for (long i = 0; i < positiveOffset; i++)
                {
                    result = Interlocked.Decrement(ref value);
                }
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public long Increment()
        {
            return Interlocked.Increment( ref value );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public long Decrement()
        {
            return Interlocked.Decrement( ref value );
        }
    }
}
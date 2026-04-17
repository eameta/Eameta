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
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 带筛选的可枚举集合
    /// </summary>
    public sealed class KeyValueFilterCollection<TKey, TValue>: IEnumerable<KeyValuePair<TKey, TValue>>
    {
        private readonly IEnumerable<KeyValuePair<TKey, TValue>> source;
        private readonly Predicate<KeyValuePair<TKey, TValue>> filter;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="source"></param>
        /// <param name="filter"></param>
        public KeyValueFilterCollection(IEnumerable<KeyValuePair<TKey, TValue>> source, Predicate<KeyValuePair<TKey, TValue>> filter)
        {
            ArgumentValidation.CheckNull(nameof(source), source);
            ArgumentValidation.CheckNull(nameof(filter), filter);

            this.source = source;
            this.filter = filter;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            return new Enumerator(source.GetEnumerator(), filter);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return new Enumerator(source.GetEnumerator(), filter);
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>
        {
            private readonly IEnumerator<KeyValuePair<TKey, TValue>> source;
            private readonly Predicate<KeyValuePair<TKey, TValue>> filter;

            public Enumerator(IEnumerator<KeyValuePair<TKey, TValue>> source, Predicate<KeyValuePair<TKey, TValue>> filter)
            {
                this.source = source;
                this.filter = filter;
            }

            public KeyValuePair<TKey, TValue> Current => source.Current;

            object IEnumerator.Current => source.Current;

            public void Dispose()
            {
                source.Dispose();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public bool MoveNext()
            {
                while (source.MoveNext())
                {
                    if (filter(source.Current))
                    {
                        return true;
                    }
                    else
                    {
                        continue;
                    }
                }
                return false;
            }

            public void Reset()
            {
                source.Reset();
            }
        }
    }
}

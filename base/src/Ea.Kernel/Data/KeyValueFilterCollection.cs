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

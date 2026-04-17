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
using System.Diagnostics;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DataMultiItem
    {
        private readonly Type type;
        private readonly string itemKey;
        private readonly string containerKey;
        private readonly IMultiData multiData;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="arrayList"></param>
        internal DataMultiItem(Type type, string itemKey, IList arrayList)
            :this(type, itemKey, new ArrayListReader(arrayList))
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="enumerable"></param>
        internal DataMultiItem(Type type, string itemKey, IEnumerable enumerable)
            : this(type, itemKey, new EnumerableReader(enumerable))
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="enumerator"></param>
        internal DataMultiItem(Type type, string itemKey, IEnumerator enumerator)
            : this(type, itemKey, new EnumeratorReader(enumerator))
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="multiData"></param>
        internal DataMultiItem(Type type, string itemKey, IMultiData multiData)
        {
#if DEBUG
            Debug.Assert(type != null);
            Debug.Assert(multiData != null);
#endif
            this.type = type;
            this.itemKey = itemKey ?? String.Empty;
            containerKey = DataItemResource.BuildContainerKey(type, itemKey);
            this.multiData = multiData;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get { return type; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string ItemKey
        {
            get { return itemKey; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string ContainerKey
        {
            get { return containerKey; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return multiData.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="index"></param>
        /// <returns></returns>
        public T Get<T>(int index)
        {
            try
            {
                return (T)multiData.Get(index);
            }
            catch (InvalidCastException ex)
            {
                throw new InvalidCastException("类型转换错误。", ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public object Get(int index)
        {
            return multiData.Get(index);
        }

        #region 多数据读取器

        private sealed class ArrayListReader:IMultiData
        {
            private readonly IList arrayList;

            public ArrayListReader(IList arrayList)
            {
                this.arrayList = arrayList;
            }

            /// <summary>
            /// 
            /// </summary>
            public int Count
            {
                get { return arrayList.Count; }
            }

            public object Get(int index)
            {
                return arrayList[index];
            }
        }

        private sealed class EnumerableReader:IMultiData
        {
            private readonly ArrayList arrayList;

            public EnumerableReader(IEnumerable enumerable)
            {
                arrayList = new ArrayList();
                foreach(object item in enumerable)
                {
                    arrayList.Add(item);
                }
            }

            public int Count
            {
                get { return arrayList.Count; }
            }

            public object Get(int index)
            {
                return arrayList[index];
            }
        }

        private sealed class EnumeratorReader : IMultiData
        {
            private readonly ArrayList arrayList;

            public EnumeratorReader(IEnumerator enumerator)
            {
                arrayList = new ArrayList();
                enumerator.Reset();
                while(enumerator.MoveNext())
                {
                    arrayList.Add(enumerator.Current);
                }
            }

            public int Count
            {
                get { return arrayList.Count; }
            }

            public object Get(int index)
            {
                return arrayList[index];
            }
        }
        #endregion
    }
}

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
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof (Bfield), true)]
    public sealed class BfieldCollection : IEnumerable<Bfield>, IXmlEnumerable, ISecondaryMetaModelEnumerable, IReorderable
    {
        private readonly Bentity owner;
        private readonly List<Bfield> list;
        private readonly Dictionary<string, Bfield> dictionary;
        private readonly Dictionary<Comb, Bfield> idDictionary;

        private IdCache idCache;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal BfieldCollection(Bentity owner)
        {
            ArgumentValidation.CheckNull(nameof(owner), owner);

            this.owner = owner;
            list = new List<Bfield>();
            dictionary = new Dictionary<string, Bfield>();
            idDictionary = new Dictionary<Comb, Bfield>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add( (Bfield)item );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        public void Add(Bfield bfield)
        {
            ArgumentValidation.CheckNull(nameof(bfield), bfield);
            if (String.IsNullOrEmpty(bfield.Name))
            {
                throw new EaException("字段的名称不能为空。");
            }

            if (dictionary.ContainsKey(bfield.Name))
            {
                throw new EaException(String.Format("表单{0}已经包含名称为{1}的字段。", owner.EntityName, bfield.Name));
            }

            dictionary.Add(bfield.Name, bfield);
            idDictionary.Add(bfield.Id, bfield);
            list.Add(bfield);

            bfield.Parent = owner;
            ClearCache();
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return list.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Contains(Comb id)
        {
            return idDictionary.ContainsKey(id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool Contains(string name)
        {
            ArgumentValidation.CheckEmpty(nameof(name), name);
            return dictionary.ContainsKey(name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool Contains<T>(string name) where T: Bfield
        {
            ArgumentValidation.CheckEmpty(nameof(name), name);
            if (dictionary.TryGetValue(name, out Bfield bfield))
            {
                return bfield is T;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public bool Contains<T>()
        {
            return CUtil.TrueForAny(dictionary.Values, delegate(Bfield bfield) { return bfield is T; });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public Bfield Get(string name)
        {
            ArgumentValidation.CheckEmpty(nameof(name), name);

            try
            {
                return dictionary[name];
            }
            catch (KeyNotFoundException notFoundException)
            {
                throw new EaException(String.Format("“{0}”表中找不到名称为“{1}”的字段。", owner.EntityName, name), notFoundException);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <returns></returns>
        public T Get<T>(string name) where T: Bfield
        {
            ArgumentValidation.CheckEmpty(nameof(name), name);
            try
            {
                Bfield bfield = dictionary[name];
                if (bfield is T result)
                {
                    return result;
                }
                throw CreateInvalidCastException(bfield, typeof(T), String.Format("“{0}”表中的字段“{1}”类型为“{2}”，不能作为“{3}”使用。", owner.EntityName, name, bfield.GetType().Name, typeof(T).Name));
            }
            catch (KeyNotFoundException ex)
            {
                throw new EaException(String.Format("“{0}”表中找不到名称为“{1}”的字段。", owner.EntityName, name), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="id"></param>
        /// <returns></returns>
        public T Get<T>(Comb id) where T : Bfield
        {
            ArgumentValidation.CheckEmpty(nameof(id), id);
            try
            {
                Bfield bfield = idDictionary[id];
                if (bfield is T result)
                {
                    return result;
                }
                throw CreateInvalidCastException(bfield, typeof(T), String.Format("“{0}”表中标识为“{1}”的字段“{2}”类型为“{3}”，不能作为“{4}”使用。", owner.EntityName, id, bfield.Name, bfield.GetType().Name, typeof(T).Name));
            }
            catch (KeyNotFoundException ex)
            {
                throw new EaException(String.Format("“{0}”表中找不到标识为“{1}”的字段。", owner.EntityName, id), ex);
            }
        }

        /// <summary>
        /// 创建字段类型不匹配的异常（携带字段所属表与期望类型的上下文，便于定位元数据）
        /// </summary>
        /// <param name="bfield">字段</param>
        /// <param name="targetType">期望的字段类型</param>
        /// <param name="message">异常消息</param>
        /// <returns></returns>
        private Exception CreateInvalidCastException(Bfield bfield, Type targetType, string message)
        {
            InvalidCastException inner = new InvalidCastException(String.Format("Unable to cast object of type '{0}' to type '{1}'.", bfield.GetType().FullName, targetType.FullName));
            try
            {
                return new MetaModelException(owner, message, inner);
            }
            catch (Exception)
            {
                // 表未初始化（如未设置 EntityName，无法生成元模型标识）时，退化为仅携带表/字段/类型上下文的异常
                return new EaException(message, inner);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public bool TryGet<T>(string name, out T bfield) where T: Bfield
        {
            ArgumentValidation.CheckEmpty(nameof(name), name);

            Bfield item;
            if (dictionary.TryGetValue(name, out item))
            {
                bfield = (T) item;
                return true;
            }

            bfield = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityItemName"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public bool TryGetByEntityItem(string entityItemName, out Bfield bfield)
        {
            Bfield result;

            // 快速判断
            if (TryGet(entityItemName, out result))
            {
                if (result.ContainsEntityFieldOrItem(entityItemName))
                {
                    bfield = result;
                    return true;
                }
            }

            foreach (Bfield member in this)
            {
                if (member.ContainsEntityFieldOrItem(entityItemName))
                {
                    bfield = member;
                    return true;
                }
            }

            bfield = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        public IdBfield Id
        {
            get { return GetIdCache().IdBfield; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IntIdBfield IntId
        {
            get { return GetIdCache().IntIdBfield; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public void Remove(string name)
        {
            ArgumentValidation.CheckEmpty(nameof(name), name);

            Bfield bfield;
            if (dictionary.TryGetValue(name, out bfield))
            {
                list.Remove(bfield);
                dictionary.Remove(name);
                idDictionary.Remove(bfield.Id);
                ClearCache();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private IdCache GetIdCache()
        {
            return idCache ??= new IdCache(this);
        }

        /// <summary>
        /// 
        /// </summary>
        private void ClearCache()
        {
            idCache = null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public IEnumerable<T> GetEnumerable<T>() where T: Bfield
        {
            foreach(Bfield bfield in list)
            {
                if (bfield is T typedBfield)
                {
                    yield return typedBfield;
                }
            }
        }

        #region IEnumerable 成员

        IEnumerator<Bfield> IEnumerable<Bfield>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        public IEnumerator GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion

        #region 内嵌类 - Id缓存

        /// <summary>
        /// 
        /// </summary>
        private sealed class IdCache
        {
            private readonly IdBfield idBfield;
            private readonly IntIdBfield intIdBfield;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="bfields"></param>
            public IdCache(IEnumerable<Bfield> bfields)
            {
                foreach(Bfield bfield in bfields)
                {
                    if (idBfield == null)
                    {
                        idBfield = bfield as IdBfield;
                        if (intIdBfield == null)
                        {
                            intIdBfield = bfield as IntIdBfield;
                            continue;
                        }
                        continue;
                    }
                    if (intIdBfield == null)
                    {
                        intIdBfield = bfield as IntIdBfield;
                        continue;
                    }
                    break;
                }
            }

            /// <summary>
            /// 
            /// </summary>
            public IdBfield IdBfield
            {
                get { return idBfield; }
            }

            /// <summary>
            /// 
            /// </summary>
            public IntIdBfield IntIdBfield
            {
                get { return intIdBfield; }
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ISecondaryMetaModel ISecondaryMetaModelEnumerable.Get(string index)
        {
            return Get(index);
        }

        #region IReorderable 成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="count"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        bool IReorderable.Move(int start, int count, int target)
        {
            return CUtil.Move(list, start, count, target);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="originalPositions"></param>
        void IReorderable.Reorder(int[] originalPositions)
        {
            CUtil.Reorder(list, originalPositions);
        }

        #endregion
    }
}
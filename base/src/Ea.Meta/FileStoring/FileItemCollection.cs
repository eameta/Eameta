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
using Ea.Data;
using Ea.Meta;
using Ea.Xml;

namespace Ea.FileStoring
{
    /// <summary>
    /// 文件项集合
    /// </summary>
    [XmlEnumerable(typeof(FileItem), true)]
    public sealed class FileItemCollection : IEnumerable<FileItem>, IXmlEnumerable, ISecondaryMetaModelEnumerable, IReorderable
    {
        private readonly FileSet owner;
        private readonly Dictionary<Comb, FileItem> dictionary = new Dictionary<Comb, FileItem>();
        private readonly List<FileItem> list = new List<FileItem>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal FileItemCollection(FileSet owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((FileItem)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(FileItem item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);
            ArgumentValidation.CheckEmpty(nameof(item.Id), item.Id);

            item.Parent = owner;
            dictionary.Add(item.Id, item);
            list.Add(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(Comb id)
        {
            FileItem item;
            if (dictionary.TryGetValue(id, out item))
            {
                list.Remove(item);
                return dictionary.Remove(id);
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return dictionary.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public FileItem Get(Comb id)
        {
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public FileItem NullSafeGet(Comb id)
        {
            FileItem item;
            return dictionary.TryGetValue(id, out item) ? item : null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out FileItem item)
        {
            return dictionary.TryGetValue(id, out item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="id"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGet<T>(Comb id, out T item) where T : FileItem
        {
            FileItem obj;
            if (dictionary.TryGetValue(id, out obj))
            {
                item = (T)obj;
                return true;
            }
            item = default(T);
            return false;
        }

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            foreach (FileItem item in this)
            {
                item.EnsureInitialized(runningContext);
            }
        }

        #endregion

        #region IEnumerator 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<FileItem> IEnumerable<FileItem>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion

        #region ISecondaryMetaModelEnumerable

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ISecondaryMetaModel ISecondaryMetaModelEnumerable.Get(string index)
        {
            return Get(Plain.DeserializeComb(index));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        void ISecondaryMetaModelEnumerable.Remove(string index)
        {
            Remove(Plain.DeserializeComb(index));
        }

        #endregion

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
            if (!CUtil.Move(list, start, count, target))
            {
                return false;
            }
            return true;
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

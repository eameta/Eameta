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
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Source
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(DataSource), true)]
    public sealed class DataSourceCollection: IEnumerable<DataSource>, IXmlEnumerable, ISecondaryMetaModelEnumerable
    {
        private readonly DataSources owner;
        private readonly Dictionary<Comb, DataSource> idDictionary = new Dictionary<Comb, DataSource>();
        private readonly List<DataSource> list = new List<DataSource>();
        private bool? isMultiple;

        private readonly Dictionary<string, DataSource> globalNameDictionary = new Dictionary<string, DataSource>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal DataSourceCollection(DataSources owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataSources Owner
        {
            get { return owner; }
        }

        /// <summary>
        /// 是否存在多数据源
        /// </summary>
        public bool IsMultiple
        {
            get
            {
                if (!Owner.EnableMultiple)
                {
                    return false;
                }

                if (isMultiple == null)
                {
                    isMultiple = CUtil.TrueForAny(list, source => source.IsMultiple);
                }
                return isMultiple.Value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get => idDictionary.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataSource"></param>
        public void Add(DataSource dataSource)
        {
            ArgumentValidation.CheckNull(nameof(dataSource), dataSource);
            if (!Owner.EnableMultiple)
            {
                dataSource.IsMultiple = false;
            }
            dataSource.Parent = Owner;
            idDictionary.Add(dataSource.Id, dataSource);
            list.Add(dataSource);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((DataSource) item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(Comb id)
        {
            if (idDictionary.TryGetValue(id, out DataSource source))
            {
                idDictionary.Remove(id);
                globalNameDictionary.Remove(source.GlobalName);
                list.Remove(source);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public DataSource Get(Comb id)
        {
            ArgumentValidation.CheckEmpty(nameof(id), id);
            return idDictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dataSource"></param>
        /// <returns></returns>
        public bool TryGet<T>(Comb id, out T dataSource) where T: DataSource
        {
            ArgumentValidation.CheckEmpty(nameof(id), id);
            if (idDictionary.TryGetValue(id, out DataSource temp))
            {
                dataSource = (T)temp;
                return true;
            }

            dataSource = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="globalName"></param>
        /// <param name="dataSource"></param>
        /// <returns></returns>
        public bool TryGet(string globalName, out DataSource dataSource)
        {
            ArgumentValidation.CheckNull(nameof(globalName), globalName);
            return globalNameDictionary.TryGetValue(globalName, out dataSource);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="globalName"></param>
        /// <param name="dataItemResource"></param>
        /// <returns></returns>
        public bool TryGet(string globalName, out DataItemResource dataItemResource)
        {
            ArgumentValidation.CheckNull(nameof(globalName), globalName);
            if (globalNameDictionary.TryGetValue(globalName, out DataSource dataSource))
            {
                dataItemResource = dataSource.DataItemResource;
                return true;
            }

            dataItemResource = null;
            return false;
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            CUtil.ForEach(list, delegate(DataSource source, int index) { source.Ordinal = index; });
            list.Sort(Sort);

            globalNameDictionary.Clear();
            foreach(DataSource dataSource in list)
            {
                globalNameDictionary.Add(dataSource.GlobalName, dataSource);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="source1"></param>
        /// <param name="source2"></param>
        /// <returns></returns>
        private static int Sort(DataSource source1, DataSource source2)
        {
            return source1.IsMultiple == source2.IsMultiple
                         ? Comparer<int>.Default.Compare(source1.Ordinal, source2.Ordinal)
                         : Comparer<bool>.Default.Compare(source1.IsMultiple, source2.IsMultiple);
        }

        #endregion

        #region IEnumerable 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<DataSource> GetEnumerator()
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
    }
}

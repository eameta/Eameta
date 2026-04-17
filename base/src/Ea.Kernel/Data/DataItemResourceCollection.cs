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
using Ea.Properties;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DataItemResourceCollection : IEnumerable<DataItemResource>
    {
        private readonly Dictionary<string, DataItemResource> dictionary = new ();
        private readonly Dictionary<string, DataItemResource> globals = new ();
        private readonly Dictionary<string, DataItemResource> aliasMap = new();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="isMulti"></param>
        internal DataItemResourceCollection(DataResource owner, bool isMulti)
        {
#if DEBUG
            Debug.AssertIsNotNull(owner);
#endif
            Owner = owner;
            IsMulti = isMulti;

            if (!isMulti && owner.CreatingType == DataResourceCreatingType.InheritFlatten)
            {
                Add<int>(DataResource.NAME_MULTI_INDEX)
                    .AddDisplayName("多数据项索引");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public DataResource Owner
        {
            get;
        }

        /// <summary>
        /// 是否是多数据项资源
        /// </summary>
        public bool IsMulti
        {
            get;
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
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public bool ContainsSpec<T>()
        {
            foreach(DataItemResource itemResource in this)
            {
                if (itemResource.ContainsSpec<T>())
                {
                    return true;
                }
            }
            return false;
        }

        #region 包含（除查找自身外，还递归向父级资源查找）

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public bool Contains<T>()
        {
            return InternalContains(typeof (T), String.Empty, DataItemResource.BuildContainerKey(typeof (T), string.Empty));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        public bool Contains<T>(string itemKey)
        {
            return InternalContains(typeof (T), itemKey ?? String.Empty, DataItemResource.BuildContainerKey(typeof (T), itemKey));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        public bool Contains(Type type, string itemKey)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return InternalContains(type, itemKey, DataItemResource.BuildContainerKey(type, itemKey));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="containerKey"></param>
        /// <returns></returns>
        internal bool InternalContains(Type type, string itemKey, string containerKey)
        {
            Debug.Assert(type != null);
            Debug.Assert(itemKey != null);
            Debug.Assert(containerKey != null);

            DataItemResource itemResource;
            return InternalTryGet(type, itemKey, containerKey, out itemResource);
        }

        /// <summary>
        /// 递归搜索数据项资源
        /// </summary>
        /// <param name="type"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public bool Contains(Type type, Predicate<DataItemResource> handler)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            ArgumentValidation.CheckNull(nameof(handler), handler);
            return InternalContains(type, handler);
        }

        /// <summary>
        /// 递归搜索数据项资源
        /// </summary>
        /// <param name="type"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        internal bool InternalContains(Type type, Predicate<DataItemResource> handler)
        {
#if DEBUG
            Debug.AssertIsNotNull(type);
            Debug.AssertIsNotNull(handler);
#endif

            // 本地搜索
            foreach (DataItemResource item in dictionary.Values)
            {
                if (item.Type == type && handler(item))
                {
                    return true;
                }
            }

            DataResource parent;
            if ((parent = Owner.Parent) != null)
            {
                if (IsMulti)
                {
                    // 当前是多数据项资源的情况下，如果没有进行过展平，就逐级向上查找
                    return Owner.CreatingType == DataResourceCreatingType.Inherit && parent.MultiItems.InternalContains(type, handler);
                }

                // 展平父级时，优先从父级的多数据项资源中查找
                if (Owner.CreatingType == DataResourceCreatingType.InheritFlatten)
                {
                    if (parent.MultiItems.InternalContains(type, handler))
                    {
                        return true;
                    }
                }

                // 否则从继续查找父级资源
                return parent.Items.InternalContains(type, handler);
            }

            return false;
        }

        #endregion

        #region 获取所属资源的标识
        
        /// <summary>
        /// 获取所属资源的拥有者标识
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        public Comb GetOwnerId(Type type, string itemKey)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return InternalGetOwnerId(type, itemKey ?? String.Empty, DataItemResource.BuildContainerKey(type, itemKey));
        }

        /// <summary>
        /// 获取所属资源的标识，找不到时返回空值
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="containerKey"></param>
        /// <returns></returns>
        internal Comb InternalGetOwnerId(Type type, string itemKey, string containerKey)
        {
#if DEBUG
            Debug.Assert(type != null);
            Debug.Assert(itemKey != null);
            Debug.Assert(containerKey != null);
#endif

            DataItemResource itemResource;
            if (InternalTryGet(type, itemKey, containerKey, out itemResource))
            {
                return itemResource.OwnerId;
            }
            throw new DataContextException(Formatter.String(Resources.Ex_Ea_Data_DataItemResourceCollection_NotFoundResourceId, type, itemKey));
        }

        /// <summary>
        /// 获取所属资源的标识
        /// </summary>
        /// <param name="isMulti"></param>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="ownerId"></param>
        /// <returns></returns>
        public bool TryGetOwnerId(bool isMulti, Type type, string itemKey, out Comb ownerId)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return InternalTryGetOwnerId(isMulti, type, itemKey ?? String.Empty, DataItemResource.BuildContainerKey(type, itemKey), out ownerId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isMulti"></param>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="containerKey"></param>
        /// <param name="ownerId"></param>
        /// <returns></returns>
        internal bool InternalTryGetOwnerId(bool isMulti, Type type, string itemKey, string containerKey, out Comb ownerId)
        {
#if DEBUG
            Debug.Assert(type != null);
            Debug.Assert(itemKey != null);
            Debug.Assert(containerKey != null);
#endif
            DataItemResource itemResource;
            if (InternalTryGet(type, itemKey, containerKey, out itemResource))
            {
                ownerId = itemResource.OwnerId;
                return true;
            }

            ownerId = default(Comb);
            return false;
        }

        #endregion

        #region 递归获取数据项资源

        /// <summary>
        /// 递归获取数据项资源
        /// </summary>
        /// <param name="itemKey"></param>
        /// <param name="itemResource"></param>
        /// <returns></returns>
        public bool TryGet<T>(string itemKey, out DataItemResource itemResource)
        {
            return InternalTryGet(typeof(T), itemKey ?? String.Empty, DataItemResource.BuildContainerKey(typeof(T), itemKey), out itemResource);
        }

        /// <summary>
        /// 递归获取数据项资源
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="itemResource"></param>
        /// <returns></returns>
        public bool TryGet(Type type, string itemKey, out DataItemResource itemResource)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return InternalTryGet(type, itemKey ?? String.Empty, DataItemResource.BuildContainerKey(type, itemKey), out itemResource);
        }

        /// <summary>
        /// 递归获取数据项资源
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="containerKey"></param>
        /// <param name="itemResource"></param>
        /// <returns></returns>
        internal bool InternalTryGet(Type type, string itemKey, string containerKey, out DataItemResource itemResource)
        {
#if DEBUG
            Debug.AssertIsNotNull(type);
            Debug.AssertIsNotNull(itemKey);
            Debug.AssertIsNotNull(containerKey);
#endif

            if (dictionary.TryGetValue(containerKey, out itemResource))
            {
                return true;
            }

            DataResource parent;
            if ((parent = Owner.Parent) != null)
            {
                if (IsMulti)
                {
                    // 当前是多数据项资源的情况下，如果没有进行过展平，就逐级向上查找
                    return Owner.CreatingType == DataResourceCreatingType.Inherit && parent.MultiItems.InternalTryGet(type, itemKey, containerKey, out itemResource);
                }

                // 展平父级时，优先从父级的多数据项资源中查找
                if (Owner.CreatingType == DataResourceCreatingType.InheritFlatten)
                {
                    if (parent.MultiItems.InternalTryGet(type, itemKey, containerKey, out itemResource))
                    {
                        return true;
                    }
                }

                // 否则从继续查找父级资源
                return parent.Items.InternalTryGet(type, itemKey, containerKey, out itemResource);
            }

            itemResource = null;
            return false;
        }

        /// <summary>
        /// 递归获取数据项资源
        /// </summary>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        public DataItemResource Get<T>(string itemKey)
        {
            return InternalGet(typeof (T), itemKey??String.Empty);
        }

        /// <summary>
        /// 递归获取数据项资源
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        internal DataItemResource InternalGet(Type type, string itemKey)
        {
#if DEBUG
            Debug.AssertIsNotNull(type);
            Debug.AssertIsNotNull(itemKey);
#endif
            DataItemResource dataItemResource;
            if (InternalTryGet(type, itemKey, DataItemResource.BuildContainerKey(type, itemKey), out dataItemResource))
            {
                return dataItemResource;
            }
            throw new DataContextException(Formatter.String(Resources.Ex_Ea_Data_DataItemResourceCollection_NotFoundByTypeKey, type, itemKey));
        }

        #endregion

        #region 本地是否包含指定数据项

        /// <summary>
        /// 本地是否包含指定数据项
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public bool LocalContains<T>()
        {
            return dictionary.ContainsKey(DataItemResource.BuildContainerKey(typeof (T), String.Empty));
        }

        /// <summary>
        /// 本地是否包含指定数据项
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        public bool LocalContains<T>(string itemKey)
        {
            return dictionary.ContainsKey(DataItemResource.BuildContainerKey(typeof (T), itemKey));
        }

        /// <summary>
        /// 本地是否包含指定标识数据项
        /// </summary>
        /// <param name="containerKey"></param>
        /// <returns></returns>
        internal bool InternalLocalContains(string containerKey)
        {
#if DEBUG
            Debug.AssertIsNotNull(containerKey);
#endif
            return dictionary.ContainsKey(containerKey);
        }

        /// <summary>
        /// 尝试本地获取指定标识数据项
        /// </summary>
        /// <param name="containerKey"></param>
        /// <param name="dataItemResource"></param>
        /// <returns></returns>
        internal bool InternalLocalTryGet(string containerKey, out DataItemResource dataItemResource)
        {
#if DEBUG
            Debug.AssertIsNotNull(containerKey);
#endif
            return dictionary.TryGetValue(containerKey, out dataItemResource);
        }

        /// <summary>
        /// 本地获取指定标识数据项
        /// </summary>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        public DataItemResource LocalGet<T>(string itemKey)
        {
            return InternalLocalGet(typeof(T), itemKey ?? String.Empty);
        }

        /// <summary>
        /// 本地获取指定标识数据项
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        internal DataItemResource InternalLocalGet(Type type, string itemKey)
        {
#if DEBUG
            Debug.AssertIsNotNull(type);
            Debug.AssertIsNotNull(itemKey);
#endif
            DataItemResource dataItemResource;
            if (dictionary.TryGetValue(DataItemResource.BuildContainerKey(type, itemKey), out dataItemResource))
            {
                return dataItemResource;
            }
            throw new DataContextException(Formatter.String(Resources.Ex_Ea_Data_DataItemResourceCollection_NotFoundByTypeKey, type, itemKey));
        }

        #endregion

        #region 按全局名称获取

        /// <summary>
        /// 按全局名称获取（递归向上获取）
        /// </summary>
        /// <param name="globalName"></param>
        /// <param name="itemResource"></param>
        /// <returns></returns>
        internal bool TryGetByGlobal(string globalName, out DataItemResource itemResource)
        {
            Debug.Assert(globalName != null);
            return (itemResource = RecursiveGetByGlobalName(globalName)) != null;
        }

        /// <summary>
        /// 按全局名称查找（递归向上查找）
        /// </summary>
        /// <param name="globalName"></param>
        /// <returns></returns>
        internal bool ContainsByGlobal(string globalName)
        {
            Debug.Assert(globalName != null);
            return RecursiveGetByGlobalName(globalName) != null;
        }

        /// <summary>
        /// 递归按全局名称获取
        /// </summary>
        /// <param name="globalName"></param>
        /// <returns></returns>
        private DataItemResource RecursiveGetByGlobalName(string globalName)
        {
            DataItemResource itemResource;

            // 优先从别名字典中获取
            if (aliasMap.TryGetValue(globalName, out itemResource))
            {
                return itemResource;
            }
            // 其次从全局名称字典中获取
            if (globals.TryGetValue(globalName, out itemResource))
            {
                return itemResource;
            }

            DataResource parent;
            if ((parent = Owner.Parent) != null)
            {
                if (IsMulti)
                {
                    // 当前是多数据项资源的情况下，如果没有进行过展平，就逐级向上查找
                    return Owner.CreatingType == DataResourceCreatingType.Inherit
                                 ? parent.MultiItems.RecursiveGetByGlobalName(globalName)
                                 : null;
                }

                // 展平父级时，从父级的多数据项资源中查找
                if (Owner.CreatingType == DataResourceCreatingType.InheritFlatten)
                {
                    if ((itemResource = parent.MultiItems.RecursiveGetByGlobalName(globalName)) != null)
                    {
                        return itemResource;
                    }
                }

                // 否则从继续查找父级资源
                return parent.Items.RecursiveGetByGlobalName(globalName);
            }

            return null;
        }

        #endregion

        #region 加入数据项资源

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        public DataItemResource Add(Type dataType)
        {
            ArgumentValidation.CheckNull(nameof(dataType), dataType);
            return AddItem(new DataItemResource(IsMulti, Owner.OwnerId, dataType, string.Empty, null));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public DataItemResource Add<T>()
        {
            return AddItem(new DataItemResource(IsMulti, Owner.OwnerId, typeof (T), string.Empty, null));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        public DataItemResource Add<T>(string itemKey)
        {
            DataItemResource.CheckKey(itemKey);
            return AddItem(new DataItemResource(IsMulti, Owner.OwnerId, typeof (T), itemKey, null));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="itemKey"></param>
        /// <param name="alias"></param>
        /// <returns></returns>
        public DataItemResource Add<T>(string itemKey, string alias)
        {
            DataItemResource.CheckKey(itemKey);
            return AddItem(new DataItemResource(IsMulti, Owner.OwnerId, typeof(T), itemKey, alias));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public DataItemResource Add(DataItemResource item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);
            DataItemResource.CheckKey(item.ItemKey);
            return AddItem(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private DataItemResource AddItem(DataItemResource item)
        {
            if (item.HasAlias)
            {
                if (Owner.Items.ContainsAlias(item.Alias) || Owner.MultiItems.ContainsAlias(item.Alias))
                {
                    throw new ArgumentException($"Data Item Resource's alias \"{item.Alias}\" has existed.");
                }
                aliasMap.Add(item.Alias, item);
            }
            dictionary.Add(item.ContainerKey, item);
            globals.Add(item.GlobalName, item);
            return item;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="alias"></param>
        /// <returns></returns>
        internal bool ContainsAlias(string alias)
        {
            return aliasMap.ContainsKey(alias);
        }

        /// <summary>
        /// 当前数据项资源集合是否有数据项资源是否与目标声明匹配
        /// </summary>
        /// <param name="dird"></param>
        /// <returns></returns>
        public bool IsMatch(DataItemResourceDeclaration dird, Func<DataItemResource, DataItemResourceDeclaration, bool> handler)
        {
            IEnumerator<DataItemResource> enumerator = GetRecursiveEnumerator();
            while (enumerator.MoveNext())
            {
                DataItemResource dir = enumerator.Current;
                if (dir.Type == dird.Type)
                {
                    if (handler(dir, dird))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        #region 数据项资源枚举器

        IEnumerator<DataItemResource> IEnumerable<DataItemResource>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<DataItemResource> GetRecursiveEnumerator()
        {
            return new RecursiveEnumerator(this);
        }

        #region 内嵌类 - 忽略重命名的递归式枚举器

        /// <summary>
        /// 忽略重命名的递归式枚举器
        /// </summary>
        private sealed class RecursiveEnumerator : IEnumerator<DataItemResource>
        {
            private readonly DataItemResourceCollection root;
            private DataItemResourceCollection currentItems;
            private IEnumerator<DataItemResource> currentEnumerator;
            private bool flattening;
            private bool multiClearing;

            public RecursiveEnumerator(DataItemResourceCollection currentItems)
            {
                root = currentItems;
                this.currentItems = currentItems;
                currentEnumerator = ((IEnumerable<DataItemResource>) currentItems).GetEnumerator();
            }

            public void Dispose()
            {
            }

            public bool MoveNext()
            {
                if (currentEnumerator.MoveNext())
                {
                    return true;
                }

                while (NextEnumerator())
                {
                    if (currentEnumerator.MoveNext())
                    {
                        return true;
                    }
                }

                return false;
            }

            /// <summary>
            /// 切换到下一个枚举器，找不到时返回假
            /// </summary>
            /// <returns></returns>
            private bool NextEnumerator()
            {
                return root.IsMulti ? NextEnumeratorOnMulti() : NextEnumeratorOnNormal();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            private bool NextEnumeratorOnMulti()
            {
                DataResource currentDataResource = currentItems.Owner;

                if (currentDataResource.CreatingType == DataResourceCreatingType.Inherit && currentDataResource.Parent != null)
                {
                    // 直接继承的情况下，继续在父级资源的多数据项资源中查找
                    currentItems = currentDataResource.Parent.MultiItems;
                    currentEnumerator = ((IEnumerable<DataItemResource>) currentItems).GetEnumerator();
                    return true;
                }

                // 否则上级的多数据项资源已被当前截断，不继续向上查找
                return false;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            private bool NextEnumeratorOnNormal()
            {
                DataResource currentDataResource = currentItems.Owner;

                if (flattening)
                {
                    // 当前处于展平情况下，所以需要同时查找普通数据项和多数据项资源。
                    // 查找顺序是先查找多数据项资源，然后查找普通数据项资源。
                    if (currentItems.IsMulti)
                    {
                        // 当前是多数据项资源，所以下一个应该是同级的普通数据项资源。
                        currentItems = currentDataResource.Items;
                        currentEnumerator = ((IEnumerable<DataItemResource>) currentItems).GetEnumerator();
                    }
                    else
                    {
                        // 当前是普通数据项资源，所以下一个应该是上级的多数据项资源。

                        DataResource parent = currentDataResource.Parent;
                        if (parent == null)
                        {
                            return false;
                        }

                        // 设置标志，上级不遍历多数据项，直到再次出现展平
                        if (currentDataResource.CreatingType == DataResourceCreatingType.InheritClearMulti)
                        {
                            // 本级清除多数据项时，不处理上级的多数据项
                            multiClearing = true;
                        }
                        else if (currentDataResource.CreatingType == DataResourceCreatingType.InheritFlatten)
                        {
                            // 本级展平多数据项时，需要处理上级的多数据项
                            multiClearing = false;
                        }

                        currentItems = multiClearing ? parent.Items : parent.MultiItems;
                        currentEnumerator = ((IEnumerable<DataItemResource>) currentItems).GetEnumerator();
                    }
                }
                else
                {
                    DataResource parent = currentDataResource.Parent;
                    if (parent == null)
                    {
                        return false;
                    }

                    if (currentDataResource.CreatingType == DataResourceCreatingType.InheritFlatten)
                    {
                        // 由于当前数据资源采用的展平式继承，所以向上查找时应同时查找普通数据项和多数据项资源。
                        flattening = true;
                        currentItems = parent.MultiItems;
                    }
                    else
                    {
                        currentItems = parent.Items;
                    }
                    currentEnumerator = ((IEnumerable<DataItemResource>) currentItems).GetEnumerator();
                }
                return true;
            }

            public void Reset()
            {
                currentItems = root;
                currentEnumerator = ((IEnumerable<DataItemResource>) root).GetEnumerator();
            }

            public DataItemResource Current
            {
                get { return currentEnumerator.Current; }
            }

            object IEnumerator.Current
            {
                get { return currentEnumerator.Current; }
            }
        }

        #endregion
    }
}
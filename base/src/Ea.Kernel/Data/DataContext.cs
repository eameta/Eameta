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
using Ea.Expressive;
using Ea.Properties;

namespace Ea.Data
{
    /// <summary>
    /// 层叠型数据上下文，多个数据上下文合在一起成为一个数据上下文
    /// </summary>
    /// <remarks>比较适合具有层次结构的控件的数据上下文</remarks>
    public sealed class DataContext
    {
        private readonly DataResource resource;
        private readonly DataContext parent;
        private readonly int indexInParent;
        private readonly Dictionary<string, DataItem> normals = new Dictionary<string, DataItem>();
        private readonly Dictionary<string, DataMultiItem> multies = new Dictionary<string, DataMultiItem>();
        private DataMultiItem defaultMulti;
        private readonly Comb timestamp;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="resource"></param>
        /// <param name="parent"></param>
        /// <param name="timestamp"></param>
        /// <param name="indexInParent"></param>
        public DataContext(DataResource resource, DataContext parent, Comb timestamp, int indexInParent)
        {
            ArgumentValidation.CheckNull(nameof(resource), resource);
            this.resource = resource;
            this.parent = parent;
            this.timestamp = timestamp;
            this.indexInParent = indexInParent;

            if (resource.CreatingType == DataResourceCreatingType.InheritFlatten && indexInParent >= 0)
            {
                Set<int>(DataResource.NAME_MULTI_INDEX, indexInParent);
            }
        }

        /// <summary>
        /// 数据资源
        /// </summary>
        public DataResource Resource
        {
            get { return resource; }
        }

        /// <summary>
        /// 
        /// </summary>
        public DataContext Parent
        {
            get { return parent; }
        }

        /// <summary>
        /// 当前数据上下文在上级数据上下文中的索引数（仅用于从上级数据上下文展平的情况）
        /// </summary>
        public int IndexInParent
        {
            get { return indexInParent; }
        }

        /// <summary>
        /// 时间戳
        /// </summary>
        public Comb Timestamp
        {
            get { return timestamp; }
        }

        #region 数据项获取

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T Get<T>()
        {
            return InternalGet<T>(String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        public T Get<T>(string itemKey)
        {
            return InternalGet<T>(itemKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        public object Get(Type type, string itemKey)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return InternalGet(type, itemKey, DataItemResource.BuildContainerKey(type, itemKey));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        internal T InternalGet<T>(string itemKey)
        {
            object value = InternalGet(typeof (T), itemKey, DataItemResource.BuildContainerKey(typeof (T), itemKey));
            try
            {
                return (T) value;
            }
            catch (InvalidCastException ex)
            {
                Type currentType = value?.GetType();
                string key = DataItemResource.BuildContainerKey(typeof (T), itemKey);
                throw new InvalidCastException(String.Format(Resources.Ex_Ea_Data_DataContext_ItemInvalidCast, key, currentType, typeof (T)), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="containerKey"></param>
        /// <returns></returns>
        private object InternalGet(Type type, string itemKey, string containerKey)
        {
            Debug.Assert(type != null);

            if (resource.Mapping != null
                && resource.Mapping.Items.TryGetByMappedContainerKey(containerKey, out DataItemResourceMapping dirm))
            {
                if (parent == null)
                {
                    throw new DataContextException(Formatter.String(Resources.Ex_Ea_Data_DataContext_MissingParentDataContext, resource.DebugInfo, resource.OwnerId));
                }
                return parent.InternalGet(type, dirm.ItemKey, dirm.ContainerKey);
            }

            DataItem dataItem;
            if (normals.TryGetValue(containerKey, out dataItem))
            {
                return dataItem.Value;
            }

            // 从上级数据上下文中获取
            if (parent != null)
            {
                // 如果是从上级数据上下文展平时，优先从上级的多数据源中获取
                if (resource.CreatingType == DataResourceCreatingType.InheritFlatten)
                {
                    object value;
                    if (parent.InternalTryGet(containerKey, indexInParent, out value))
                    {
                        return value;
                    }
                }

                // 注意处理本地重命名的情况
                return parent.InternalGet(type, itemKey, containerKey);
            }
            throw new EaException(Formatter.String(Resources.Ex_Ea_Data_DataContext_ItemNotFound, type, itemKey));
        }

        #region 按全局名称获取数据

        /// <summary>
        /// 按全局名称获取数据（也适用于别名）
        /// </summary>
        /// <param name="globalName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private bool InternalTryGetByGlobalName(string globalName, out object value)
        {
#if DEBUG
            Debug.AssertIsNotNull(globalName);
#endif

            bool isMulti;
            Comb ownerId;
            string containerKey;

            DataItemResource dataItemResource;
            if (Resource.Items.TryGetByGlobal(globalName, out dataItemResource))
            {
                isMulti = dataItemResource.IsMulti;
                ownerId = dataItemResource.OwnerId;
                containerKey = dataItemResource.ContainerKey;
            }
            else
            {
                if (!DataItemResource.TryParseGlobalName(globalName, out isMulti, out ownerId, out containerKey))
                {
                    value = null;
                    return false;
                }
            }

            if (isMulti)
            {
                // 向上找到展平为止
                DataContext flattern = this;
                while(flattern != null && flattern.Resource.CreatingType != DataResourceCreatingType.InheritFlatten)
                {
                    flattern = flattern.Parent;
                }
                if (flattern == null)
                {
                    value = null;
                    return false;
                }

                return flattern.InnerTryGetMultiple(ownerId, containerKey, flattern.IndexInParent, true, out value);
            }

            return InnerTryGetSingle(ownerId, containerKey, out value);
        }

        /// <summary>
        /// 根据资源标识以及容器标识获取单数据
        /// </summary>
        /// <param name="ownerId"></param>
        /// <param name="containerKey"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private bool InnerTryGetSingle(Comb ownerId, string containerKey, out object value)
        {
            if (resource.Mapping != null)
            {
                if (resource.Mapping.Items.TryGetByMappedContainerKey(containerKey, out DataItemResourceMapping dirm))
                {
                    containerKey = dirm.ContainerKey;
                    ownerId = dirm.OwnerId;
                    // 来自映射，尝试在上级查找
                    return parent.InnerTryGetSingle(ownerId, containerKey, out value);
                }
            }

            if (ownerId == Resource.OwnerId || ownerId.IsEmpty)
            {
                if (normals.TryGetValue(containerKey, out DataItem dataItem))
                {
                    value = dataItem.Value;
                    return true;
                }
            }

            if (parent == null)
            {
                value = null;
                return false;
            }

            // 如果为展平数据资源，优先在上级的多数据源中查找
            if (Resource.CreatingType == DataResourceCreatingType.InheritFlatten)
            {
                if (parent.InnerTryGetMultiple(ownerId, containerKey, IndexInParent, true, out value))
                {
                    return true;
                }
            }

            // 从上级数据上下文中获取
            return parent.InnerTryGetSingle(ownerId, containerKey, out value);
        }

        /// <summary>
        /// 根据资源标识以及容器标识获取单数据
        /// </summary>
        /// <param name="ownerId"></param>
        /// <param name="containerKey"></param>
        /// <param name="index"></param>
        /// <param name="firstFlag">查找起点标志</param>
        /// <param name="value"></param>
        /// <returns></returns>
        private bool InnerTryGetMultiple(Comb ownerId, string containerKey, int index, bool firstFlag, out object value)
        {
            if (resource.Mapping != null)
            {
                if (resource.Mapping.MultiItems.TryGetByMappedContainerKey(containerKey, out DataItemResourceMapping dirm))
                {
                    containerKey = dirm.ContainerKey;
                    ownerId = dirm.OwnerId;
                }
            }

            if (ownerId == Resource.OwnerId || ownerId.IsEmpty)
            {
                if (multies.TryGetValue(containerKey, out DataMultiItem dataMultiItem))
                {
                    value = dataMultiItem.Get(index);
                    return true;
                }
            }

            if (parent == null || (!firstFlag && Resource.CreatingType != DataResourceCreatingType.Inherit))
            {
                value = null;
                return false;
            }

            // 从上级数据上下文中获取
            return parent.InnerTryGetMultiple(ownerId, containerKey, index, false, out value);
        }

        #endregion

        #region 本地获取

        /// <summary>
        /// 本地获取
        /// </summary>
        /// <param name="itemResource"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool LocalTryGet(DataItemResource itemResource, out DataItem item)
        {
            ArgumentValidation.CheckNull(nameof(itemResource), itemResource);
            return normals.TryGetValue(itemResource.ContainerKey, out item);
        }

        #endregion

        #endregion

        #region 数据项包含

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public bool Contains<T>()
        {
            return InternalContains(typeof(T), String.Empty, DataItemResource.BuildContainerKey(typeof(T), string.Empty));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        public bool Contains<T>(string itemKey)
        {
            return InternalContains(typeof(T), itemKey, DataItemResource.BuildContainerKey(typeof(T), itemKey));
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
        internal bool InternalContains(Type type, string itemKey)
        {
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
#if DEBUG
            Debug.AssertIsNotNull(type);
#endif
            if (resource.Mapping != null)
            {
                if (resource.Mapping.Items.TryGetByMappedContainerKey(containerKey, out DataItemResourceMapping dirm))
                {
                    if (parent == null)
                    {
                        throw new DataContextException(Formatter.String(Resources.Ex_Ea_Data_DataContext_MissingParentDataContext, resource.DebugInfo, resource.OwnerId));
                    }
                    return parent.InternalContains(type, dirm.ItemKey, dirm.ContainerKey);
                }
            }

            if (normals.ContainsKey(containerKey))
            {
                return true;
            }

            // 从上级数据上下文查询
            if (parent != null)
            {
                // 从上级数据上下文展平时，优先查找父级的多数据项是否包含
                if (resource.CreatingType == DataResourceCreatingType.InheritFlatten)
                {
                    if (parent.InternalContainsMulti(type, itemKey, containerKey))
                    {
                        return true;
                    }
                }

                return parent.InternalContains(type, itemKey, containerKey);
            }

            return false;
        }

        #endregion

        #region 数据项设置

        /// <summary>
        /// 数据项设置（复杂数据请注意：
        /// 设置之后如果再修改数据的子属性值，则应该重新再调用设置，这是为了保持数据岛上的数据为最新数据）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        public void Set<T>(T value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            InternalSet(typeof (T), String.Empty, value);
        }

        /// <summary>
        /// 数据项设置（复杂数据请注意：
        /// 设置之后如果再修改数据的子属性值，则应该重新再调用设置，这是为了保持数据岛上的数据为最新数据）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="itemKey"></param>
        /// <param name="value"></param>
        public void Set<T>(string itemKey, T value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            InternalSet(typeof (T), itemKey, value);
        }

        /// <summary>
        /// 数据项设置（复杂数据请注意：
        /// 设置之后如果再修改数据的子属性值，则应该重新再调用设置，这是为了保持数据岛上的数据为最新数据）
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="value"></param>
        public void Set(Type type, string itemKey, object value)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            ArgumentValidation.CheckNull(nameof(value), value);
            InternalSet(type, itemKey, value);
        }

        /// <summary>
        /// 数据项设置（复杂数据请注意：
        /// 设置之后如果再修改数据的子属性值，则应该重新再调用设置，这是为了保持数据岛上的数据为最新数据）
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="value"></param>
        internal void InternalSet(Type type, string itemKey, object value)
        {
#if DEBUG
            Debug.AssertIsNotNull(type);
            Debug.AssertIsNotNull(value);
#endif

            DataItem dataItem = new DataItem(type, itemKey, value);
            DataItemResource dataItemResource;
            if (!resource.Items.InternalTryGet(type, itemKey, dataItem.ContainerKey, out dataItemResource))
            {
                throw new DataContextException(Formatter.String(Resources.Ex_Ea_Data_DataContext_ItemNotDeclaration, dataItem.ContainerKey));
            }

            if (dataItemResource.ContainsSpec<DataItemUpward>() && dataItemResource.OwnerId != Resource.OwnerId)
            {
                // 向上存储到声明上下文中
                Parent.InternalSet(type, itemKey, value);
            }
            else
            {
                // 不可向上存储到声明上下文中或当前就是声明上下文
                // 仅存储到本级
                normals[dataItem.ContainerKey] = dataItem;
            }
        }

        #endregion

        #region 多数据项获取

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="index"></param>
        /// <returns></returns>
        public T Get<T>(int index)
        {
            ArgumentValidation.CheckRange(nameof(index), index, 0, Int32.MaxValue);
            return InternalGet<T>(String.Empty, index);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="itemKey"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public T Get<T>(string itemKey, int index)
        {
            ArgumentValidation.CheckRange(nameof(index), index, 0, Int32.MaxValue);
            return InternalGet<T>(itemKey, index);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public object Get(Type type, string itemKey, int index)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            ArgumentValidation.CheckRange(nameof(index), index, 0, Int32.MaxValue);
            return InternalGetMultiItem(type, itemKey, DataItemResource.BuildContainerKey(type, itemKey)).Get(index);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="itemKey"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        internal T InternalGet<T>(string itemKey, int index)
        {
            Debug.Assert(index >= 0);

            string key = DataItemResource.BuildContainerKey(typeof (T), itemKey);
            return InternalGetMultiItem(typeof (T), itemKey, key).Get<T>(index);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="containerKey"></param>
        /// <returns></returns>
        internal DataMultiItem InternalGetMultiItem(Type type, string itemKey, string containerKey)
        {
#if DEBUG
            Debug.AssertIsNotNull(type);
            Debug.AssertIsNotNull(containerKey);
#endif
            if (resource.Mapping != null && resource.Mapping.MultiItems.Count > 0
                && resource.Mapping.MultiItems.TryGetByMappedContainerKey(containerKey, out DataItemResourceMapping dirm))
            {
                if (parent == null)
                {
                    throw new DataContextException(Formatter.String(Resources.Ex_Ea_Data_DataContext_MissingParentDataContext, resource.DebugInfo, resource.OwnerId));
                }
                return parent.InternalGetMultiItem(type, dirm.ItemKey, dirm.ContainerKey);
            }

            DataMultiItem multiItem;
            if (multies.TryGetValue(containerKey, out multiItem))
            {
                return multiItem;
            }

            if (parent != null)
            {
                if (resource.CreatingType == DataResourceCreatingType.Inherit)
                {
                    return parent.InternalGetMultiItem(type, itemKey, containerKey);
                }
            }

            throw new EaException(String.Format(Resources.Ex_Ea_Data_DataContext_MultiItemNotFound, containerKey));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="containerKey"></param>
        /// <param name="index"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private bool InternalTryGet(string containerKey, int index, out object value)
        {
#if DEBUG
            Debug.AssertIsNotNull(containerKey);
            Debug.Assert(index >= 0);
#endif
            if (resource.Mapping != null && resource.Mapping.MultiItems.Count > 0)
            {
                if (resource.Mapping.MultiItems.TryGetByMappedContainerKey(containerKey, out DataItemResourceMapping dirm))
                {
                    if (parent == null)
                    {
                        throw new DataContextException(Formatter.String(Resources.Ex_Ea_Data_DataContext_MissingParentDataContext, resource.DebugInfo, resource.OwnerId));
                    }
                    return parent.InternalTryGet(dirm.ContainerKey, index, out value);
                }
            }

            DataMultiItem multiItem;
            if (multies.TryGetValue(containerKey, out multiItem))
            {
                value = multiItem.Get(index);
                return true;
            }

            // 直接继承上级数据资源时，还应该在上级继续查找
            if (parent != null)
            {
                if (resource.CreatingType == DataResourceCreatingType.Inherit)
                {
                    return parent.InternalTryGet(containerKey, index, out value);
                }
            }

            value = null;
            return false;
        }

        #endregion

        #region 多数据项包含

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public bool ContainsMulti<T>()
        {
            return InternalContainsMulti(typeof (T), string.Empty, DataItemResource.BuildContainerKey(typeof (T), string.Empty));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        public bool ContainsMulti(Type type, string itemKey)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return InternalContainsMulti(type, itemKey ?? string.Empty, DataItemResource.BuildContainerKey(type, itemKey));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="containerKey"></param>
        /// <returns></returns>
        internal bool InternalContainsMulti(Type type, string itemKey, string containerKey)
        {
#if DEBUG
            Debug.AssertIsNotNull(type);
#endif
            if (resource.Mapping != null && resource.Mapping.MultiItems.Count > 0)
            {
                if (resource.Mapping.MultiItems.TryGetByMappedItemKey(type, itemKey, out DataItemResourceMapping dirm))
                {
                    if (parent == null)
                    {
                        throw new DataContextException(Formatter.String(Resources.Ex_Ea_Data_DataContext_MissingParentDataContext, resource.DebugInfo, resource.OwnerId));
                    }
                    return parent.InternalContainsMulti(type, dirm.ItemKey, dirm.ContainerKey);
                }
            }

            if (multies.ContainsKey(containerKey))
            {
                return true;
            }

            if (parent != null)
            {
                if (resource.CreatingType == DataResourceCreatingType.Inherit)
                {
                    return parent.InternalContainsMulti(type, itemKey, containerKey);
                }
            }

            return false;
        }

        #endregion

        #region 多数据项计数

        /// <summary>
        /// 多数据项计数
        /// </summary>
        /// <returns></returns>
        public int CountMulti()
        {
            if (resource.Mapping != null && resource.Mapping.MultiItems.Count > 0)
            {
                if (parent == null)
                {
                    throw new DataContextException(Formatter.String(Resources.Ex_Ea_Data_DataContext_MissingParentDataContext, resource.DebugInfo, resource.OwnerId));
                }
                return parent.CountMulti();
            }

            if (defaultMulti != null)
            {
                return defaultMulti.Count;
            }

            if (multies.Count > 0)
            {
                foreach (DataMultiItem multiItem in multies.Values)
                {
                    return (defaultMulti = multiItem).Count;
                }
            }

            if (parent != null)
            {
                if (resource.CreatingType == DataResourceCreatingType.Inherit)
                {
                    return parent.CountMulti();
                }
            }

            throw new DataContextException(Resources.Ex_Ea_Data_DataContext_CannotCountMulti);
        }

        #endregion

        #region 多数据项设置

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        public void SetMulti<T>(IEnumerable value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            if (value is IList)
            {
                InternalSetMulti(new DataMultiItem(typeof (T), string.Empty, (IList) value));
            }
            else
            {
                InternalSetMulti(new DataMultiItem(typeof (T), string.Empty, value));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        public void SetMulti<T>(IEnumerable<T> value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            if (value is IList)
            {
                InternalSetMulti(new DataMultiItem(typeof (T), string.Empty, (IList) value));
            }
            else
            {
                InternalSetMulti(new DataMultiItem(typeof (T), string.Empty, value));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        public void SetMulti<T>(IMultiData value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            InternalSetMulti(new DataMultiItem(typeof (T), string.Empty, value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="itemKey"></param>
        /// <param name="value"></param>
        public void SetMulti<T>(string itemKey, IList value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            InternalSetMulti(new DataMultiItem(typeof (T), itemKey, value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="itemKey"></param>
        /// <param name="value"></param>
        public void SetMulti<T>(string itemKey, IEnumerable value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            InternalSetMulti(new DataMultiItem(typeof (T), itemKey, value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="itemKey"></param>
        /// <param name="value"></param>
        public void SetMulti<T>(string itemKey, IEnumerator value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            InternalSetMulti(new DataMultiItem(typeof(T), itemKey, value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="itemKey"></param>
        /// <param name="value"></param>
        public void SetMulti<T>(string itemKey, IMultiData value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            InternalSetMulti(new DataMultiItem(typeof (T), itemKey, value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="value"></param>
        public void SetMulti(Type type, string itemKey, IList value)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            ArgumentValidation.CheckNull(nameof(value), value);
            InternalSetMulti(new DataMultiItem(type, itemKey, value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="value"></param>
        public void SetMulti(Type type, string itemKey, IEnumerable value)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            ArgumentValidation.CheckNull(nameof(value), value);
            InternalSetMulti(new DataMultiItem(type, itemKey, value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="value"></param>
        public void SetMulti(Type type, string itemKey, IEnumerator value)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            ArgumentValidation.CheckNull(nameof(value), value);
            InternalSetMulti(new DataMultiItem(type, itemKey, value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="value"></param>
        public void SetMulti(Type type, string itemKey, IMultiData value)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            ArgumentValidation.CheckNull(nameof(value), value);

            InternalSetMulti(new DataMultiItem(type, itemKey, value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataMultiItem"></param>
        internal void InternalSetMulti(DataMultiItem dataMultiItem)
        {
#if DEBUG
            Debug.AssertIsNotNull(dataMultiItem);
#endif

            if (!resource.MultiItems.InternalLocalContains(dataMultiItem.ContainerKey))
            {
                throw new DataContextException(Formatter.String(Resources.Ex_Ea_Data_DataContext_MultiItemNotDeclaration, dataMultiItem.ContainerKey));
            }
            multies[dataMultiItem.ContainerKey] = dataMultiItem;
        }

        #endregion

        /// <summary>
        /// 停用（仅标记，说明数据上下文不可靠）
        /// </summary>
        public bool Disabled
        {
            get;
            private set;
        }

        /// <summary>
        /// 设置为停用
        /// </summary>
        /// <returns></returns>
        public DataContext SetDisabled()
        {
            Disabled = true;
            return this;
        }

        /// <summary>
        /// 创建表达式上下文提供器
        /// </summary>
        /// <returns></returns>
        public IExpressionContextProvider CreateExpressionContextProvider()
        {
            return new ExpressionContextProvider(this);
        }

        #region 内嵌类 - 表达式资源提供器

        /// <summary>
        /// 表达式资源提供器
        /// </summary>
        private sealed class ExpressionContextProvider : IExpressionContextProvider
        {
            private readonly VariableSourceProvider variableSources;
            private readonly ParameterProvider parameters;

            public ExpressionContextProvider(DataContext dataContext)
            {
                variableSources = new VariableSourceProvider(dataContext);
                parameters = new ParameterProvider(dataContext);
            }

            IVariableSourceProvider IExpressionContextProvider.VariableSources
            {
                get { return variableSources; }
            }

            IParameterProvider IExpressionContextProvider.Parameters
            {
                get { return parameters; }
            }

            private sealed class VariableSourceProvider : IVariableSourceProvider
            {
                private readonly DataContext dataContext;

                public VariableSourceProvider(DataContext dataContext)
                {
                    this.dataContext = dataContext;
                }

                public bool TryGet(IRunningContext runningContext, string sourcePrefix, out IVariableSource variableSource)
                {
                    object value;
                    if(!string.IsNullOrEmpty(sourcePrefix) && dataContext.InternalTryGetByGlobalName(sourcePrefix, out value) && value is IVariableSource vs)
                    {
                        variableSource = vs;
                        return true;
                    }

                    variableSource = null;
                    return false;
                }
            }

            private sealed class ParameterProvider : IParameterProvider
            {
                private readonly DataContext dataContext;

                public ParameterProvider(DataContext dataContext)
                {
                    this.dataContext = dataContext;
                }

                public bool TryGet(IRunningContext runningContext, string name, out object value)
                {
                    return dataContext.InternalTryGetByGlobalName(name, out value);
                }
            }
        }

        #endregion
    }
}
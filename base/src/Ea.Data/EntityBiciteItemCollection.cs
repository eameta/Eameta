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

using System.Collections;
using System.Collections.Generic;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof (EntityBiciteItem))]
    [XmlEnumerableIgnoreDynamic(typeof (XmlIgnorePredict))]
    public sealed class EntityBiciteItemCollection : IEnumerable<EntityBiciteItem>, IXmlEnumerable
    {
        private readonly EntityBicite owner;
        private readonly Dictionary<string, EntityBiciteItem> dictionary = new Dictionary<string, EntityBiciteItem>();
        private readonly Dictionary<int, EntityBiciteItem> snDictionary = new Dictionary<int, EntityBiciteItem>();
        private readonly List<EntityBiciteItem> list = new List<EntityBiciteItem>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal EntityBiciteItemCollection(EntityBicite owner)
        {
#if DEBUG
            Debug.AssertIsNotNull(owner);
#endif
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get => list.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public EntityBiciteItem Get(string name)
        {
            return dictionary[name];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(EntityBiciteItem item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);
            item.Parent = owner;
            dictionary.Add(item.TargetEntityName, item);
            list.Add(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((EntityBiciteItem) item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        public bool Remove(string targetEntityName)
        {
            ArgumentValidation.CheckEmpty(nameof(targetEntityName), targetEntityName);
            EntityBiciteItem item;
            if (dictionary.TryGetValue(targetEntityName, out item))
            {
                dictionary.Remove(targetEntityName);
                list.Remove(item);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntityName"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGet(string targetEntityName, out EntityBiciteItem item)
        {
            return dictionary.TryGetValue(targetEntityName, out item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        public bool Contains(string targetEntityName)
        {
            ArgumentValidation.CheckEmpty(nameof(targetEntityName), targetEntityName);
            return dictionary.ContainsKey(targetEntityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntitySn"></param>
        /// <returns></returns>
        public bool Contains(int targetEntitySn)
        {
            return snDictionary.ContainsKey(targetEntitySn);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        public EntityBiciteItem this[string targetEntityName]
        {
            get { return dictionary[targetEntityName]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntitySn"></param>
        /// <returns></returns>
        public EntityBiciteItem this[int targetEntitySn]
        {
            get { return snDictionary[targetEntitySn]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<EntityBiciteItem> IEnumerable<EntityBiciteItem>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityConfigurator"></param>
        internal void InternalInitialize(IRunningContext runningContext, EntityConfigurator entityConfigurator)
        {
            foreach (EntityBiciteItem item in list)
            {
                item.Initialize(entityConfigurator);
                snDictionary.Add(item.TargetEntity.Sn, item);
            }
        }

        #region 内嵌类 - XML动态忽略判断

        /// <summary>
        /// XML动态忽略判断
        /// </summary>
        internal sealed class XmlIgnorePredict : IXmlEnumerableIgnoreDynamicPredict
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="xmlClass"></param>
            /// <param name="xmlProperty"></param>
            /// <param name="propertyInstance"></param>
            /// <param name="itemValue"></param>
            /// <returns></returns>
            public bool Predict(Kernel kernel, XmlClass xmlClass, XmlProperty xmlProperty, object propertyInstance, object itemValue)
            {
                return ((EntityBiciteItem) itemValue).FromTag;
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public bool IsSameTargets(EntityBiciteItemCollection target)
        {
            if (Count != target.Count)
            {
                return false;
            }

            foreach (EntityBiciteItem bi in this)
            {
                if (!target.Contains(bi.TargetEntityName))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
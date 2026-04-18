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
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Meta;
using Ea.Web.Iconic;
using Ea.Xml;

namespace Ea.Web.Nav
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("42d77403-ade7-4e46-bfd5-177ea4f3e5b3")] //0374d742e7ad464ebfd5177ea4f3e5b3
    public sealed class MenuRootItem : MenuItem, ISecondaryMetaModelEnumerable, IMenuRegion
    {
        private MenuTree tree;

        private Dictionary<Comb, MenuItem> itemCache;

        /// <summary>
        /// 
        /// </summary>
        public MenuRootItem()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tree"></param>
        internal MenuRootItem(MenuTree tree)
        {
            SetFramework(tree);
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override MenuTree Tree
        {
            get { return tree; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        internal void SetFramework(MenuTree value)
        {
            tree = value;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsDirectory
        {
            get { return true; }
        }

        /// <summary>
        /// 开始页
        /// </summary>
        public ResponderKey StartResponderKey
        {
            get;
            set;
        }

        /// <summary>
        /// 开始图标
        /// </summary>
        public IconKey StartIconKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public MenuItem Find(Comb id)
        {
            return ItemCache[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="meneItem"></param>
        /// <returns></returns>
        public bool TryFind(Comb id, out MenuItem meneItem)
        {
            return ItemCache.TryGetValue(id, out meneItem);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="responderKey"></param>
        /// <returns></returns>
        internal int Count(ResponderKey responderKey)
        {
            int counter = 0;
            foreach(MenuItem menuItem in ItemCache.Values)
            {
                ResponderMenuItem responderMenuItem = menuItem as ResponderMenuItem;
                if (responderMenuItem != null && responderMenuItem.ResponderKey == responderKey)
                {
                    counter++;
                }
            }
            return counter;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal int Count()
        {
            return ItemCache.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        private Dictionary<Comb, MenuItem> ItemCache
        {
            get { return itemCache ??= CreateItemCache(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private Dictionary<Comb, MenuItem> CreateItemCache()
        {
            TreeDepthFirstEnumerator<MenuItem> enumerator = new TreeDepthFirstEnumerator<MenuItem>(this);
            Dictionary<Comb, MenuItem> dictionary = new Dictionary<Comb, MenuItem>();
            while(enumerator.MoveNext())
            {
                MenuItem menuItem = (MenuItem) enumerator.Current;
                dictionary.Add(menuItem.Id, menuItem);
            }
            return dictionary;
        }

        /// <summary>
        /// 创建当前菜单的实例，并加入到父实例中
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="parentInstance"></param>
        /// <returns></returns>
        internal override MenuItemInstance BuildInstanceImpl(IRunningContext runningContext, HttpRequest httpRequest, MenuItemInstance parentInstance)
        {
            MenuItemInstance instance = CreateInstance(runningContext);

            if (parentInstance != null)
            {
                parentInstance.Children.Add(instance);
            }

            foreach(MenuItem child in Children)
            {
                child.BuildInstanceImpl(runningContext, httpRequest, instance);
            }

            return instance;
        }

        #region ISecondaryMetaModelEnumerable

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ISecondaryMetaModel ISecondaryMetaModelEnumerable.Get(string index)
        {
            return Find(Plain.DeserializeComb(index));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        void ISecondaryMetaModelEnumerable.Remove(string index)
        {
            MenuItem current = Find(Plain.DeserializeComb(index));
            current.Parent.Children.Remove(current.Id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return ItemCache.Values.GetEnumerator();
        }

        #endregion
    }
}
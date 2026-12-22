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
using Ea.Data;
using Ea.Web.Iconic;

namespace Ea.Web.Nav
{
    /// <summary>
    /// 
    /// </summary>
    public class MenuItemInstance : ITree
    {
        private MenuItemInstanceCollection children;

        /// <summary>
        /// 
        /// </summary>
        public string DisplayName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string DisplayShortName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public IconKey IconKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string AheadHtml
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string HRef
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Target
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public MenuItemInstance Parent
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public MenuItem Item
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public MenuItemInstanceCollection Children
        {
            get { return children ??= new MenuItemInstanceCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool HasChild
        {
            get { return children != null && children.Count > 0; }
        }

        #region ITree 接口方法

        /// <summary>
        /// 
        /// </summary>
        ITree ITree.Parent
        {
            get { return Parent; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int GetIndex()
        {
            return Parent == null ? -1 : Parent.Children.IndexOf(this);
        }

        /// <summary>
        /// 
        /// </summary>
        ITreeCollection ITree.Children
        {
            get { return Children; }
        }

        /// <summary>
        /// 遍历上级的坐标值
        /// </summary>
        /// <param name="coordinates"></param>
        private void RetrieveCoordinates(ICollection<int> coordinates)
        {
            if (Parent != null)
            {
                Parent.RetrieveCoordinates(coordinates);
            }

            int index = GetIndex();
            if (index >= 0)
            {
                coordinates.Add(index);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="coordinates"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        private MenuItemInstance Find(int[] coordinates, int index)
        {
            if (index >= coordinates.Length)
            {
                return null;
            }

            int local = coordinates[index];
            if (children == null || local >= children.Count || local < 0)
            {
                return null;
            }

            MenuItemInstance localResult = children[local];

            return index == coordinates.Length - 1 ? localResult : localResult.Find(coordinates, index + 1);
        }

        #endregion
    }
}

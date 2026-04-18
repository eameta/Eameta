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
using System.Text;
using Ea.Data;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 树形控件的子项控件
    /// </summary>
    [XmlSerializable]
    [Children]
    [SpecialParent(typeof(AbstractTreeControl), true)]
    [GuidAttribute("c2d77403-542c-4732-82d9-5bfdd4bf5398")] //0374d7c22c54324782d95bfdd4bf5398
    public sealed class TreeViewItem : Control, IDataContextFlattenControl
    {
        private int groupIndex;

        /// <summary>
        /// 树形控件的子项控件
        /// </summary>
        public TreeViewItem()
            : base(DataResourceCreatingType.InheritFlatten)
        {
        }

        /// <summary>
        /// 树形控件的子项控件
        /// </summary>
        /// <param name="groupIndex"></param>
        public TreeViewItem(int groupIndex)
            : base(DataResourceCreatingType.InheritFlatten)
        {
            this.groupIndex = groupIndex;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        int IDataContextFlattenControl.GetIndex()
        {
            return groupIndex;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        void IDataContextFlattenControl.SetIndex(int value)
        {
            groupIndex = value;
        }
    }
}

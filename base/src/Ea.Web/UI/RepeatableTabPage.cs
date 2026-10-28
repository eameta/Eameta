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

using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 可重复式标签页
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Typography)]
    [GuidAttribute("bdd77403-f047-4fa1-a215-7cf964b61c9f")] //0374d7bd47f0a14fa2157cf964b61c9f
    public class RepeatableTabPage : TabPage, IDataContextFlattenControl
    {
        private int groupIndex;

        /// <summary>
        /// 
        /// </summary>
        public RepeatableTabPage()
            : base(DataResourceCreatingType.InheritFlatten)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupIndex"></param>
        public RepeatableTabPage(int groupIndex)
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
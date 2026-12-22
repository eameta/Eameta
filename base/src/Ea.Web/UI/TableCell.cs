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
using Ea.UI;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [Children]
    [XmlSerializable]
    [HtmlTag(HtmlTag.Td)]
    [ControlTag(ControlTag.Repeatable)]
    [SpecialParent(typeof(TableColumn), true)]
    [GuidAttribute("bfd77403-c6e7-47f2-8f1d-5092d19092de")] //0374d7bfe7c6f2478f1d5092d19092de
    public class TableCell : AbstractHtmlContainerElementControl, IDataContextFlattenControl
    {
        /// <summary>
        /// 
        /// </summary>
        public TableCell() : base(HtmlTag.Td)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="controls"></param>
        public TableCell(params Control[] controls): this()
        {
            foreach(Control control in controls)
            {
                Controls.Add(control);
            }
        }

        /// <summary>
        /// 组索引，用于绑定顺序数据
        /// </summary>
        public int GroupIndex { get; private set; } = -1;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        int IDataContextFlattenControl.GetIndex()
        {
            return GroupIndex;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        void IDataContextFlattenControl.SetIndex(int value)
        {
            GroupIndex = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public TableCell SetGroupIndex(int value)
        {
            GroupIndex = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override TextAlign GetTextAlign()
        {
            TextAlign textAlign = base.GetTextAlign();
            if (textAlign != TextAlign.Auto)
            {
                return textAlign;
            }
            return ((TableCellContainer)Parent).Column.GetTextAlign();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal protected virtual Int32Dimension GetSize()
        {
            if (EntireRow)
            {
                return new Int32Dimension(Parent.Parent.Parent.Controls.Count, 1);
            }
            else
            {
                return Int32Dimension.Unit;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override DataResourceCreatingType DataResourceCreatingType
        {
            get
            {
                return GroupIndex < 0
                             ? (IsDesigningControl && ((TableCellContainer) Parent).Part == HtmlTablePart.Body)
                                    ? DataResourceCreatingType.InheritFlatten
                                    : DataResourceCreatingType.None
                             : DataResourceCreatingType.InheritFlatten;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public int RowIndex { get; internal set; } = -1;

        /// <summary>
        /// 占据整行
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool EntireRow
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        private Table Table
        {
            get => Parent.Parent.Parent.As<Table>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes value)
        {
            base.PrepareAttributeJustRender(value);
            if (EntireRow)
            {
                value.Add(HtmlAttribute.Colspan, (Table.Controls.Count + Table.ColOffset).ToString());
            }
        }
    }
}
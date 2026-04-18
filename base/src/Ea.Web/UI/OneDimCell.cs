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
using Ea.Web.UI.Designable;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 一维单元格
    /// </summary>
    [Children]
    [XmlSerializable]
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [SpecialParent(typeof (OneDimCellPanel), true)]
    [GuidAttribute("b9d77403-49af-49e9-a4d1-0b13093c6edc")] //0374d7b9af49e949a4d10b13093c6edc
    public class OneDimCell : AbstractHtmlContainerElementControl, ICustomMovement
    {
        /// <summary>
        /// 
        /// </summary>
        public OneDimCell() : base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="controls"></param>
        public OneDimCell(params Control[] controls) : this()
        {
            foreach (Control control in controls)
            {
                Controls.Add(control);
            }
        }

        /// <summary>
        /// 是否位于首行
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsFirstColumn
        {
            get;
            set;
        }

        /// <summary>
        /// 相邻关系
        /// </summary>
        [XmlIgnoreValue(OneDimCellAdjacentType.None)]
        public OneDimCellAdjacentType AdjacentType
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public OneDimCellEdgePosition EdgePosition
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(1)]
        public int Colspan
        {
            get;
            set;
        } = 1;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public OneDimCell SetColspan(int value)
        {
            Colspan = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(1)]
        public int Rowspan
        {
            get;
            set;
        } = 1;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public OneDimCell SetRowspan(int value)
        {
            Rowspan = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public OneDimCell SetIsFirstColumn(bool value)
        {
            IsFirstColumn = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public OneDimCell SetAdjacentType(OneDimCellAdjacentType value)
        {
            AdjacentType = value;
            return this;
        }

        /// <summary>
        /// 横坐标
        /// </summary>
        [XmlIgnore]
        public int X
        {
            get;
            internal set;
        } = -1;

        /// <summary>
        /// 纵坐标
        /// </summary>
        [XmlIgnore]
        public int Y
        {
            get;
            internal set;
        } = -1;

        #region 自定义移动，主要处理格子与下一个粘连一起移动的情况

        /// <summary>
        /// 获取前一个位置的索引
        /// </summary>
        /// <returns></returns>
        int ICustomMovement.GetPreviousIndex()
        {
            if (Parent == null)
            {
                return -1;
            }

            int index = Parent.Controls.IndexOf(this);
            int previousIndex = index - 1;
            if (previousIndex < 0)
            {
                return 0;
            }

            OneDimCell previous = (OneDimCell) Parent.Controls[previousIndex];
            return previous.AdjacentType == OneDimCellAdjacentType.BindingNext ? ((ICustomMovement) previous).GetPreviousIndex() : previousIndex;
        }

        /// <summary>
        /// 获取后一个位置的索引（注意是两次查找下一个，这个与后移的位置索引特点有关）
        /// </summary>
        /// <returns></returns>
        int ICustomMovement.GetNextIndex()
        {
            if (Parent == null)
            {
                return -1;
            }

            OneDimCell next = GetNotBindingNext(Parent.Controls);
            if (next == null)
            {
                return Parent.Controls.Count;
            }

            next = next.GetNotBindingNext(Parent.Controls) ;
            return next == null ? Parent.Controls.Count : Parent.Controls.IndexOf(next);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="siblings"></param>
        /// <returns></returns>
        private OneDimCell GetNotBindingNext(ControlCollection siblings)
        {
            int index = siblings.IndexOf(this);
            int nextIndex = index + 1;
            if (nextIndex < siblings.Count)
            {
                if (AdjacentType == OneDimCellAdjacentType.BindingNext)
                {
                    return nextIndex < siblings.Count ? siblings[nextIndex].As<OneDimCell>().GetNotBindingNext(siblings) : null;
                }
                return siblings[nextIndex].As<OneDimCell>();
            }
            return null;
        }

        /// <summary>
        /// 自定义移动，主要处理格子与下一个粘连一起移动的情况
        /// </summary>
        /// <param name="targetIndex"></param>
        void ICustomMovement.Move(int targetIndex)
        {
            if (Parent == null)
            {
                return;
            }
            new BindingNextMover(Parent.Controls).Move(Parent.Controls.IndexOf(this), targetIndex);
        }

        /// <summary>
        /// 可以处理粘连情况的移动器
        /// </summary>
        private sealed class BindingNextMover
        {
            private readonly ControlCollection cells;
            private readonly int[] groupCells;
            private readonly Duality<int, int>[] groups;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="cells"></param>
            public BindingNextMover(ControlCollection cells)
            {
                this.cells = cells;

                groupCells = new int[cells.Count];
                List<Duality<int, int>> groupList = new List<Duality<int, int>>();
                int groupCellCounter = 0;
                int groupCellStartIndex = 0;
                for(int i = 0; i < groupCells.Length; i++)
                {
                    groupCells[i] = groupList.Count;
                    groupCellCounter++;
                    if (cells[i].As<OneDimCell>().AdjacentType == OneDimCellAdjacentType.BindingNext)
                    {
                        continue;
                    }

                    groupList.Add(new Duality<int, int>(groupCellStartIndex, groupCellCounter));
                    groupCellCounter = 0;
                    groupCellStartIndex = i + 1;
                }

                // 补上最后一个格子
                if (groupCells.Length > 0 && groupCellCounter == 0)
                {
                    groupList.Add(new Duality<int, int>(groupCellStartIndex, 1));
                }
                groups = groupList.ToArray();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="currentIndex"></param>
            /// <param name="targetIndex"></param>
            public void Move(int currentIndex, int targetIndex)
            {
                if (currentIndex < 0 || currentIndex >= cells.Count || targetIndex < 0)
                {
                    return;
                }

                int currentGroupIndex = groupCells[currentIndex];
                // 最大值表示移动到最后
                int targetGroupIndex = targetIndex >= cells.Count ? int.MaxValue : groupCells[targetIndex];

                // 组号相同，无需移动（移动到后一组前也属于不移动）
                if (currentGroupIndex == targetGroupIndex || currentGroupIndex + 1 == targetGroupIndex)
                {
                    return;
                }

                Duality<int, int> currentGroup = groups[currentGroupIndex];
                Duality<int, int> targetGroup = targetGroupIndex == int.MaxValue ? null : groups[targetGroupIndex];

                targetIndex = targetGroup == null ? int.MaxValue : targetGroup.One;
                cells.Move(currentGroup.One, currentGroup.Two, targetIndex);
            }
        }

        #endregion

        #region 空格子属性

        /// <summary>
        /// 
        /// </summary>
        internal virtual bool IsEmpty
        {
            get { return false; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal static OneDimCell CreateEmpty()
        {
            return new EmptyOneDimCell();
        }

        #endregion

        #region 内嵌类 - 空白格子

        /// <summary>
        /// 
        /// </summary>
        private sealed class EmptyOneDimCell : OneDimCell
        {
            /// <summary>
            /// 
            /// </summary>
            internal override bool IsEmpty
            {
                get { return true; }
            }
        }

        #endregion
    }
}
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

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    sealed class TableCellContainer: Control, INamingContainer
    {
        private int resumeCellGroupCount;
        private readonly HtmlTablePart part;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="part"></param>
        internal TableCellContainer(HtmlTablePart part)
        {
            this.part = part;
        }

        /// <summary>
        /// 
        /// </summary>
        public HtmlTablePart Part
        {
            get { return part; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal TableColumn Column
        {
            get { return (TableColumn)Parent; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            /*
             * 注意：创建下级控件的动作必须放在数据绑定时。
             * 因为创建下级控件时可能会有数据绑定动作，或者注册数据绑定事件。
             * 如果在PreRender时创建下级控件，则会因为数据绑定早已调用而导致下级控件的数据绑定失效。
             */

            if (part != HtmlTablePart.Body)
            {
                return;
            }

            EnsureChildControls();

            TableColumn column = Column;
            int bodyRowGroupCount = Math.Max(0, column.Table.BodyRowGroupCount);

            int offset, count;

            // 发生过回发恢复
            if (resumeCellGroupCount > 0)
            {
                // 实际绑定数量小于回发数量，清除所有控件后重新创建，这是因为没有办法准确删除多出的控件
                if (bodyRowGroupCount < resumeCellGroupCount)
                {
                    Controls.Clear();
                    offset = 0;
                    count = bodyRowGroupCount;
                }
                else
                {
                    offset = resumeCellGroupCount;
                    count = bodyRowGroupCount - resumeCellGroupCount;
                }
            }
            else
            {
                // 没有发生过回发恢复，直接按照绑定数据量创建即可
                offset = 0;
                count = bodyRowGroupCount;
            }

            if (count > 0)
            {
                for (int i = 0; i < count; i++)
                {
                    column.CreateBodyGroup(offset + i);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            if (!(part == HtmlTablePart.Body && IsPostBack))
            {
                return;
            }

            resumeCellGroupCount = Column.Table.GetLatestPostBackGroupCount();
            TableColumn column = Column;
            for (int groupIndex = 0; groupIndex < resumeCellGroupCount; groupIndex++)
            {
                column.CreateBodyGroup(groupIndex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal List<List<TableCell>> GetCellsGroupByGroupIndex()
        {
            List<List<TableCell>> results = new List<List<TableCell>>();
            foreach(TableCell cell in Controls)
            {
                if (cell.GroupIndex < 0)
                {
                    continue;
                }
                else if (cell.GroupIndex >= results.Count)
                {
                    do
                    {
                        results.Add(new List<TableCell>());
                    } while (cell.GroupIndex >= results.Count);
                }

                results[cell.GroupIndex].Add(cell);
            }
            return results;
        }
    }
}

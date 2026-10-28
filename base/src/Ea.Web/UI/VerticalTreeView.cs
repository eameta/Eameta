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
    /// 垂直树（生长方向为垂直方向）
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Repeatable)]
    [Children(typeof(TreeViewItem), false, Repeatable = true)]
    [GuidAttribute("c2d77403-71cd-44a4-ae81-123ed09c1a04")] //0374d7c2cd71a444ae81123ed09c1a04
    public class VerticalTreeView : AbstractTreeControl
    {
        /// <summary>
        /// 垂直树（生长方向为垂直方向）
        /// </summary>
        public VerticalTreeView()
            : base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            if (IsDesigningControl)
            {
                foreach (TreeViewItem treeViewItem in Controls)
                {
                    treeViewItem.RenderControl(writer);
                }
                return;
            }

            ITree root = null;
            Dictionary<ITree, TreeViewItem> controlMap = new Dictionary<ITree, TreeViewItem>();
            foreach(TreeViewItem treeViewItem in Controls)
            {
                int groupIndex = ((IDataContextFlattenControl)treeViewItem).GetIndex();
                ITree currentTreeNode = DataContext.Get<ITree>(groupIndex);
                if (root == null)
                {
                    root = currentTreeNode;
                }

                controlMap.Add(currentTreeNode, treeViewItem);
            }

            if (root != null)
            {
                RenderNode(writer, controlMap, root, NodeSiblingPosition.Only);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="controlMap"></param>
        /// <param name="nodeData"></param>
        /// <param name="siblingPosition"></param>
        private void RenderNode(HtmlWriter writer, Dictionary<ITree, TreeViewItem> controlMap, ITree nodeData, NodeSiblingPosition siblingPosition)
        {
            writer.AddAttribute(HtmlAttribute.Class, "node");
            writer.RenderBeginTag(HtmlTag.Table);

            if (siblingPosition != NodeSiblingPosition.Only)
            {
                writer.RenderBeginTag(HtmlTag.Tr);

                string leftClassName = "node-head-left",
                         rightClassName = "node-head-right";
                switch(siblingPosition)
                {
                    case NodeSiblingPosition.First:
                        leftClassName += " node-head-left-first";
                        rightClassName += " node-head-right-first";
                        break;

                    case NodeSiblingPosition.Last:
                        leftClassName += " node-head-left-last";
                        rightClassName += " node-head-right-last";
                        break;
                }

                writer.AddAttribute(HtmlAttribute.Class, leftClassName);
                writer.RenderBeginTag(HtmlTag.Td);
                writer.Write("&nbsp;");
                // </td>
                writer.RenderEndTag();

                writer.AddAttribute(HtmlAttribute.Class, rightClassName);
                writer.RenderBeginTag(HtmlTag.Td);
                writer.Write("&nbsp;");
                // </td>
                writer.RenderEndTag();

                // </tr>
                writer.RenderEndTag();
            }

            writer.RenderBeginTag(HtmlTag.Tr);
            writer.AddAttribute(HtmlAttribute.Class, "node-body");
            writer.AddAttribute(HtmlAttribute.Colspan, "2");
            writer.RenderBeginTag(HtmlTag.Td);
            controlMap[nodeData].RenderControl(writer);
            // </td>
            writer.RenderEndTag();
            // </tr>
            writer.RenderEndTag();

            if (nodeData.Children.Count == 0)
            {
                // </table>
                writer.RenderEndTag();
                return;
            }

            // 子节点

            // 节点尾，用于连接子节点
            writer.RenderBeginTag(HtmlTag.Tr);

            writer.AddAttribute(HtmlAttribute.Class, "node-bottom-left");
            writer.RenderBeginTag(HtmlTag.Td);
            writer.Write("&nbsp;");
            // </td>
            writer.RenderEndTag();

            writer.AddAttribute(HtmlAttribute.Class, "node-bottom-right");
            writer.RenderBeginTag(HtmlTag.Td);
            writer.Write("&nbsp;");
            // </td>
            writer.RenderEndTag();

            // </tr>
            writer.RenderEndTag();

            // 子节点集合
            writer.RenderBeginTag(HtmlTag.Tr);
            writer.AddAttribute(HtmlAttribute.Class, "node-children-container");
            writer.AddAttribute(HtmlAttribute.Colspan, "2");
            writer.RenderBeginTag(HtmlTag.Td);

            writer.AddAttribute(HtmlAttribute.Class, "node-children");
            writer.RenderBeginTag(HtmlTag.Table);
            writer.RenderBeginTag(HtmlTag.Tr);
            int childCount = nodeData.Children.Count;
            int childIndex = 0;
            foreach (ITree child in nodeData.Children)
            {
                writer.AddAttribute(HtmlAttribute.Class, "node-child");
                writer.RenderBeginTag(HtmlTag.Td);
                NodeSiblingPosition childSiblingPosition = childCount == 1
                                                                             ? NodeSiblingPosition.Only
                                                                             : childIndex == 0
                                                                                    ? NodeSiblingPosition.First
                                                                                    : childIndex + 1 == childCount ? NodeSiblingPosition.Last : NodeSiblingPosition.Middle;
                RenderNode(writer, controlMap, child, childSiblingPosition);
                // </td>
                writer.RenderEndTag();
                childIndex++;
            }
            // </tr>
            writer.RenderEndTag();
            // </table>
            writer.RenderEndTag();

            // </td>
            writer.RenderEndTag();
            // </tr>
            writer.RenderEndTag();
            // </table>
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        private enum NodeSiblingPosition
        {
            /// <summary>
            /// 唯一成员
            /// </summary>
            Only,
            /// <summary>
            /// 第一个
            /// </summary>
            First,
            /// <summary>
            /// 中间
            /// </summary>
            Middle,
            /// <summary>
            /// 最后一个
            /// </summary>
            Last
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            AddCss(VerticalTreeViewCssName.Normal);
            Controls.Add(new TreeViewItem());
        }
    }
}

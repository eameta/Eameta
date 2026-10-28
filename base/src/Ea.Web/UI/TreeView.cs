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
using Ea.Data;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public class TreeView : AbstractTreeControl
    {
        /// <summary>
        /// 
        /// </summary>
        public TreeView()
            : base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (Toggleable)
            {
                IsShowClientId = true;
                Script.RegisterAfterJs(new JavascriptBuilder().JQuery((Control) this).Append(".treeView();"));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            int initialOpenLevel = GetInitialOpenLevel();
            int currentIndex = Int32.MinValue;
            LineType[] lineTypes = new LineType[50];
            int divCounter = 0;
            string spaceSrc = WebUtil.SPACE_GIF;

            ITree previousTreeNode = null;
            foreach(TreeViewItem item in Controls)
            {
                int groupIndex = ((IDataContextFlattenControl) item).GetIndex();
                ITree treeNode = DataContext.Get<ITree>(groupIndex);

                if (currentIndex != groupIndex)
                {
                    // 关闭之前的树节点头部
                    if (previousTreeNode != null)
                    {
                        // </td>
                        writer.RenderEndTag();
                        // </tr>
                        writer.RenderEndTag();
                        // </table>
                        writer.RenderEndTag();

                        // 如果当前节点有子节点，用div包装下级控件，以便
                        if (previousTreeNode.Children.Count > 0)
                        {
                            divCounter++;
                            if (Toggleable && divCounter > initialOpenLevel)
                            {
                                writer.AddAttribute(HtmlAttribute.Class, "c");
                            }
                            writer.RenderBeginTag(HtmlTag.Div);
                        }
                        else
                        {
                            // 关闭div
                            ITree node = previousTreeNode;
                            while (node.Parent != null)
                            {
                                if (TreeUtil.GetNextSibling(node) == null)
                                {
                                    // </div>
                                    writer.RenderEndTag();
                                    divCounter--;
                                }
                                else
                                {
                                    break;
                                }
                                node = node.Parent;
                            }
                        }
                    }

                    // 呈现树节点头部
                    RenderTreeNodeBegin(treeNode, initialOpenLevel, lineTypes, spaceSrc, writer);
                    currentIndex = groupIndex;
                    previousTreeNode = treeNode;
                }

                item.RenderControl(writer);
            }

            // 关闭最后一个节点
            if (currentIndex != Int32.MinValue)
            {
                // </td>
                writer.RenderEndTag();
                // </tr>
                writer.RenderEndTag();
                // </table>
                writer.RenderEndTag();

                if (divCounter > 0)
                {
                    for (int i = 0; i < divCounter; i++)
                    {
                        // </div>
                        writer.RenderEndTag();
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="treeNode"></param>
        /// <param name="initialOpenLevel"></param>
        /// <param name="lineTypeBuffer"></param>
        /// <param name="spaceSrc"></param>
        /// <param name="writer"></param>
        private void RenderTreeNodeBegin(ITree treeNode, int initialOpenLevel, LineType[] lineTypeBuffer, string spaceSrc, HtmlWriter writer)
        {
            // 计算线型
            int lineTypeLength = CalculateLineTypes(treeNode, lineTypeBuffer);

            // <table>
            if (Toggleable)
            {
                writer.AddAttribute("ea-coord", Plain.Serialize(TreeUtil.GetCoordinates(treeNode)));
            }
            writer.RenderBeginTag(HtmlTag.Table);
            // <tr>
            writer.RenderBeginTag(HtmlTag.Tr);

            // 呈现所有连接线
            for(int i = lineTypeLength - 1; i >= 0; i--)
            {
                string className = GetLineCssName(lineTypeBuffer[i], Toggleable);
                writer.AddAttribute(HtmlAttribute.Class, className == null ? "trl" : "trl " + className);
                // <td>
                writer.RenderBeginTag(HtmlTag.Td);

                // 图片
                writer.AddAttribute(HtmlAttribute.Src, spaceSrc);
                if (Toggleable && lineTypeLength > initialOpenLevel)
                {
                    writer.AddAttribute(HtmlAttribute.Class, "c");
                }
                writer.RenderBeginTag(HtmlTag.Img);
                writer.RenderEndTag();

                // </td>
                writer.RenderEndTag();
            }

            // 内容区开始
            writer.AddAttribute(HtmlAttribute.Class, "trc");
            writer.RenderBeginTag(HtmlTag.Td);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="lineType"></param>
        /// <param name="toggleable"></param>
        /// <returns></returns>
        private static string GetLineCssName(LineType lineType, bool toggleable)
        {
            if ((lineType & LineType.Leaf) == 0)
            {
                // 非叶子，空白（0头线），或竖直线（一头线）
                return (lineType & LineType.HasNext) == 0 ? null : "trl-1";
            }

            // 叶子
            if (toggleable && (lineType & LineType.HasChild) > 0)
            {
                // 三头或两头线，且有子节点
                return (lineType & LineType.HasNext) > 0 ? "trl-3c trl-i" : "trl-2c trl-i";
            }

            // 三头或两头线
            return (lineType & LineType.HasNext) > 0 ? "trl-3" : "trl-2";
        }

        /// <summary>
        /// 计算线型
        /// </summary>
        /// <param name="treeNode"></param>
        /// <param name="lineTypeBuffer"></param>
        /// <returns></returns>
        private int CalculateLineTypes(ITree treeNode, LineType[] lineTypeBuffer)
        {
            // 分析叶子线型
            LineType leafLineType = LineType.Leaf;
            if (treeNode.Children.Count > 0)
            {
                leafLineType |= LineType.HasChild;
            }
            if (TreeUtil.GetNextSibling(treeNode) != null)
            {
                leafLineType |= LineType.HasNext;
            }
            lineTypeBuffer[0] = leafLineType;

            // 逐级往上分析
            int index = 1;
            ITree parentNode = treeNode.Parent;
            while(parentNode != null)
            {
                LineType lineType = LineType.None;
                if (TreeUtil.GetNextSibling(parentNode) != null)
                {
                    lineType |= LineType.HasNext;
                }
                lineTypeBuffer[index] = lineType;

                parentNode = parentNode.Parent;
                index++;
            }

            return index;
        }

        #region 内嵌类 - 连接线型

        /// <summary>
        /// 连接线型
        /// </summary>
        [Flags]
        private enum LineType
        {
            /// <summary>
            /// 空白
            /// </summary>
            None = 0,
            /// <summary>
            /// 叶子线，否则为连接线
            /// </summary>
            Leaf = 0x1,
            /// <summary>
            /// 是否有下一个
            /// </summary>
            HasNext = 0x2,
            /// <summary>
            /// 是否有子节点
            /// </summary>
            HasChild = 0x4
        }

        #endregion
    }
}
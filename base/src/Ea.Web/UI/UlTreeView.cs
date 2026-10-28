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
using Ea.Json;
using Ea.Xml;

namespace Ea.Web.UI;

/// <summary>
/// 
/// </summary>
[HtmlTag(HtmlTag.Ul)]
[ControlTag(ControlTag.Repeatable)]
[Children(typeof(TreeViewItem), false, Repeatable = true)]
[XmlSerializable]
[GuidAttribute("c2d77403-d457-464d-8bc0-9f98a8ae82f4")] //0374d7c257d44d468bc09f98a8ae82f4
public sealed class UlTreeView : AbstractTreeControl
{
    /// <summary>
    /// 
    /// </summary>
    public UlTreeView() : base(HtmlTag.Ul)
    {
    }

    /// <summary>
    /// 排它开合
    /// </summary>
    public bool Exclusive
    {
        get;
        set;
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
            JsonObject options = new JsonObject()
                .AddValue("exclusive", Exclusive)
                .AddValue("openLevel", GetInitialOpenLevel());
            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".ulTreeView(").Append(options).Append(");"));
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="writer"></param>
    protected override void RenderChildrenOnDesigning(HtmlWriter writer)
    {
        base.RenderChildren(writer);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="writer"></param>
    protected override void RenderChildren(HtmlWriter writer)
    {
        int beginUnclosedTagCount = writer.UnclosedTagCount;

        try
        {
            Stack<ITree> parentTreeNodes = new Stack<ITree>();
            ITree previousTreeNode = null;
            foreach (TreeViewItem treeViewItem in Controls)
            {
                int groupIndex = ((IDataContextFlattenControl)treeViewItem).GetIndex();
                ITree currentTreeNode = DataContext.Get<ITree>(groupIndex);

                if (IgnoreRoot && groupIndex == 0)
                {
                    parentTreeNodes.Push(currentTreeNode);
                    continue;
                }

                if (previousTreeNode == null)
                {
                    // 首节点
                }
                else if (previousTreeNode == currentTreeNode.Parent)
                {
                    // 下级节点（即从上级节点到下级节点）
                    // 压栈
                    parentTreeNodes.Push(previousTreeNode);
                    // 子节点包装层
                    writer.RenderBeginTag(HtmlTag.Ul);
                }
                else if (previousTreeNode.Parent != currentTreeNode.Parent)
                {
                    // 当前节点与前一节点没有共同上级
                    // 先关闭当前节点 </li>
                    writer.RenderEndTag();
                    // 逐一退栈到有共同上级为止
                    do
                    {
                        previousTreeNode = parentTreeNodes.Pop();
                        // 关闭该层子节点包装层 </ul>
                        writer.RenderEndTag();
                        // 关闭该层节点 </li>
                        writer.RenderEndTag();
                    } while (parentTreeNodes.Count > 0 && previousTreeNode.Parent != currentTreeNode.Parent);
                }
                else
                {
                    // 同级节点
                    // </li>
                    writer.RenderEndTag();
                }

                writer.RenderBeginTag(HtmlTag.Li);
                treeViewItem.RenderControl(writer);
                // 记录当前节点为上一节点
                previousTreeNode = currentTreeNode;
            }
        }
        finally
        {
            // 确保本控件不产生未关闭标签
            int uncloseTagCount = writer.UnclosedTagCount - beginUnclosedTagCount;
            if (uncloseTagCount > 0)
            {
                writer.RenderEndTag(uncloseTagCount);
            }
        }
    }
}

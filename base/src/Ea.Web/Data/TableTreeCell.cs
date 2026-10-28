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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Xml;
using Ea;
using Ea.Expressive;
using log4net.Core;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Children]
    [XmlSerializable]
    [HtmlTag(HtmlTag.Td)]
    [ControlTag(ControlTag.Repeatable)]
    [SpecialParent(typeof (TableColumn), true)]
    [GuidAttribute("92056d03-96d6-4f03-bd70-b54d3d48ca20")] //036d0592d696034fbd70b54d3d48ca20
    public sealed class TableTreeCell : TableCell, IEdataControl
    {
        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        [XmlIgnoreValue("")]
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string JoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 层级偏移
        /// </summary>
        public Expression LevelOffset
        {
            get;
            set;
        }

        /// <summary>
        /// 级宽度，单位是rem
        /// </summary>
        public decimal LevelWidth
        {
            get;
            set;
        } = 2m;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(0)]
        public int TreecodeSectionSize
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string TreecodeFieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string ChildCountFieldName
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

            Edata data = DataContext.Get<Edata>(DataName);
            EntityTree entityTree = data.Entity.Tree;

            Table table = (Table)Parent.Parent.Parent;
            TableRow tr = table.Rows.EnsureRow(GroupIndex);
            if (entityTree != null)
            {
                // 层次数据方式
                tr.AddAttribute("tid", BuildId(data.GetString(entityTree.TreecodeFieldName), entityTree.TreecodeSectionSize));
                tr.AddAttribute("pid", BuildParentId(data.GetString(entityTree.TreecodeFieldName), entityTree.TreecodeSectionSize));

                if (data.GetInt32(entityTree.ChildCountFieldName) > 0)
                {
                    tr.AddCss("branch", "open", "show");
                }
                else
                {
                    tr.AddCss("leaf", "open", "show");
                }
            }
            else if (!string.IsNullOrEmpty(TreecodeFieldName))
            {
                // 类层次数据方式，不是标准层次数据，但有Treecode和ChildCount
                tr.AddAttribute("tid", BuildId(data.GetString(TreecodeFieldName), TreecodeSectionSize));
                tr.AddAttribute("pid", BuildParentId(data.GetString(TreecodeFieldName), TreecodeSectionSize));

                if (data.GetInt32(ChildCountFieldName) > 0)
                {
                    tr.AddCss("branch", "open", "show");
                }
                else
                {
                    tr.AddCss("leaf", "open", "show");
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="treecode"></param>
        /// <param name="sectionSize"></param>
        /// <returns></returns>
        private static string BuildId(string treecode, int sectionSize)
        {
            StringBuilder builder = new StringBuilder();
            int level = 1;
            while(level * sectionSize <= treecode.Length)
            {
                builder.Append(treecode[((level - 1) * sectionSize)..(level * sectionSize)])
                    .Append(Formatter.DOT_CHAR);
                level++;
            }

            if (builder.Length > 0)
            {
                // 增加判断零长度，避免设置负值
                builder.Length = builder.Length - 1;
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="treecode"></param>
        /// <param name="sectionSize"></param>
        /// <returns></returns>
        private static string BuildParentId(string treecode, int sectionSize)
        {
            StringBuilder builder = new StringBuilder();
            int level = 1;
            while (level * sectionSize < treecode.Length)
            {
                builder.Append(treecode[((level - 1) * sectionSize)..(level * sectionSize)])
                    .Append(Formatter.DOT_CHAR);
                level++;
            }
            if (builder.Length > 0)
            {
                builder.Length = builder.Length - 1;
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            if (!IsDesigningControl)
            {
                Edata data = DataContext.Get<Edata>(DataName);
                int levelOffset = 0;
                if (!Expression.IsNullOrEmpty(LevelOffset))
                {
                    levelOffset = LevelOffset.Evaluate<int>(RunningContext, CreateExpressionContext());
                }

                int level;
                if (data.Entity.Tree != null)
                {
                    EntityTree entityTree = data.Entity.Tree;
                    level = data.GetInt32(entityTree.LevelFieldName) + levelOffset;
                }
                else if (!string.IsNullOrEmpty(TreecodeFieldName))
                {
                    level = data.GetString(TreecodeFieldName).Length / TreecodeSectionSize + levelOffset;
                }
                else
                {
                    base.RenderChildren(writer);
                    return;
                }

                writer.AddAttribute(HtmlAttribute.Class, "indent");
                writer.AddStyleAttribute(HtmlStyle.Width, $"{level * LevelWidth}rem");
                writer.RenderBeginTag(HtmlTag.Span);

                writer.AddAttribute(HtmlAttribute.Class, "toggler");
                writer.AddAttribute(HtmlAttribute.Href, JsUtil.HREF_JS_VOID0);
                writer.RenderBeginTag(HtmlTag.A);
                writer.RenderEndTag();

                // </span>
                writer.RenderEndTag();
            }

            base.RenderChildren(writer);
        }
    }
}
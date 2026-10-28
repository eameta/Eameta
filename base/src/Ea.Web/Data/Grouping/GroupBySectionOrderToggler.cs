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

using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Grouping;
using Ea.Expressive;
using Ea.Web.Data.Field;
using Ea.Web.Expressive;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Data.Grouping
{
    /// <summary>
    /// 分组报表列排序切换控件
    /// </summary>
    [ControlTag(ControlTag.Query)]
    [XmlSerializable]
    [GuidAttribute("9c3e8003-1d6e-4203-82cb-06dc939ab413")] //03803e9c6e1d034282cb06dc939ab413
    public class GroupBySectionOrderToggler : AbstractHtmlContainerElementControl
    {
        AbstractGroupBySection section;

        OrderDirection? direction;
        int ordinal;

        bool disabled;

        /// <summary>
        /// 分组报表列排序切换控件
        /// </summary>
        public GroupBySectionOrderToggler(): base(HtmlTag.Span)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="section"></param>
        public GroupBySectionOrderToggler(AbstractGroupBySection section) : this()
        {
            GroupById = section.Parent.Id;
            SectionId = section.Id;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb GroupById { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public Comb SectionId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        private AbstractGroupBySection Section
        {
            get => section ??= Service<IGroupByService>().Get(GroupById).GetSection(SectionId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            AddCss(OrderTogglerCssName.Normal);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (!Section.IsSupportOrder || !DataContext.Contains<QueryOrders>())
            {
                disabled = true;
                return;
            }

            GroupByItem groupByItem = Section.Items.First();

            QueryOrders queryOrders = DataContext.Get<QueryOrders>();
            int orderIndex;
            if (groupByItem.Field != null)
            {
                (direction, orderIndex, ordinal) = queryOrders.GetDirection(groupByItem.JoinPrefix, groupByItem.Field);
            }
            else
            {
                (direction, orderIndex, ordinal) = queryOrders.GetDirection(groupByItem.Expression);
            }

            string next;
            if (direction == null)
            {
                // 无
                AddCss(OrderTogglerCssName.OrderTogglerNone);
                // 可切换为升序
                next = Plain.Serialize(new string[] { OrderDirection.Asc.ToString(), queryOrders.GetNextOrdinal().ToString() });
            }
            else if (direction.Value == OrderDirection.Asc)
            {
                // 升序
                AddCss(OrderTogglerCssName.OrderTogglerAsc, $"order-toggler-{orderIndex + 1}");
                // 可切换为降序
                next = Plain.Serialize(new string[] { OrderDirection.Desc.ToString(), ordinal.ToString() });
            }
            else
            {
                // 降序
                AddCss(OrderTogglerCssName.OrderTogglerDesc, $"order-toggler-{orderIndex + 1}");
                // 可切换为无
                next = String.Empty;
            }

            AddAttribute(HtmlAttribute.Onclick, new JavascriptBuilder().JQuery(ClientId)
                .Append(".val(").String(next).Append(");")
                .Append(Script.GetNoneventPostBackJs())
                .ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            if (disabled)
            {
                RenderChildren(writer);
            }
            else
            {
                base.Render(writer);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            base.RenderChildren(writer);
            writer.RenderInputHidden(ClientId, UniqueId, direction == null
                ? String.Empty
                : Plain.Serialize(new string[] { direction.Value.ToString(), ordinal.ToString() }));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            if (!IsPostBack || !DataContext.Contains<QueryOrders>() || !Section.IsSupportOrder)
            {
                return;
            }

            QueryOrders queryOrders = DataContext.Get<QueryOrders>();
            GroupByItem groupByItem = Section.Items.First();
            if (Form.TryGetString(UniqueId, out string current))
            {
                if (String.IsNullOrEmpty(current))
                {
                    queryOrders.None(groupByItem);
                    return;
                }

                string[] args = Plain.DeserializeStringArray(current);
                if (args[0] == OrderDirection.Asc.ToString())
                {
                    queryOrders.Asc(groupByItem, Plain.DeserializeInt32(args[1]));
                }
                else
                {
                    queryOrders.Desc(groupByItem, Plain.DeserializeInt32(args[1]));
                }
            }
        }
    }
}

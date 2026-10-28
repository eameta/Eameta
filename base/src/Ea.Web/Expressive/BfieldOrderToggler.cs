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
using Ea.Expressive;
using Ea.Web.Data.Field;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Expressive
{
    /// <summary>
    /// 字段排序切换控件
    /// </summary>
    [ControlTag(ControlTag.Query)]
    [XmlSerializable]
    [GuidAttribute("e5627f03-ea5c-4670-94d3-5491e817fd88")] //037f62e55cea704694d35491e817fd88
    public class BfieldOrderToggler : AbstractHtmlContainerElementControl, IBfieldControl, IEdataControl
    {
        Bfield bfield;

        OrderDirection? direction;
        int ordinal;

        bool disabled;

        /// <summary>
        /// 字段排序切换控件
        /// </summary>
        public BfieldOrderToggler(): base(HtmlTag.Span)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string BfieldName { get; set; }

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
        /// 
        /// </summary>
        private Bfield Bfield
        {
            get => bfield ??= GetBentity(EntityName).Get(BfieldName);
        }

        /// <summary>
        /// 不能显示Id，因为Id已经给隐藏值控件使用了
        /// </summary>
        [XmlIgnore]
        public override bool IsShowClientId { get => false; set => base.IsShowClientId = value; }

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

            if (!Bfield.EnableOrdering || !DataContext.Contains<QueryOrders>())
            {
                disabled = true;
                return;
            }

            QueryOrders queryOrders = DataContext.Get<QueryOrders>();
            int orderIndex;
            (direction, orderIndex, ordinal) = queryOrders.GetDirection(JoinPrefix, Bfield);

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
            if (!IsPostBack || !Bfield.EnableOrdering || !DataContext.Contains<QueryOrders>())
            {
                return;
            }

            QueryOrders queryOrders = DataContext.Get<QueryOrders>();
            if (Form.TryGetString(UniqueId, out string current))
            {
                if (String.IsNullOrEmpty(current))
                {
                    queryOrders.None(JoinPrefix, Bfield);
                    return;
                }

                string[] args = Plain.DeserializeStringArray(current);
                if (args[0] == OrderDirection.Asc.ToString())
                {
                    queryOrders.Asc(JoinPrefix, Bfield, Plain.DeserializeInt32(args[1]));
                }
                else
                {
                    queryOrders.Desc(JoinPrefix, Bfield, Plain.DeserializeInt32(args[1]));
                }
            }
        }
    }
}

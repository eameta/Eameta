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
using Ea.Logging;
using Ea.Web.Data.Field;
using Ea.Web.Expressive;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 字段排序切换控件
    /// </summary>
    public class ColumnOrderToggler<T> : AbstractHtmlContainerElementControl where T: AbstractLogFiltercondition
    {
        OrderDirection? direction;
        int ordinal;

        bool disabled;

        /// <summary>
        /// 字段排序切换控件
        /// </summary>
        public ColumnOrderToggler(): base(HtmlTag.Span)
        {
            AddCss(OrderTogglerCssName.Normal);
        }

        /// <summary>
        /// 
        /// </summary>
        public string FieldName { get; set; }

        /// <summary>
        /// 逆序在前（否则顺序在前）
        /// </summary>
        public bool FirstDesc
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

            T filterCondition = DataContext.Get<T>();

            if (filterCondition.OrderField != FieldName)
            {
                direction = null;
            }
            else
            {
                direction = filterCondition.OrderDesc ? OrderDirection.Desc : OrderDirection.Asc;
            }

            string next;
            if (direction == null)
            {
                // 无
                AddCss(OrderTogglerCssName.OrderTogglerNone);
                // 可切换为升序或降序
                next = (FirstDesc ? OrderDirection.Desc : OrderDirection.Asc).ToString();
            }
            else if (direction.Value == OrderDirection.Asc)
            {
                // 升序
                AddCss(OrderTogglerCssName.OrderTogglerAsc, $"order-toggler-0");
                // 可切换为降序
                next = OrderDirection.Desc.ToString();
            }
            else
            {
                // 降序
                AddCss(OrderTogglerCssName.OrderTogglerDesc, $"order-toggler-0");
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
            if (!IsPostBack || !DataContext.Contains<T>())
            {
                return;
            }

            T filterCondition = DataContext.Get<T>();
            if (Form.TryGetString(UniqueId, out string current))
            {
                if (String.IsNullOrEmpty(current))
                {
                    filterCondition.OrderField = null;
                    return;
                }

                if (current == OrderDirection.Asc.ToString())
                {
                    filterCondition.OrderField = FieldName;
                    filterCondition.OrderDesc = false;
                }
                else
                {
                    filterCondition.OrderField = FieldName;
                    filterCondition.OrderDesc = true;
                }
            }
        }
    }
}

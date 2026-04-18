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
using Ea.Data.Grouping;
using Ea.Data.Operational;
using Ea.Operational;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Mold.Entitic;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Grouping
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Field)]
    [XmlSerializable(IgnoreProperties = new string[] { UsualProperty.VALUE })]
    [GuidAttribute("064f8003-f805-494a-81c8-d92e823dc176")] //03804f0605f84a4981c8d92e823dc176
    public sealed class GroupByValueView: Control
    {
        readonly HtmlText text;
        readonly HtmlA link;

        /// <summary>
        /// 
        /// </summary>
        public GroupByValueView()
        {
            Controls.Add(text = new HtmlText());
            Controls.Add(link = new HtmlA());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupByValue"></param>
        public GroupByValueView(GroupByValue groupByValue): this()
        {
            GroupById = groupByValue.Parent.Id;
            ValueId = groupByValue.Id;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public Comb GroupById
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public Comb ValueId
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

            GroupBy groupBy = Service<IGroupByService>().Get(GroupById);
            GroupByValue groupByValue = groupBy.Values.Get(ValueId);
            Edata data = DataContext.Get<Edata>();

            if (groupByValue.EnableDrill)
            {
                // 支持钻取
                text.Visible = false;
                link.Visible = true;
                link.SetContent(groupByValue.GetFormattedValue(data));
                BentityAppearance appearance = Service<IBentityAppearanceService>().Get(groupBy.EntityName);
                Responder responder = Responder.Get(RunningContext, appearance.ListResponderKey);
                if (responder.Check(RunningContext, true))
                {
                    link.ResponderKey = responder.Key;
                    link.AddParameter(WebUtil.QUERY_PARAM_Q, groupByValue.CreateDrillCondition(data));
                    link.SetTarget(AnchorTarget.Modal);
                    link.UsualModalSize = ModalSize.ExtraLarge;
                }
            }
            else
            {
                // 不支持钻取
                text.Visible = true;
                link.Visible = false;
                text.Value = groupByValue.GetFormattedValue(data);
            }
        }
    }
}

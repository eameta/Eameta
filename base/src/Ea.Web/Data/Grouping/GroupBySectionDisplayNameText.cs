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
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Grouping
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Field)]
    [XmlSerializable(IgnoreProperties = new string[] { UsualProperty.VALUE })]
    [GuidAttribute("523e8003-52f8-4d51-87e7-cee687d03dd2")] //03803e52f852514d87e7cee687d03dd2
    public sealed class GroupBySectionDisplayNameText: HtmlText
    {
        /// <summary>
        /// 
        /// </summary>
        public GroupBySectionDisplayNameText()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="section"></param>
        public GroupBySectionDisplayNameText(AbstractGroupBySection section)
        {
            GroupById = section.Parent.Id;
            SectionId = section.Id;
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
        public Comb SectionId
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
            AbstractGroupBySection section = groupBy.GetSection(SectionId);
            Value = section.DisplayName.Get(RunningContext) ?? SectionId.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected internal override void RenderOnDesigning(HtmlWriter writer)
        {
            GroupBy groupBy = Service<IGroupByService>().Get(GroupById);
            AbstractGroupBySection section = groupBy.GetSection(SectionId);
            Value = section.DisplayName.Get(RunningContext) ?? SectionId.ToString();
            base.RenderOnDesigning(writer);
        }
    }
}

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
using Ea.Net;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.View, typeof(Bfield), IsDefault = false)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Generic))]
    [XmlSerializable(IgnoreProperties = new string[] { UsualProperty.VALUE })]
    [GuidAttribute("c9d57403-5145-487e-a25d-b9d3c4d61fab")] //0374d5c945517e48a25db9d3c4d61fab
    public sealed class BfieldText : Control, IEdataBfieldControl
    {
        private string text;

        /// <summary>
        /// 
        /// </summary>
        public BfieldText()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bfieldName"></param>
        public BfieldText(string entityName, string bfieldName)
        {
            EntityName = entityName;
            BfieldName = bfieldName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        public BfieldText(Bfield bfield)
        {
            EntityName = bfield.Parent.EntityName;
            BfieldName = bfield.Name;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string EntityName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string BfieldName { get; set; }

        /// <summary>
        /// 数据项标识（可以是数据项标识，也可以是全局名称）
        /// </summary>
        [PropertyDesigner]
        public string DataName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string JoinPrefix { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string FormatString
        {
            get;
            set;
        }

        /// <summary>
        /// 最大显示字数，0就是不限
        /// </summary>
        [XmlIgnoreValue(0)]
        public int MaxLength
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataContext"></param>
        /// <returns></returns>
        private Edata GetEdata(DataContext dataContext)
        {
            return dataContext.Get<Edata>(DataName).GetJoin(RunningContext, JoinPrefix);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Edata data = GetEdata(DataContext);

            if (data == null)
            {
                Visible = false;
                return;
            }

            Bentity bentity = GetBentity(EntityName);
            Bfield bfield = bentity.Get(BfieldName);
            text = bfield.Format(RunningContext, data, FormatString);
            if (MaxLength > 0 && text.Length > MaxLength)
            {
                text = text.Substring(0, MaxLength) + "..";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            HttpUtil.HtmlEncode(text, writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected internal override void RenderOnDesigning(HtmlWriter writer)
        {
            Bentity bentity = GetBentity(EntityName);
            writer.AddAttribute(HtmlAttribute.Id, ClientId);
            writer.RenderBeginTag(HtmlTag.Bdo);
            text = bentity.Get(BfieldName).DisplayName.Get(RunningContext) ?? BfieldName;
            HttpUtil.HtmlEncode(text, writer);
            writer.RenderEndTag();
        }
    }
}

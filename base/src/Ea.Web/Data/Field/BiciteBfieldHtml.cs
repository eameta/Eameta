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
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.View, typeof(AbstractBiciteBfield), IsDefault = false)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Cite))]
    [Childfree]
    [XmlSerializable]
    [GuidAttribute("66fa9c03-02bb-451d-b5b5-4243f3fa7df2")] //039cfa66bb021d45b5b54243f3fa7df2
    public sealed class BiciteBfieldHtml : AbstractBfieldHtmlContainerElementControl<AbstractBiciteBfield>
    {
        private readonly HtmlSpan entitySpan;
        private readonly HtmlText entityPart;
        private readonly HtmlText tokenPart;

        /// <summary>
        /// 
        /// </summary>
        public BiciteBfieldHtml(): base(HtmlTag.Span)
        {
            entityPart = new HtmlText();
            entitySpan = new HtmlSpan().AddCss(BiciteBfieldHtmlCssName.EntityPart).Append(entityPart).AppendTo<HtmlSpan>(Controls);
            tokenPart = new HtmlText();
            new HtmlSpan().AddCss(BiciteBfieldHtmlCssName.TokenPart).Append(tokenPart).AppendTo(Controls);
        }

        /// <summary>
        /// 需要隐藏的引用表
        /// </summary>
        [XmlIgnoreValue("")]
        public string HideEntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 隐藏首个引用表
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool HideFirstCite
        {
            get;
            set;
        }

        /// <summary>
        /// 隐藏唯一引用
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool HideIfOnlyOne
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            BfieldRuntimeAccess runtimeAccess = DataResource.Items.Contains<BentityRuntimeAccess>(DataName) ? DataContext.Get<BentityRuntimeAccess>(DataName).EnsureGet(Bfield.Name) : null;

            if (runtimeAccess != null && runtimeAccess.IsNone())
            {
                Visible = false;
                return;
            }
            else
            {
                Edata data = GetEdata(DataContext);
                EntityBicite sicite = Bfield.EntityBicite;
                DataKey dataKey = data.GetDataKey(sicite);

                if (dataKey.IsEmpty)
                {
                    Visible = false;
                    return;
                }

                if (Inquiry.TryGetToken(RunningContext, dataKey, out string token))
                {
                    Bentity targetBentity = GetBentity(dataKey.EntitySn);
                    string entityDisplayName = targetBentity.DisplayName.Get(RunningContext) ?? targetBentity.EntityName;
                    entityPart.Value = entityDisplayName;
                    tokenPart.Value = token;
                    if (!string.IsNullOrEmpty(HideEntityName) && targetBentity.EntityName == HideEntityName)
                    {
                        AddAttribute(HtmlAttribute.Title, entityDisplayName);
                        entitySpan.Visible = false;
                    }
                    else if (HideFirstCite)
                    {
                        if (sicite.Items.Count <= 1 || sicite.Items.First().TargetEntityName == targetBentity.EntityName)
                        {
                            AddAttribute(HtmlAttribute.Title, entityDisplayName);
                            entitySpan.Visible = false;
                        }
                    }
                    else if (HideIfOnlyOne)
                    {
                        // 只有唯一引用时隐藏
                        if (sicite.Items.Count <= 1)
                        {
                            AddAttribute(HtmlAttribute.Title, entityDisplayName);
                            entitySpan.Visible = false;
                        }
                    }
                }
                else
                {
                    Visible = false;
                    return;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRenderOnDesigning()
        {
            base.PreRenderOnDesigning();

            entityPart.Value = "引用表";
            tokenPart.Value = "标志";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            AddCss(BiciteBfieldHtmlCssName.Normal);
        }
    }
}
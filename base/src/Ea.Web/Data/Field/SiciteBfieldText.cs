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
using System.Xml;
using Ea.Data;
using Ea.Net;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Mold;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.View, typeof(AbstractSiciteBfield), IsDefault = false)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Cite))]
    [XmlSerializable]
    [GuidAttribute("5b2c9503-ec8e-4363-8185-831bbe91701d")] //03952c5b8eec63438185831bbe91701d
    public sealed class SiciteBfieldText : AbstractBfieldControl<AbstractSiciteBfield>, IBfieldControl, IEdataControl
    {
        private string text;

        /// <summary>
        /// 目标字段名
        /// </summary>
        [XmlIgnoreValue("")]
        public string TargetBfieldName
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

            BfieldRuntimeAccess runtimeAccess = DataResource.Items.Contains<BentityRuntimeAccess>(DataName) ? DataContext.Get<BentityRuntimeAccess>(DataName).EnsureGet(Bfield.Name) : null;

            if (runtimeAccess != null && runtimeAccess.IsNone())
            {
                Visible = false;
                return;
            }
            else
            {
                Edata data = GetEdata(DataContext);
                EntitySicite sicite = Bfield.EntitySicite;
                DataKey dataKey = data.GetDataKey(sicite);

                if (dataKey.IsEmpty)
                {
                    Visible = false;
                    return;
                }

                Edata targetData;
                if (Inquiry.TryGet(RunningContext, dataKey, out targetData))
                {
                    if (string.IsNullOrEmpty(TargetBfieldName))
                    {
                        text = targetData.GetToken(Kernel);
                    }
                    else
                    {
                        Bentity targetBentity = GetBentity(targetData.EntityName);
                        Bfield targetBfield;
                        if (targetBentity.Fields.TryGet(TargetBfieldName, out targetBfield))
                        {
                            text = targetBfield.Format(RunningContext, targetData, null);
                        }
                        else
                        {
                            text = targetData.GetToken(Kernel);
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
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            writer.Write(text);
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
            writer.Write(text);
            writer.RenderEndTag();
        }
    }
}
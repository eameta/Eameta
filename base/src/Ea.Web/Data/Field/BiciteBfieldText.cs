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
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.View, typeof(AbstractBiciteBfield), IsDefault = false)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Cite))]
    [XmlSerializable]
    [GuidAttribute("8f6d9503-2588-4ae8-b8f3-5e4765977ccf")] //03956d8f8825e84ab8f35e4765977ccf
    public sealed class BiciteBfieldText : AbstractBfieldControl<AbstractBiciteBfield>
    {
        private string text;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(BiciteBfieldFormatType.Full)]
        public BiciteBfieldFormatType FormatType
        {
            get;
            set;
        } = BiciteBfieldFormatType.Full;

        /// <summary>
        /// 格式化字符串（{0} - 引用表名，{1} - 引用数据标志）
        /// </summary>
        [XmlIgnoreValue("")]
        public string FormatString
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
                    string entityPart = targetBentity.DisplayName.Get(RunningContext) ?? targetBentity.EntityName;
                    text = GetText(entityPart, token);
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
        /// <param name="entityPart"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        private string GetText(string entityPart, string token)
        {
            if (FormatType == BiciteBfieldFormatType.Full || (FormatType == BiciteBfieldFormatType.Other && string.IsNullOrEmpty(FormatString)))
            {
                return string.Format("[{0}]{1}", entityPart, token);
            }
            else if (FormatType == BiciteBfieldFormatType.Entity)
            {
                return entityPart;
            }
            else if (FormatType == BiciteBfieldFormatType.Token)
            {
                return token;
            }
            else
            {
                if (!FormatString.Contains("{0}"))
                {
                    if (!FormatString.Contains("{1}"))
                    {
                        return FormatString;
                    }
                    else
                    {
                        // 补齐{0}，并赋空值
                        return string.Format(FormatString + "{0}", string.Empty, token);
                    }
                }
                else
                {
                    if (!FormatString.Contains("{1}"))
                    {
                        // 只有表名部分
                        return string.Format(FormatString, entityPart);
                    }
                    else
                    {
                        return string.Format(FormatString, entityPart, token);
                    }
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
            text = GetText("引用表", bentity.Get(BfieldName).DisplayName.Get(RunningContext) ?? BfieldName);
            writer.Write(text);
            writer.RenderEndTag();
        }
    }
}
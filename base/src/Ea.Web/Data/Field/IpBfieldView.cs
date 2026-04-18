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

using Ea.Xml;
using System.Net;
using System.Runtime.InteropServices;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.View, typeof(IpBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Text))]
    [XmlSerializable]
    [GuidAttribute("d2c58803-7bfe-4bbb-987c-f0bd73951b62")] //0388c5d2fe7bbb4b987cf0bd73951b62
    public sealed class IpBfieldView : AbstractBfieldControl<IpBfield>
    {
        readonly HtmlSpan span;

        /// <summary>
        /// 
        /// </summary>
        public IpBfieldView()
        {
            Controls.Add(span = new());
        }

        /// <summary>
        /// 是否显示IP所在地
        /// </summary>
        public bool IsShowPlace
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        public bool ShowPlaceAsTitle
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

            string ipAddressString = GetEdata(DataContext).GetString(Bfield.EntityFieldName);

            if (!string.IsNullOrEmpty(ipAddressString))
            {
                if (IsShowPlace)
                {
                    // 位置
                    IPAddress ipAddress;
                    if (IPAddress.TryParse(ipAddressString, out ipAddress))
                    {
                        string place = IpUtil.GetPlace(RunningContext.Kernel, ipAddress);
                        if (!string.IsNullOrWhiteSpace(place))
                        {
                            if (ShowPlaceAsTitle)
                            {
                                span.SetDataToggle(DataToggle.Tooltip);
                                span.AddAttribute("data-bs-title", place);
                            }
                            else
                            {
                                ipAddressString = $"{ipAddressString} {place}";
                            }
                        }
                    }
                }
            }

            span.SetContent(ipAddressString);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRenderOnDesigning()
        {
            base.PreRenderOnDesigning();

            span.SetContent("127.0.0.1");
        }
    }
}

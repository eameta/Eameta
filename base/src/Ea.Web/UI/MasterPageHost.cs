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
using Ea.Web.UI.Presentation;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 母版页控件
    /// </summary>
    [Presence]
    [XmlSerializable]
    [Children]
    [SpecialParent]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [GuidAttribute("b7d77403-2622-4b70-a159-2a6a766127c5")] //0374d7b72226704ba1592a6a766127c5
    public sealed class MasterPageHost : Control
    {
        private readonly MasterPagePresenceKey presenceKey;

        /// <summary>
        /// 
        /// </summary>
        public MasterPageHost()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="presenceKey"></param>
        internal MasterPageHost(MasterPagePresenceKey presenceKey)
        {
            this.presenceKey = presenceKey;
            DesignId = presenceKey.Id;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override PresenceKey DeclearingPresenceKey
        {
            get { return presenceKey; }
        }
    }
}
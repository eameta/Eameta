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
using Ea.Authorization;
using Ea.Web.Authorization;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    [Presence]
    [ModuleCheckSkip]
    [XmlSerializable]
    [PageType(PageType.Mdi, FormType.None, PageStyle = PageStyle.None)]
    [ResponderExtension(typeof (DefaultResponderExtension), Category = ResponderCategory.Other)]
    [GuidAttribute("07d77403-f240-4c82-9bc0-f660f72b0470")] //0374d70740f2824c9bc0f660f72b0470
    public sealed class Default : AbstractDesignablePageControl<DefaultResponderExtension>
    {
        private bool metaIsEmpty;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (metaIsEmpty)
            {
                // 如果基础级定义为空，则自动跳转到开始向导页面。
                // 如果当前用户没有进入开始向导页面的权限，则跳转到建设中页面。
                if (Principal.Current.IsInRole(SystemRoles.Diagnosticians))
                {
                    HttpContext.Redirect(Kernel, UrlBuilder.Create<GetStarted>(Kernel).ToAbsoluteUrl(RunningContext, Request));
                }
                else
                {
                    HttpContext.Redirect(Kernel, UrlBuilder.Create<UnderConstruction>(Kernel).ToAbsoluteUrl(RunningContext, Request));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void OnLoadedEmptyPresence()
        {
            base.OnLoadedEmptyPresence();

            // 如果基础级定义为空，则自动跳转到开始向导页面。
            // 如果当前用户没有进入开始向导页面的权限，则跳转到建设中页面。
            if (MetaUtil.IsEmpty(RunningContext))
            {
                metaIsEmpty = true;
            }
        }
    }
}
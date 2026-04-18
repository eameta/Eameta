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
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    [Presence]
    [XmlSerializable]
    [ResponderExtension(typeof (UnauthorizedResponderExtension), Category = ResponderCategory.Other)]
    [GuidAttribute("a1d77403-ee28-4017-ad2c-c171009b779a")] //0374d7a128ee1740ad2cc171009b779a
    public sealed class Unauthorized : AbstractDesignablePageControl<UnauthorizedResponderExtension>
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string KEY = "037708a86f8f0b45b7c6aff1870ca77a";

        private HtmlP heading;
        private HtmlPre detail;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            Exception exception = HttpContext.Current.Items[KEY] as Exception;
            current.Set(exception ?? new Exception());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<Exception>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();

            if (heading == null)
            {
                return;
            }

            Exception exception = DataContext.Get<Exception>();
            heading.Content = exception.Message;

            if (Kernel.Properties.ConfigurationSection.Debug)
            {
                detail.Visible = true;
                detail.SetContent(EaException.MessageAndStack(exception));
            }
            else
            {
                detail.Visible = false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void OnLoadedEmptyPresence()
        {
            base.OnLoadedEmptyPresence();

            // 布局为空时，提供默认布局
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            body.Controls.Add(heading = new HtmlP().AddCss(TypographyCssName.Lead).As<HtmlP>());
            (detail = new HtmlPre()).AppendTo(body.Controls);
        }
    }
}
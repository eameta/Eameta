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

using Ea.Web.Css;
using System;
using System.Collections.Generic;
using System.Text;
using static Ea.ValueRanging.BentityGetter;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractPageFormat: IPageFormat
    {
        /// <summary>
        /// 
        /// </summary>
        public virtual string DocType
        {
            get { return "<!DOCTYPE html>"; }
        }

        /// <summary>
        /// 内嵌样式
        /// </summary>
        public virtual string GetInbuiltStyle(IRunningContext runningContext, PageStyle pageStyle, Responder responder)
        {
            StringBuilder builder = new StringBuilder();

            // 整高风格需要特殊处理头
            if ((pageStyle & PageStyle.Height100R) > 0)
            {
                // 响应式整高
                builder.Append(@"
html, body{
  height:auto;
}
@media (min-width: 576px) {
  html, body{
    height:auto;
  }
}
@media (min-width: 768px) {
  html, body{
    height:100%;
  }
}
");
            }
            else if ((pageStyle & PageStyle.Height100) > 0)
            {
                // 整高
                builder.Append("html, body{height:100%}");
            }

            return builder.ToString();
        }

        /// <summary>
        /// Html结尾
        /// </summary>
        public virtual string HtmlEnd
        {
            get { return @"</html>"; }
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual string Meta
        {
            get { return null; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <param name="main"></param>
        /// <param name="pageStyle"></param>
        /// <param name="responder"></param>
        public virtual void ProcessMain(IRunningContext runningContext, PageRoot root, PageMain main, PageStyle pageStyle, Responder responder)
        {
            // 整高风格需要特殊处理头
            if ((pageStyle & PageStyle.Height100R) > 0)
            {
                // 响应式整高
                main.AddCss("height-100-r");
            }
            else if ((pageStyle & PageStyle.Height100) > 0)
            {
                // 整高
                main.AddCss("height-100");
            }

            ResponderMold mold = responder.Mold;
            if (mold.IsDesign)
            {
                main.AddCss("design");
            }
            if (mold.Configurable)
            {
                main.AddCss("configurable");
            }

            // 页面类型样式名
            main.AddCss($"page-{mold.PageType}");

            // 
            if (mold.IsMultiple)
            {
                main.AddCss($"page-{mold.Id}");
            }
            else
            {
                main.AddCss($"page-{mold.Id}-{responder.Id}");
            }
        }

        /// <summary>
        /// body结尾
        /// </summary>
        public virtual string BodyEnd
        {
            get { return "</body>"; }
        }
    }
}

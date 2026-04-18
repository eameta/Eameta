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

using Ea.Background.Tasking;
using Ea.Data;
using Ea.Json;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Background.Tasking
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class BgTaskButton<T>: AbstractHtmlButton where T: BgTask, new()
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected abstract UrlBuilder GetCreateTaskUrlBuilder();

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            IsShowClientId = true;
            Attributes.Add(HtmlAttribute.Type, HtmlAttributeValue.BUTTON);

            if (CssName.IsEmpty())
            {
                CssName.Add(BtnCssName.Btn, BtnCssName.BtnPrimary);
            }

            JsonDictionary clientOptions = new JsonDictionary()
                .Add("button", ClientId)
                .Add("createUrl", GetCreateTaskUrlBuilder().ToAbsoluteUrl(RunningContext, Request))
                .Add("moveNextUrl", UrlBuilder.Create<BgTaskMoveNext>(Kernel).ToAbsoluteUrl(RunningContext, Request));

            Script.RegisterAfterJs(new JavascriptBuilder().Append("Ea.UI.bgTaskButton")
                .LeftBracket().Append(clientOptions).RightBracketSemicolon());
        }
    }
}

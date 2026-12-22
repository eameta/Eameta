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

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 弹窗新增数据后自动选中：把新增数据的标识回传给选择器调用者，并关闭弹窗
    /// </summary>
    [PageType(PageType.Special, FormType.None, PageStyle = PageStyle.None, DisableCss = true)]
    [QueryString(PARAM_DATA_KEY, typeof(DataKey), true)]
    [QueryString(PARAM_CALLBACK, typeof(string), true)]
    [GuidAttribute("86a6e1af-2808-4cd3-a421-05b8bb29dcc0")] //afe1a6860828d34ca42105b8bb29dcc0
    public sealed class PickerAutoSelect : AbstractPageControl
    {
        /// <summary>
        /// 新增数据的标识
        /// </summary>
        public const string PARAM_DATA_KEY = "dk";

        /// <summary>
        /// 选择器页面注册的回传函数名
        /// </summary>
        public const string PARAM_CALLBACK = "cb";

        /// <summary>
        /// 
        /// </summary>
        protected override void Render(HtmlWriter writer)
        {
            base.Render(writer);

            DataKey dataKey = QueryString.Get<DataKey>(PARAM_DATA_KEY);
            string callback = QueryString.Get<string>(PARAM_CALLBACK);

            string token;
            if (!Inquiry.TryGetToken(RunningContext, dataKey, out token))
            {
                token = string.Empty;
            }

            JavascriptBuilder jsBuilder = new JavascriptBuilder()
                .Append("var opener = Ea.getOpener();")
                .Append("if (opener && opener[").String(callback).Append("]) {")
                .Append("opener[").String(callback).Append("](").String(dataKey.Id.ToString()).CommaString(token).Append(");")
                .Append("}")
                .Append("Ea.closeModal();");
            writer.RenderInbuiltScript(jsBuilder.ToString());
        }
    }
}

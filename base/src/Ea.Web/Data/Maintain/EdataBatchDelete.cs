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
using Ea.Data.Command;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Web.Mold;
using Ea.Web.Properties;
using Ea.Web.UI;

namespace Ea.Web.Data.Maintain
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("28ac8303-0977-4bdd-bd8c-9a56441747bd")] //0383ac287709dd4bbd8c9a56441747bd
    internal sealed class EdataBatchDelete : AbstractEdataBatchPage
    {
        /// <summary>
        /// 
        /// </summary>
        protected override AlertCssName MessageCssName => AlertCssName.AlertDanger;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="body"></param>
        protected override void CreateBody(HtmlDiv body)
        {
            base.CreateBody(body);

            ButtonsBar bottom = CreateFoot(body.Controls);

            new EdataBatchProcessingButton<EdataBatchDeleteBatchProcessing>()
                .AddCss(BtnCssName.Btn, BtnCssName.BtnDanger)
                .AddDataBinding(delegate (Control control, QueryConditions qc)
                {
                    EdataBatchProcessingButton<EdataBatchDeleteBatchProcessing> button = control.As<EdataBatchProcessingButton<EdataBatchDeleteBatchProcessing>>();
                    button.EntityName = qc.EntityName;
                    button.Condition = qc.BuildCondition();
                })
                .Append(new HtmlText("执行批量删除"))
                .AppendTo(bottom.Right);
        }
    }
}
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

using Ea.Data;
using Ea.Json;
using Ea.Data.Operational;
using Ea.Data.Validating;
using Ea.Dxl;
using Ea.Operational;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    sealed class EqlAddButton: Control, IPostBackEventHandler
    {
        const string JS = @"(function(fnName, pbUniqueId, inputId){
    window[fnName] = function(key, operationId, join){
        Ea.pb(inputId, pbUniqueId, JSON.stringify([key, operationId, join]));
    };
})";

        private readonly HtmlA hyperlink;
        private readonly HtmlInputString input;

        private string alertMessage;

        /// <summary>
        /// 
        /// </summary>
        public EqlAddButton()
        {
            Controls.Add(hyperlink = new HtmlA());
            Controls.Add(input = new HtmlInputString(HtmlInputType.Hidden));
            input.IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Eqls eqls = DataContext.Get<Eqls>();
            hyperlink.SetResponder<EqlAddWizard>()
                .AddParameter(EqlAddWizard.PARAM_CALLBACK, ClientId)
                .SetModal(ModalSize.Large, ModalReturnAction.None)
                .SetContent("添加新查询")
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary, BtnCssName.BtnSmall);
            if (eqls.Parent != null)
            {
                Bentity parentBentity = eqls.Parent.GetQueryBentity(RunningContext);
                hyperlink.AddParameter(EqlAddWizard.PARAM_PARENT_ENTITY, parentBentity.EntityName);
                if (!eqls.Parent.Operation.IsEmpty)
                {
                    hyperlink.AddParameter(EqlAddWizard.PARAM_PARENT_OPERATION, eqls.Parent.Operation);
                }
            }

            Script.RegisterAfterJs(new JavascriptBuilder().Append(JS).LeftBracket()
                .String(ClientId)
                .CommaString(UniqueId)
                .CommaString(input.ClientId)
                .RightBracketSemicolon());

            if (!String.IsNullOrEmpty(alertMessage))
            {
                Script.RegisterAfterJs(Script.GetAlertJs(alertMessage, "新增查询失败！"));
            }
        }

        async Task IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
        {
            try
            {
                JsonArray jsonArray = JsonObject.Deserialize(eventArgument).As<JsonArray>();
                string key = (string)jsonArray[0].As<JsonValue>().Value;
                Comb operationId = Plain.DeserializeComb((string)jsonArray[1].As<JsonValue>().Value);
                string join = (string)jsonArray[2].As<JsonValue>().Value;

                Eql eql = new Eql(GetOperation<BentityOperation>(operationId)) { Join = join };
                Eqls eqls = DataContext.Get<Eqls>();
                eqls.Add(key, eql);

                DataContext.Get<RootEqls>().SaveToRoot(RunningContext);
                DirtyDataContext<RootEqls>();
            }
            catch(Exception ex)
            {
                ValidatingException validatingException;
                if (ValidatingException.TryFind(ex, out validatingException))
                {
                    // 注册验证异常
                    ValidatingExceptionManager.Register(validatingException);
                    alertMessage = validatingException.Message;
                }
                else
                {
                    // Script.RegisterAfterJs(Script.GetAlertHtmlJs(WebUtil.ToHtml(EaException.MessageAndStack(ex)), "执行发生错误"));
                    // 发生异常后，留在原页面，显示异常信息
                    alertMessage = WebUtil.ToHtml(EaException.MessageAndStack(ex));
                }
            }
        }
    }
}

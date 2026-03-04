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
    sealed class EmlAddButton: Control, IPostBackEventHandler
    {
        const string JS = @"(function(fnName, pbUniqueId, inputId){
    window[fnName] = function(key, operationId){
        //$('#' + inputId).val(JSON.stringify([key, operationId]));
        Ea.pb(inputId, pbUniqueId, JSON.stringify([key, operationId]));
    };
})";

        private readonly HtmlA hyperlink;
        private readonly HtmlInputString input;

        private string alertMessage;

        /// <summary>
        /// 
        /// </summary>
        public EmlAddButton()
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

            Emls emls = DataContext.Get<Emls>();
            hyperlink.SetResponder<EmlAddWizard>()
                .AddParameter(EqlAddWizard.PARAM_CALLBACK, ClientId)
                .SetModal(ModalSize.Large, ModalReturnAction.None)
                .SetContent("添加新变更")
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary, BtnCssName.BtnSmall);
            if (emls.Parent != null)
            {
                hyperlink.AddParameter(EqlAddWizard.PARAM_PARENT_OPERATION, emls.Parent.Operation);
            }

            Script.RegisterAfterJs(new JavascriptBuilder().Append(JS).LeftBracket()
                .String(ClientId)
                .CommaString(UniqueId)
                .CommaString(input.ClientId)
                .RightBracketSemicolon());

            if (!String.IsNullOrEmpty(alertMessage))
            {
                Script.RegisterAfterJs(Script.GetAlertHtmlJs(alertMessage, "新增变更失败！"));
            }
        }

        void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
        {
            try
            {
                JsonArray jsonArray = JsonObject.Deserialize(eventArgument).As<JsonArray>();
                string key = (string)jsonArray[0].As<JsonValue>().Value;
                Comb operationId = Plain.DeserializeComb((string)jsonArray[1].As<JsonValue>().Value);

                Eml eml = new Eml(RunningContext, GetOperation<MutateOperation>(operationId));
                Emls emls = DataContext.Get<Emls>();
                emls.Add(key, eml);

                DataContext.Get<RootEmls>().SaveToRoot(RunningContext);
                DirtyDataContext<RootEmls>();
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

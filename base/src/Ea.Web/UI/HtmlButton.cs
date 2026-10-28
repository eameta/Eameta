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

using Ea.Globalization;
using Ea.Web.Authentication;
using Ea.Web.Responsive;
using Ea.Xml;
using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [Children]
    [GuidAttribute("acd77403-e371-4430-b1de-3f546e67b519")] //0374d7ac71e33044b1de3f546e67b519
    [HtmlTag(HtmlTag.Button)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Button))]
    public class HtmlButton : AbstractHtmlButton, IPostBackEventHandler
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private ResponderJumps jumps;

        /// <summary>
        /// 
        /// </summary>
        public HtmlButton()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        protected HtmlButton(DataResourceCreatingType dataResourceCreatingType): base(dataResourceCreatingType)
        {
        }

        /// <summary>
        /// 回发后动作
        /// </summary>
        [PropertyDesigner(InstantSaving = true)]
        [XmlIgnoreValue(ButtonFollowupAction.Inherit)]
        public virtual ButtonFollowupAction FollowupAction
        {
            get;
            set;
        } = ButtonFollowupAction.Inherit;

        /// <summary>
        /// 设置回发后动作（快捷方法）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public HtmlButton SetFollowupAction(ButtonFollowupAction value)
        {
            FollowupAction = value;
            return this;
        }

        /// <summary>
        /// 回发时传递的参数
        /// </summary>
        [XmlIgnore]
        public virtual string Argument
        {
            get;
            set;
        }

        /// <summary>
        /// 确认提示信息
        /// </summary>
        public virtual AbstractText ConfirmMessage
        {
            get;
            set;
        }

        /// <summary>
        /// 设置确认提示信息
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public HtmlButton SetConfirmMessage(string value)
        {
            ConfirmMessage = value;
            return this;
        }

        /// <summary>
        /// 控件跳转
        /// </summary>
        [PropertyDesigner(IgnoreDynamicPredict = typeof(IgnoreDynamicJumps))]
        public ResponderJumps Jumps
        {
            get { return jumps ??= new ResponderJumps() { Parent = this, PropertyName = nameof(Jumps) }; }
            set
            {
                jumps = value;
                if (value != null)
                {
                    value.Parent = this;
                    value.PropertyName = nameof(Jumps);
                }
            }
        }

        /// <summary>
        /// 跳转前保存历史
        /// </summary>
        [XmlIgnoreValue(false)]
        [PropertyDesigner(IgnoreDynamicPredict = typeof(IgnoreDynamicJumps))]
        public bool JumpingHistory
        {
            get;
            set;
        }
        
        #region IPostBackEventHandler 成员

        async Task IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
        {
            if (IsDesigningControl)
            {
                return;
            }
            await RaisePostBackEvent(eventArgument);
        }

        #endregion

        /// <summary>
        /// 提交事件（服务器端）（只给纯同步逻辑用）
        /// </summary>
        public event Action<object, ButtonEventArgs> Submit
        {
            add { submitSync += value; }
            remove { submitSync -= value; }
        }

        private event Action<object, ButtonEventArgs> submitSync;

        /// <summary>
        /// 提交事件（服务器端）（有await必须用这个）
        /// </summary>
        public event Func<object, ButtonEventArgs, Task> SubmitAsync;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="handler"></param>
        /// <returns></returns>
        public HtmlButton AddSubmit(Action<object, ButtonEventArgs> handler)
        {
            ArgumentValidation.CheckNull(nameof(handler), handler);
            Submit += handler;
            return this;
        }

        /// <summary>
        /// 增加异步提交事件
        /// </summary>
        public HtmlButton AddSubmitAsync(Func<object, ButtonEventArgs, Task> handler)
        {
            ArgumentValidation.CheckNull(nameof(handler), handler);
            SubmitAsync += handler;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attributes"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes attributes)
        {
            base.PrepareAttributeJustRender(attributes);
            attributes.Add(HtmlAttribute.Type, HtmlAttributeValue.BUTTON);
            if (IsDesigningControl)
            {
                return;
            }

            string confirmMessageString = null;
            if (ConfirmMessage != null)
            {
                confirmMessageString = ConfirmMessage.Get(RunningContext);
            }
            attributes.Add(HtmlAttribute.Onclick, Script.GetConfirmPostBackJs(confirmMessageString, Argument));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventArgument"></param>
        private async Task RaisePostBackEvent( string eventArgument )
        {
            try
            {
                // 确保数据上下文已经启动，避免在执行回发事件动作时才启动数据上下文初始化动作，导致冲突
                // 如：数据上下文中的DataIslandBatcher和回发事件中的DataIslandBatcher嵌套冲突。
                _ = DataContext;
                submitSync?.Invoke(this, new ButtonEventArgs(eventArgument));
                if (SubmitAsync != null)
                {
                    await SubmitAsync.Invoke(this, new ButtonEventArgs(eventArgument));
                }
                OnPostBackEventRaised(eventArgument);
            }
            catch(Exception ex)
            {
                ValidatingException validatingException;
                if (ValidatingException.TryFind(ex, out validatingException))
                {
                    // 注册验证异常
                    ValidatingExceptionManager.Register(validatingException);
                    if (Kernel.Properties.ConfigurationSection.Debug)
                    {
                        Logger.Debug("数据验证失败", ex);
                        ShowToast("数据验证失败：" + EaException.Brief(validatingException));
                    }
                    else
                    {
                        ShowToast("数据验证失败：" + validatingException.Message);
                    }
                    return;
                }
                else
                {
                    Logger.Error("执行发生错误", ex);
                    ShowAlertHtml(WebUtil.WrapCode(EaException.MessageAndStack(ex)), "执行发生错误");
                    // 发生异常后，留在原页面，显示异常信息
                    return;
                }
            }

            ButtonFollowupAction actualFollowupAction = GetAfterAction();
            // 有模态窗口标志时，优先使用模态窗口传入的按钮后续动作。
            if (ModalFlag)
            {
                ModalOptions.InternalProcess(this, actualFollowupAction);
                return;
            }

            switch (actualFollowupAction)
            {
                case ButtonFollowupAction.Return:
                    HttpContext.WriteJson4Return();
                    return;

                case ButtonFollowupAction.Reset:
                    HttpContext.WriteJson4Reset();
                    return;

                case ButtonFollowupAction.Reload:
                    HttpContext.WriteJson4Reload();
                    return;

                case ButtonFollowupAction.None:
                    return;

                case ButtonFollowupAction.Jump: // 跳转到其它页面
                    UrlBuilder jumpUrl = Jumps.Evaluate(RunningContext, CreateExpressionContext());
                    if (jumpUrl != null)
                    {
                        HttpContext.WriteJson4Redirect(jumpUrl.ToAbsoluteUrl(RunningContext, Request), history: JumpingHistory);
                    }
                    return;

                default:
                    throw new NotImplementedException();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <param name="title"></param>
        protected virtual void ShowAlertHtml(string content, string title)
        {
            if (ShowAlertOnTop)
            {
                Script.RegisterAfterJs(Script.GetTopAlertHtmlJs(content, title));
            }
            else
            {
                Script.RegisterAfterJs(Script.GetAlertHtmlJs(content, title));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <param name="title"></param>
        protected virtual void ShowToast(string content)
        {
            if (ShowAlertOnTop)
            {
                Script.RegisterAfterJs(Script.GetTopToastJs(content));
            }
            else
            {
                Script.RegisterAfterJs(Script.GetToastJs(content));
            }
        }

        /// <summary>
        /// 在顶窗口显示提示框
        /// </summary>
        [XmlIgnore]
        public virtual bool ShowAlertOnTop
        {
            get;
            set;
        } = false;

        /// <summary>
        /// 回发事件处理后调用
        /// </summary>
        /// <param name="eventArgument"></param>
        protected virtual void OnPostBackEventRaised(string eventArgument)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private ButtonFollowupAction GetAfterAction()
        {
            if (FollowupAction == ButtonFollowupAction.Inherit)
            {
                // 这里应获取上级的按钮动作
                return ButtonFollowupAction.Return;
            }
            return FollowupAction;
        }

        #region 帮助方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static HtmlButton CreateSecondary(string text)
        {
            HtmlButton button = new HtmlButton();
            button.Content = text;
            button.CssName.Add(BtnCssName.Btn, BtnCssName.BtnSecondary);
            return button;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static HtmlButton CreatePrimary(string text)
        {
            HtmlButton button = new HtmlButton();
            button.Content = text;
            button.CssName.Add(BtnCssName.Btn, BtnCssName.BtnPrimary);
            return button;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static HtmlButton CreateDanger(string text)
        {
            HtmlButton button = new HtmlButton();
            button.Content = text;
            button.CssName.Add(BtnCssName.Btn, BtnCssName.BtnDanger);
            return button;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        private sealed class IgnoreDynamicJumps : IControlPropertyIgnoreDynamicPredict
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="controlAnatomy"></param>
            /// <param name="propertyAnatomy"></param>
            /// <param name="instance"></param>
            /// <param name="propertyValue"></param>
            /// <returns></returns>
            bool IControlPropertyIgnoreDynamicPredict.Predict(IRunningContext runningContext, ControlAnatomy controlAnatomy, ControlValuePropertyAnatomy propertyAnatomy, Control instance, object propertyValue)
            {
                HtmlButton button = (HtmlButton)instance;
                return button.FollowupAction != ButtonFollowupAction.Jump;
            }
        }
    }
}
